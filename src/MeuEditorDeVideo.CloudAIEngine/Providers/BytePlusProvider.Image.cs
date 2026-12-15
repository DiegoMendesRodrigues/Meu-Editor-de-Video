// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using MeuEditorDeVideo.CloudAIEngine.Http;
using MeuEditorDeVideo.Core.AI.Cloud;

namespace MeuEditorDeVideo.CloudAIEngine.Providers;

// Seedream (imagem) no ModelArk: POST /api/v3/images/generations, síncrono. Fonte: image-generation-api.md (15/12/2026).
// Decisões: sempre <c>response_format=url</c> (o resultado é baixado depois, com a proteção do vídeo); lite/4.5/4.0 recebem
// <c>sequential_image_generation=disabled</c> (uma imagem só). Fora desta etapa: layer_decomposition (+ options), geração em
// sequência, stream, optimize_prompt_options e safety_identifier.
internal sealed partial class BytePlusProvider
{
    /// <summary>Resultado síncrono guardado em memória até o download (não sobrevive a reinício do aplicativo).</summary>
    private sealed record StoredResult(IReadOnlyList<Uri> Urls, string Kind, string Format, string? ErrorCode, decimal? Cost);

    private readonly ConcurrentDictionary<string, StoredResult> _results = new(StringComparer.Ordinal);
    private const int MaxStoredResults = 32;
    private const string ImagePrefix = "img_";
    private const string AudioPrefix = "aud_";

    private const long MaxReferenceImageBytes = 30L * 1024 * 1024;

    /// <summary>Teto do total de imagens de referência cru. NÃO CONFIRMADO: a documentação lida não informa o limite do corpo da imagem.</summary>
    private const long MaxReferenceTotalBytes = 60L * 1024 * 1024;

    private const int MaxPromptChars = 2000;

    /// <summary>Regras por modelo (tabela da documentação). Faixas de pixels são do <c>WxH</c>; razão de aspecto sempre em [1/16, 16].</summary>
    private sealed record ImageRule(string[] Tiers, long MinPixels, long MaxPixels, int MaxReferences, string? FormatDefault, string[] Backgrounds,
        bool Sequential, bool TransparentNeedsAlphaReference);

    private static readonly string[] Formats = ["png", "jpeg"];

    private static readonly Dictionary<string, ImageRule> ImageRules = new(StringComparer.Ordinal)
    {
        ["dola-seedream-5-5-261028"] = new(["1K", "1.5K", "2K"], 921_600, 8_294_400, 10, "png", ["auto", "transparent", "opaque"], false, false),
        ["dola-seedream-5-0-pro-260628"] = new(["1K", "1.5K", "2K"], 921_600, 4_624_220, 10, "jpeg", ["transparent", "opaque"], false, true),
        ["dola-seedream-5-0-flash-260915"] = new(["1K", "1.5K", "2K"], 921_600, 4_624_220, 10, "jpeg", ["transparent", "opaque"], false, true),
        ["seedream-5-0-260128"] = new(["2K", "3K", "4K"], 3_686_400, 16_777_216, 14, "jpeg", [], true, false),
        ["seedream-4-5-251128"] = new(["2K", "4K"], 3_686_400, 16_777_216, 14, null, [], true, false),
        ["seedream-4-0-250828"] = new(["1K", "2K", "4K"], 921_600, 16_777_216, 14, null, [], true, false),
    };

    private static readonly Dictionary<string, string> ImageFormatsByMediaType = new(StringComparer.Ordinal)
    {
        ["image/jpeg"] = "jpeg", ["image/png"] = "png", ["image/webp"] = "webp", ["image/bmp"] = "bmp", ["image/tiff"] = "tiff",
        ["image/gif"] = "gif", ["image/heic"] = "heic", ["image/heif"] = "heif",
    };

    private async Task<ProviderSubmitResult> SubmitImageAsync(AiJobRequest request, CloudEndpoint endpoint, string key, CancellationToken ct)
    {
        if (!ImageRules.TryGetValue(request.ProviderModelId, out var rule))
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Modelo de imagem não aceito pelo adaptador do ModelArk.");
        CheckInputs(endpoint, request.Inputs);
        var values = new Dictionary<string, string>(request.Parameters, StringComparer.Ordinal);
        foreach (var input in request.Inputs) values.TryAdd(input.ParameterName, input.FileName);
        if (CloudEndpointValidator.Validate(endpoint, values).Count > 0)
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Parâmetros não atendem ao endpoint.");

        var prompt = Value(request, "prompt") ?? throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O prompt é obrigatório.");
        if (prompt.Length > MaxPromptChars) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "O prompt é maior que o limite do modelo.");

