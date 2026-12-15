// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.CloudAIEngine.Providers;

// Seed-Audio 1.5 no ModelArk: POST /api/v3/contents/generations, SÍNCRONO. Fonte: generate-audio-api.md (15/12/2026).
// Três tarefas, uma por endpoint do catálogo (as tarefas são mutuamente exclusivas na API):
//  - byteplus-audio-generate: só texto (fala, música ou efeitos descritos no prompt);
//  - byteplus-audio-reference: texto + 0 a 6 áudios de referência (Base64 wav/mp3, até 15 MB cada, 2 a 30 s, total até 180 s; ids de voz
//    "speaker://ID") OU 1 imagem de referência (a imagem não vai junto de áudio);
//  - byteplus-audio-separate: texto (as trilhas desejadas) + 1 áudio de 2 a 360 s, até 90 MB; devolve até 6 trilhas. DECISÃO: o fluxo do
//    aplicativo importa UM arquivo por tarefa; este adaptador devolve a primeira trilha e grava as demais na mesma pasta de resultados
//    (byteplus-aud_...-2.wav etc.), sem estender o contrato dos adaptadores.
// FICAM DE FORA: vídeo de referência e dublagem/tradução de vídeo (a API só aceita vídeo por URL pública HTTP(S) ou TOS e o aplicativo não
// envia mídia local a URL pública); legendas (<c>include</c>: subtitles.srt/jsonl), que o aplicativo não usa; <c>file://ID</c> de voz
// personalizada; saída pcm (áudio bruto, sem cabeçalho, que o aplicativo não importa).
// NÃO CONFIRMADO: o formato do corpo de erro HTTP do endpoint de áudio (a página diz só "estrutura separada"); lê-se o mesmo
// <c>error.code</c>/<c>error.message</c> da imagem.
internal sealed partial class BytePlusProvider
{
    private const long MaxReferenceAudioBytes = 15L * 1024 * 1024;
    private const long MaxSeparationAudioBytes = 90L * 1024 * 1024;
    private const long MaxReferenceImageAudioTaskBytes = 10L * 1024 * 1024;
    private const int MaxAudioPromptChars = 10_000;
    private const int MaxReferenceAudios = 6;

    private static readonly string[] AudioFormats = ["wav", "mp3", "ogg_opus"];
    private static readonly string[] SampleRates = ["8000", "16000", "24000", "32000", "44100", "48000"];

    private static readonly Dictionary<string, string> AudioFormatsByMediaType = new(StringComparer.Ordinal)
    {
        ["audio/wav"] = "wav", ["audio/x-wav"] = "wav", ["audio/mpeg"] = "mp3",
    };

    private enum AudioTask { Generate, Reference, Separate }

    private async Task<ProviderSubmitResult> SubmitAudioAsync(AiJobRequest request, CloudEndpoint endpoint, string key, CancellationToken ct)
    {
        var task = endpoint.Id switch
        {
            "byteplus-audio-generate" => AudioTask.Generate,
            "byteplus-audio-reference" => AudioTask.Reference,
            "byteplus-audio-separate" => AudioTask.Separate,
            _ => throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Endpoint de áudio desconhecido."),
        };
        CheckInputs(endpoint, request.Inputs);
        var values = new Dictionary<string, string>(request.Parameters, StringComparer.Ordinal);
        foreach (var input in request.Inputs) values.TryAdd(input.ParameterName, input.FileName);
        if (CloudEndpointValidator.Validate(endpoint, values).Count > 0)
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Parâmetros não atendem ao endpoint.");

        var prompt = Value(request, "prompt") ?? throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O prompt é obrigatório.");
        if (prompt.Length > MaxAudioPromptChars) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O prompt passa de 10.000 caracteres.");

        var content = new JsonArray { new JsonObject { ["type"] = "text", ["text"] = prompt } };
        var body = new JsonObject { ["model"] = request.ProviderModelId, ["content"] = content };

        var format = Value(request, "output_format") ?? "wav";
        if (!AudioFormats.Contains(format, StringComparer.Ordinal)) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Formato de saída não aceito.");
        body["output_format"] = format;
        body["watermark"] = Value(request, "watermark") == "true";

        // audio_config: a separação de trilhas NÃO aceita estes campos (a API devolve erro): são recusados aqui antes de enviar
        var config = new JsonObject();
        if (Value(request, "sample_rate") is { } rate)
        {
            if (!SampleRates.Contains(rate, StringComparer.Ordinal) || format == "ogg_opus" && rate != "48000")
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Taxa de amostragem inválida para o formato (ogg_opus só aceita 48000).");
            config["sample_rate"] = int.Parse(rate, CultureInfo.InvariantCulture);
        }
        AddRate(request, config, "speech_rate", -50, 100);
        AddRate(request, config, "loudness_rate", -50, 100);
        AddRate(request, config, "pitch_rate", -12, 12);
        if (config.Count > 0)
        {
            if (task == AudioTask.Separate) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "A separação de trilhas não aceita ajustes de voz nem taxa de amostragem.");
            body["audio_config"] = config;
        }