        var body = new JsonObject { ["model"] = request.ProviderModelId, ["prompt"] = prompt, ["response_format"] = "url" };

        // tamanho: o exato (WxH) vale no lugar do nível; ambos validados contra a faixa do modelo
        if (Value(request, "exact_size") is { } exact)
        {
            var m = ExactSizePattern().Match(exact.Trim().ToLowerInvariant());
            if (!m.Success) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Tamanho exato inválido: use largura x altura, por exemplo 2048x2048.");
            long w = long.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture), h = long.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture);
            var pixels = w * h;
            if (pixels < rule.MinPixels || pixels > rule.MaxPixels)
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, $"O total de pixels do tamanho exato precisa ficar entre {rule.MinPixels} e {rule.MaxPixels}.");
            if (w * 16 < h || h * 16 < w) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "A razão entre largura e altura precisa ficar entre 1/16 e 16.");
            body["size"] = $"{w}x{h}";
        }
        else if (Value(request, "size") is { } tier)
        {
            if (!rule.Tiers.Contains(tier, StringComparer.Ordinal)) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Nível de tamanho não aceito por este modelo.");
            body["size"] = tier;
        }

        // formato e fundo, só onde o modelo suporta (4.5 e 4.0 não listam nenhum dos dois)
        var format = Value(request, "output_format");
        if (format is not null)
        {
            if (rule.FormatDefault is null || !Formats.Contains(format, StringComparer.Ordinal)) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Formato de saída não aceito por este modelo.");
            body["output_format"] = format;
        }
        var effectiveFormat = format ?? rule.FormatDefault;
        var background = Value(request, "background");
        if (background is not null)
        {
            if (!rule.Backgrounds.Contains(background, StringComparer.Ordinal)) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Fundo não aceito por este modelo.");
            if (background == "transparent" && effectiveFormat != "png")
                throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Fundo transparente exige o formato PNG.");
            body["background"] = background;
        }
        if (rule.Sequential) body["sequential_image_generation"] = "disabled";
        body["watermark"] = Value(request, "watermark") == "true";

        // imagens de referência em Base64
        var refs = request.Inputs.Where(i => i.ParameterName == "reference_images").ToList();
        if (refs.Count > rule.MaxReferences) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, $"Este modelo aceita no máximo {rule.MaxReferences} imagens de referência.");
        if (refs.Count > 0)
        {
            long total = 0;
            var encoded = new List<(string Uri, byte[] Bytes, string MediaType)>();
            foreach (var asset in refs)
            {
                var (uri, bytes) = ImageDataUri(asset);
                total += bytes.Length;
                if (total > MaxReferenceTotalBytes) throw new CloudProviderException(CloudErrorCodes.TooLarge, "As imagens de referência somam mais que o limite de envio (60 MB).");
                encoded.Add((uri, bytes, asset.MediaType));
            }
            if (background == "transparent" && rule.TransparentNeedsAlphaReference)
            {
                // 5.0-pro/flash: só imagem para RGBA, com UMA imagem de referência que já tenha canal alfa (texto para RGBA não existe).
                if (encoded.Count != 1) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Fundo transparente neste modelo exige exatamente uma imagem de referência com transparência.");
                if (!PngHasAlpha(encoded[0].Bytes)) throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "A imagem de referência precisa ser um PNG com canal de transparência.");
            }
            body["image"] = refs.Count == 1 ? JsonValue.Create(encoded[0].Uri) : new JsonArray(encoded.Select(e => (JsonNode)JsonValue.Create(e.Uri)!).ToArray());
        }
        else if (background == "transparent" && rule.TransparentNeedsAlphaReference)
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Este modelo não cria fundo transparente só a partir do texto: envie uma imagem de referência com transparência.");

        using var json = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json");
        var response = await _api.SendAsync(HttpMethod.Post, ImagesPath, null, json, AuthHeaders(key), key, ct).ConfigureAwait(false);
        if (response.Status is < 200 or >= 300) throw FromErrorBody(response, key);
        using var doc = ProviderJson.Parse(response, key, ambiguousOnFailure: true);
        var root = doc.RootElement;
        if (root.TryGetProperty("error", out var topError) && topError.ValueKind == JsonValueKind.Object)
            return Store(ImagePrefix, new StoredResult([], "image", "", ErrorFor(ProviderJson.Text(topError, "code")), null));
        if (!root.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array || data.GetArrayLength() == 0)
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta não trouxe imagens.", ambiguous: true);
        var first = data[0];
        if (first.TryGetProperty("error", out var imageError) && imageError.ValueKind == JsonValueKind.Object)
            return Store(ImagePrefix, new StoredResult([], "image", "", ErrorFor(ProviderJson.Text(imageError, "code")), null));
        if (ProviderJson.Text(first, "url") is not { } raw || !Uri.TryCreate(raw, UriKind.Absolute, out var url))
            throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "A resposta não trouxe uma URL de imagem utilizável.", ambiguous: true);
        var actual = ProviderJson.Text(first, "output_format") is { } declared && Formats.Contains(declared) ? declared : effectiveFormat ?? "jpeg";
        // a documentação não diz o formato padrão do 4.5/4.0 (NÃO CONFIRMADO): a extensão é corrigida pelo conteúdo do URL quando houver
        return Store(ImagePrefix, new StoredResult([url], "image", actual, null, null));
    }

    private static string? Value(AiJobRequest request, string name) =>
        request.Parameters.TryGetValue(name, out var v) && !string.IsNullOrWhiteSpace(v) ? v.Trim() : null;

    private static (string Uri, byte[] Bytes) ImageDataUri(AiInputAsset asset)
    {
        if (!ImageFormatsByMediaType.TryGetValue(asset.MediaType, out var format))
            throw new CloudProviderException(CloudErrorCodes.InvalidParameters, "Formato de imagem não aceito (use jpeg, png, webp, bmp, tiff, gif, heic ou heif).");
        if (asset.SizeBytes is <= 0 || asset.SizeBytes > MaxReferenceImageBytes)
            throw new CloudProviderException(CloudErrorCodes.TooLarge, "Imagem vazia ou maior que o limite de 30 MB.");
        using var stream = asset.OpenRead();
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        if (buffer.Length is 0 or > MaxReferenceImageBytes) throw new CloudProviderException(CloudErrorCodes.TooLarge, "Imagem vazia ou maior que o limite de 30 MB.");
        var bytes = buffer.ToArray();
        return ($"data:image/{format};base64,{Convert.ToBase64String(bytes)}", bytes);
    }

    /// <summary>PNG com canal alfa: tipo de cor 4 ou 6 no IHDR. Paletas com tRNS não são aceitas (restritivo; NÃO CONFIRMADO).</summary>
    private static bool PngHasAlpha(byte[] b) =>
        b.Length > 26 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47 && b[25] is 4 or 6;

    // ---- erros e resultados síncronos (imagem e áudio) ---------------------------------------------------------------------

    /// <summary>
    /// Corpo de erro do ModelArk: <c>{"error":{"code","message"}}</c>. Códigos de conteúdo sensível (entrada ou saída bloqueada pela
    /// moderação) viram "recusado pelo modelo"; o texto do provedor só entra redigido e curto.
    /// </summary>
    private static CloudProviderException FromErrorBody(CloudHttpResponse response, string key)
    {
        string? code = null, message = null;
        try
        {
            using var doc = JsonDocument.Parse(response.Body);
            if (doc.RootElement.ValueKind == JsonValueKind.Object && doc.RootElement.TryGetProperty("error", out var error) && error.ValueKind == JsonValueKind.Object)
                (code, message) = (ProviderJson.Text(error, "code"), ProviderJson.Text(error, "message"));
        }
        catch (JsonException)
        {
            // corpo sem o formato de erro: só o status vale
        }
        // Modelo não ativado na conta (ModelNotOpen, OperationDenied.ServiceNotOpen, InvalidEndpointOrModel.NotFound) e conta em atraso: o texto do
        // provedor traz o id da conta, então só o código curto vai para a tela.
        if (code is "ModelNotOpen" or "OperationDenied.ServiceNotOpen" or "InvalidEndpointOrModel.NotFound")
            return new CloudProviderException(CloudErrorCodes.ModelNotActivated, "O modelo não está ativado na conta do provedor.", false, null, response.Status).WithProviderMessage("BytePlus: " + code, key);
        if (code is "AccountOverdueError")
            return new CloudProviderException(CloudErrorCodes.Billing, "A conta do provedor está com saldo em atraso.", false, null, response.Status).WithProviderMessage("BytePlus: " + code, key);
        if (code is not null && ErrorFor(code) == CloudErrorCodes.Refused)
            return new CloudProviderException(CloudErrorCodes.Refused, "O provedor recusou o conteúdo (moderação).", false, null, response.Status).WithProviderMessage(message, key);
        var text = $"O provedor respondeu {response.Status}" + (code is null ? "." : $" ({CloudRedaction.Snippet(code, 40, key)}).");
        var ambiguous = response.Status >= 500 || response.Status == 408;
        return new CloudProviderException(CloudErrorCodes.FromStatus(response.Status), text, ambiguous, response.RetryAfter, response.Status).WithProviderMessage(message, key);
    }

    private static string ErrorFor(string? code) =>
        code is not null && code.Contains("SensitiveContent", StringComparison.OrdinalIgnoreCase) ? CloudErrorCodes.Refused : CloudErrorCodes.GenerationFailed;

    private ProviderSubmitResult Store(string prefix, StoredResult result)
    {
        if (_results.Count >= MaxStoredResults) _results.Clear();
        var id = prefix + Guid.NewGuid().ToString("N");
        _results[id] = result;
        return new ProviderSubmitResult(true, id);
    }

    private static bool IsSyncTask(string id) => id.StartsWith(ImagePrefix, StringComparison.Ordinal) || id.StartsWith(AudioPrefix, StringComparison.Ordinal);

    private ProviderJobSnapshot GetStoredJob(string id)
    {
        RequireTaskId(id);
        if (!_results.TryGetValue(id, out var stored))
            throw new CloudProviderException(CloudErrorCodes.NotFound, "Resultado não encontrado (envio síncrono não sobrevive a reinício).");
        return stored.ErrorCode is { } code
            ? new ProviderJobSnapshot(AiJobStatus.Failed, null, null, code)
            : new ProviderJobSnapshot(AiJobStatus.Completed, 1.0, stored.Cost, null);
    }

    /// <summary>Baixa as URLs do resultado: a primeira é o arquivo devolvido e as demais (trilhas extras) vão em <see cref="ProviderResult.Extras"/>.</summary>
    private async Task<ProviderResult> DownloadStoredAsync(string id, string directory, CancellationToken ct)
    {
        RequireTaskId(id);
        if (!_results.TryGetValue(id, out var stored)) throw new CloudProviderException(CloudErrorCodes.NotFound, "Resultado não encontrado.");
        if (stored.ErrorCode is { } code) throw new CloudProviderException(code, "A operação não gerou resultado utilizável.");
        ProviderResult? first = null;
        var extras = new List<ProviderResult>();
        for (var i = 0; i < stored.Urls.Count; i++)
        {
            var taskStem = stored.Urls.Count == 1 ? id : $"{id}-{i + 1}";
            var downloaded = await ProviderJson.DownloadAsync(_handler, stored.Urls[i], AllowedDownloadHosts, directory, "byteplus", taskStem, _options, MaxResultBytes, ct).ConfigureAwait(false);
            var fixedResult = NormalizeExtension(downloaded, stored.Format);
            if (first is null) first = fixedResult;
            else extras.Add(fixedResult);
        }
        _results.TryRemove(id, out _);
        if (first is null) throw new CloudProviderException(CloudErrorCodes.UnexpectedSchema, "O resultado não trouxe arquivos.");
        return extras.Count == 0 ? first : first with { Extras = extras };
    }

    /// <summary>URL sem extensão conhecida (".bin"): usa o formato declarado na resposta para dar nome e tipo ao arquivo.</summary>
    private static ProviderResult NormalizeExtension(ProviderResult result, string format)
    {
        if (!result.LocalPath.EndsWith(".bin", StringComparison.OrdinalIgnoreCase)) return result;
        var (ext, mediaType) = format switch
        {
            "png" => (".png", "image/png"), "jpeg" => (".jpg", "image/jpeg"), "wav" => (".wav", "audio/wav"), "mp3" => (".mp3", "audio/mpeg"),
            "ogg_opus" => (".ogg", "audio/ogg"), _ => ("", ""),
        };
        if (ext.Length == 0) return result;
        var target = Path.ChangeExtension(result.LocalPath, ext);
        File.Move(result.LocalPath, target, overwrite: true);
        return result with { LocalPath = target, DeclaredMediaType = mediaType };
    }

    [GeneratedRegex(@"^(\d{3,5})x(\d{3,5})$")]
    private static partial Regex ExactSizePattern();
}