        var audios = request.Inputs.Where(i => i.ParameterName is "reference_audios" or "source_audio").ToList();
        var images = request.Inputs.Where(i => i.ParameterName == "reference_image").ToList();
        switch (task)
        {
            case AudioTask.Generate:
                if (request.Inputs.Count > 0) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Texto para áudio não recebe arquivos.");
                break;

            case AudioTask.Reference:
            {
                var speakers = Speakers(Value(request, "speaker_ids"));
                if (audios.Count + speakers.Count > MaxReferenceAudios)
                    throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "No máximo 6 referências de voz (áudios e ids de voz juntos).");
                if (images.Count > 1) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "No máximo uma imagem de referência.");
                if (images.Count == 1 && audios.Count + speakers.Count > 0)
                    throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "A imagem de referência não pode ser usada junto de áudios ou ids de voz.");
                if (images.Count + audios.Count + speakers.Count == 0)
                    throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Informe ao menos um áudio, um id de voz ou uma imagem de referência.");
                double totalSeconds = 0;
                foreach (var asset in audios)
                {
                    var (uri, seconds) = AudioDataUri(asset, MaxReferenceAudioBytes, 2, 30, "A referência");
                    totalSeconds += seconds ?? 0;
                    content.Add(new JsonObject { ["type"] = "audio_url", ["audio_url"] = new JsonObject { ["url"] = uri }, ["role"] = "reference_audio" });
                }
                if (totalSeconds > 180) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Os áudios de referência somam mais de 180 segundos.");
                foreach (var id in speakers)
                    content.Add(new JsonObject { ["type"] = "audio_url", ["audio_url"] = new JsonObject { ["url"] = "speaker://" + id }, ["role"] = "reference_audio" });
                foreach (var asset in images)
                {
                    if (asset.SizeBytes is <= 0 || asset.SizeBytes > MaxReferenceImageAudioTaskBytes)
                        throw new CloudProviderException(CloudErrorCodes.TooLarge, "Imagem vazia ou maior que 10 MB.");
                    var (uri, _) = ImageDataUri(asset);
                    content.Add(new JsonObject { ["type"] = "image_url", ["image_url"] = new JsonObject { ["url"] = uri }, ["role"] = "reference_image" });
                }
                break;
            }

            case AudioTask.Separate:
            {
                if (audios.Count != 1 || request.Inputs.Count != 1) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Informe exatamente um áudio para separar.");
                var (uri, _) = AudioDataUri(audios[0], MaxSeparationAudioBytes, 2, 360, "O áudio");
                content.Add(new JsonObject { ["type"] = "audio_url", ["audio_url"] = new JsonObject { ["url"] = uri }, ["role"] = "separate_audio" });
                break;
            }
        }

        using var json = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json");
        var response = await _api.SendAsync(HttpMethod.Post, AudioPath, null, json, AuthHeaders(key), key, ct).ConfigureAwait(false);
        if (response.Status is < 200 or >= 300) throw FromErrorBody(response, key);
        using var doc = ProviderJson.Parse(response, key, ambiguousOnFailure: true);
        var root = doc.RootElement;
        if (root.TryGetProperty("error", out var error) && error.ValueKind == JsonValueKind.Object)
            return Store(AudioPrefix, new StoredResult([], "audio", format, ErrorFor(ProviderJson.Text(error, "code")), null));
        if (!root.TryGetProperty("content", out var result) || result.ValueKind != JsonValueKind.Object
            || !result.TryGetProperty("audios", out var list) || list.ValueKind != JsonValueKind.Array || list.GetArrayLength() == 0)
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta não trouxe áudios.", ambiguous: true);
        var urls = new List<Uri>();
        foreach (var item in list.EnumerateArray().Take(MaxReferenceAudios))
        {
            if (ProviderJson.Text(item, "url") is not { } raw || !Uri.TryCreate(raw, UriKind.Absolute, out var url))
                throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta trouxe um áudio sem URL utilizável.", ambiguous: true);
            urls.Add(url);
        }
        var actualFormat = ProviderJson.Text(root, "output_format") is { } declared && AudioFormats.Contains(declared) ? declared : format;
        // custo real: usage.duration_ms (tempo de saída cobrado; na separação já soma as trilhas) × preço por minuto do catálogo
        decimal? cost = null;
        if (root.TryGetProperty("usage", out var usage) && usage.ValueKind == JsonValueKind.Object
            && usage.TryGetProperty("duration_ms", out var ms) && ms.ValueKind == JsonValueKind.Number && ms.TryGetInt64(out var durationMs) && durationMs >= 0)
            cost = PricePerMinute(request.ProviderModelId, task == AudioTask.Separate ? "audio-separation-minute" : "audio-minute") is { } price
                ? Math.Round(durationMs / 60_000m * price, 6) : null;
        return Store(AudioPrefix, new StoredResult(urls, "audio", actualFormat, null, cost));
    }

    private decimal? PricePerMinute(string providerModelId, string metricId)
    {
        var catalog = _catalog?.Current;
        var access = catalog?.Accesses.FirstOrDefault(a => a.ProviderId == Id && a.ProviderModelId == providerModelId);
        return catalog?.PricingProfiles.FirstOrDefault(p => p.Id == access?.PricingProfileId)?.Metrics.FirstOrDefault(m => m.MetricId == metricId)?.UnitPrice;
    }

    private static void AddRate(AiJobRequest request, JsonObject config, string name, int min, int max)
    {
        if (Value(request, name) is not { } raw) return;
        if (!int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) || n < min || n > max)
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, $"{name} fora do intervalo de {min} a {max}.");
        config[name] = n;
    }

    /// <summary>Ids de voz separados por espaço, vírgula ou quebra de linha. NÃO CONFIRMADO o alfabeto dos ids: aceita só letras, dígitos, '_', '-' e '.'.</summary>
    private static List<string> Speakers(string? raw)
    {
        var list = new List<string>();
        if (raw is null) return list;
        foreach (var part in raw.Split([' ', ',', ';', '\n', '\r', '\t'], StringSplitOptions.RemoveEmptyEntries))
        {
            var id = part.StartsWith("speaker://", StringComparison.OrdinalIgnoreCase) ? part["speaker://".Length..] : part;
            if (!SpeakerPattern().IsMatch(id)) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Id de voz inválido.");
            list.Add(id);
        }
        return list;
    }

    private static (string Uri, double? Seconds) AudioDataUri(AiInputAsset asset, long maxBytes, int minSeconds, int maxSeconds, string subject)
    {
        if (!AudioFormatsByMediaType.TryGetValue(asset.MediaType, out var format))
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Formato de áudio não aceito (use wav ou mp3).");
        if (asset.SizeBytes is <= 0 || asset.SizeBytes > maxBytes)
            throw new CloudProviderException(CloudErrorCodes.TooLarge, $"{subject} está vazio ou passa do limite de {maxBytes / (1024 * 1024)} MB.");
        using var stream = asset.OpenRead();
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        if (buffer.Length is 0 || buffer.Length > maxBytes) throw new CloudProviderException(CloudErrorCodes.TooLarge, $"{subject} está vazio ou passa do limite de {maxBytes / (1024 * 1024)} MB.");
        var bytes = buffer.ToArray();
        // a duração só é conferida antes do envio em WAV (cabeçalho); em MP3 quem confere é o provedor
        double? seconds = format == "wav" ? WavSeconds(bytes) : null;
        if (seconds is { } s && (s < minSeconds || s > maxSeconds))
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, $"{subject} precisa durar entre {minSeconds} e {maxSeconds} segundos.");
        return ($"data:audio/{format};base64,{Convert.ToBase64String(bytes)}", seconds);
    }

    /// <summary>Duração de um WAV pelos blocos fmt e data; <c>null</c> quando o cabeçalho não permite saber.</summary>
    internal static double? WavSeconds(byte[] b)
    {
        if (b.Length < 12 || b[0] != 'R' || b[1] != 'I' || b[2] != 'F' || b[3] != 'F' || b[8] != 'W' || b[9] != 'A' || b[10] != 'V' || b[11] != 'E') return null;
        uint byteRate = 0;
        var pos = 12;
        while (pos + 8 <= b.Length)
        {
            var size = BitConverter.ToUInt32(b, pos + 4);
            var id = Encoding.ASCII.GetString(b, pos, 4);
            if (id == "fmt " && pos + 20 <= b.Length) byteRate = BitConverter.ToUInt32(b, pos + 16);
            else if (id == "data")
            {
                var available = (long)b.Length - (pos + 8);
                var dataBytes = size == 0 || size > available ? available : size;
                return byteRate == 0 ? null : dataBytes / (double)byteRate;
            }
            pos += 8 + (int)Math.Min(size + (size & 1u), int.MaxValue - 16);
        }
        return null;
    }

    [GeneratedRegex(@"^[A-Za-z0-9][A-Za-z0-9_.-]{0,127}$")]
    private static partial Regex SpeakerPattern();
}
