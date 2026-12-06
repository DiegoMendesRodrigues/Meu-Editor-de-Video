// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
using MeuEditorDeVideo.CloudAIEngine.Catalog;
using MeuEditorDeVideo.CloudAIEngine.Providers;
using MeuEditorDeVideo.Core.AI.Cloud;
using MeuEditorDeVideo.Presentation.ViewModels.AI;

namespace MeuEditorDeVideo.UnitTests.CloudAI;

/// <summary>
/// O catálogo declara, por campo de arquivo, os tipos (MIME) que o adaptador do provedor realmente envia. O seletor e a conferência
/// usam essa lista, então o usuário não escolhe nem consente com um arquivo que o provedor recusaria depois.
/// </summary>
public sealed class TiposDeArquivoPorCampoTests : IDisposable
{
    private static readonly CloudCatalog Catalog = CloudCatalogService.LoadEmbedded();
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 0x0D, 0x49, 0x48, 0x44, 0x52];
    private static readonly byte[] Gif = "GIF89a\0\0\0\0\0\0"u8.ToArray();
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "med-tipos-" + Guid.NewGuid().ToString("N"));

    public TiposDeArquivoPorCampoTests() => Directory.CreateDirectory(_dir);

    public void Dispose()
    {
        try { Directory.Delete(_dir, true); } catch (IOException) { /* temporário */ }
    }

    private string Write(string name, byte[] bytes)
    {
        var path = Path.Combine(_dir, name);
        File.WriteAllBytes(path, bytes);
        return path;
    }

    private static (CloudEndpoint Endpoint, CloudEndpointParameter Parameter) Field(params string[] mediaTypes)
    {
        var parameter = new CloudEndpointParameter { Name = "imagem", Type = CloudParameterType.Asset, AssetKinds = ["image"], MediaTypes = mediaTypes };
        return (Catalog.Endpoints.First() with { Parameters = [parameter] }, parameter);
    }

    [Fact]
    public void Seletor_so_lista_as_extensoes_dos_tipos_que_o_provedor_aceita()
    {
        var (_, parameter) = Field("image/jpeg", "image/png", "image/webp");

        var filter = EntradasDeArquivo.FileFilter(parameter);

        Assert.Contains("*.png", filter);
        Assert.Contains("*.jpg", filter);
        Assert.Contains("*.webp", filter);
        Assert.DoesNotContain("*.gif", filter);
        Assert.DoesNotContain("*.bmp", filter);
        Assert.DoesNotContain("*.heic", filter);
    }

    [Fact]
    public void Sem_tipos_declarados_o_seletor_aceita_todos_os_do_tipo()
    {
        var (_, parameter) = Field();
        Assert.Contains("*.gif", EntradasDeArquivo.FileFilter(parameter));
    }

    [Fact]
    public void Arquivo_de_tipo_que_o_provedor_recusa_e_barrado_antes_do_consentimento()
    {
        var (endpoint, _) = Field("image/jpeg", "image/png", "image/webp");
        var gif = Write("animacao.gif", Gif);
        var png = Write("foto.png", Png);

        var (assets, error) = EntradasDeArquivo.Resolve(endpoint, new Dictionary<string, string> { ["imagem"] = gif });
        Assert.Empty(assets);
        Assert.Contains("não aceita arquivos .GIF", error);
        Assert.Contains("PNG", error);

        var (ok, noError) = EntradasDeArquivo.Resolve(endpoint, new Dictionary<string, string> { ["imagem"] = png });
        Assert.Null(noError);
        Assert.Single(ok);
    }

    [Fact]
    public void Biblioteca_do_projeto_so_oferece_arquivos_de_tipo_aceito()
    {
        var (_, parameter) = Field("image/png");
        Assert.True(EntradasDeArquivo.Accepts(parameter, "a.png"));
        Assert.False(EntradasDeArquivo.Accepts(parameter, "a.gif"));
        Assert.False(EntradasDeArquivo.Accepts(parameter, "a.mp4"));
    }

    [Fact]
    public void Catalogo_declara_os_tipos_de_cada_provedor_como_o_adaptador_envia()
    {
        string[] TypesOf(string provider, string kind) => [.. Catalog.Endpoints.Where(e => e.ProviderId == provider)
            .SelectMany(e => e.Parameters).Where(p => p.Type == CloudParameterType.Asset && p.AssetKinds is [var k] && k == kind)
            .SelectMany(p => p.MediaTypes).Distinct()];

        Assert.DoesNotContain("image/gif", TypesOf("fal-ai", "image"));      // fal.ai e Runware: JPEG, PNG e WebP
        Assert.DoesNotContain("image/gif", TypesOf("runware", "image"));
        Assert.Contains("image/gif", TypesOf("kie-ai", "image"));
        Assert.Contains("image/gif", TypesOf("wavespeed", "image"));
        Assert.DoesNotContain("video/webm", TypesOf("kie-ai", "video"));
        Assert.DoesNotContain("video/webm", TypesOf("runware", "video"));
        Assert.Contains("video/webm", TypesOf("wavespeed", "video"));
        Assert.NotEmpty(TypesOf("elevenlabs", "video"));
    }

    [Fact]
    public void Todo_campo_de_arquivo_de_um_tipo_so_tem_a_lista_declarada_e_valida()
    {
        var withKind = Catalog.Endpoints.SelectMany(e => e.Parameters).Where(p => p.Type == CloudParameterType.Asset && p.AssetKinds.Count == 1).ToList();
        Assert.All(withKind, p => Assert.All(p.MediaTypes, mt => Assert.StartsWith(p.AssetKinds[0] + "/", mt)));
        Assert.Empty(CloudCatalogValidator.Validate(Catalog, DateTimeOffset.UtcNow));
    }

    [Fact]
    public void Validador_recusa_tipo_de_arquivo_malformado_ou_de_outro_tipo_de_midia()
    {
        var (endpoint, parameter) = Field("image/png", "video/mp4");
        var bad = Catalog with { Endpoints = [.. Catalog.Endpoints.Select(e => e.Id == endpoint.Id ? endpoint : e)] };

        var errors = CloudCatalogValidator.Validate(bad, DateTimeOffset.UtcNow);

        Assert.Contains(errors, e => e.Contains("tipo de arquivo inválido 'video/mp4'") && e.Contains(parameter.Name));
    }

    [Fact]
    public void Modelo_em_avaliacao_mostra_o_que_faz_e_pode_ser_usado_com_chave()
    {
        var access = Catalog.Accesses.First(a => a.EndpointIds.Count > 0);
        var endpoint = Catalog.Endpoints.First(e => e.Id == access.EndpointIds[0]);
        Assert.Null(endpoint.ValidatedAt); // o catálogo embutido ainda não foi validado com chaves reais
        var info = new AcessoInfo(Catalog.Models.First(m => m.Id == access.ModelId), null, Catalog.Providers.First(p => p.Id == access.ProviderId), access, endpoint, null);

        Assert.NotEmpty(info.DeclaredCapabilities); // aparece no filtro "O que o modelo faz"
        Assert.NotEmpty(info.Capabilities);         // e, com chave, pode ser usado mesmo sem validação do endpoint (aparece como em avaliação)
        Assert.True(info.IsUsable);
    }

    [Fact]
    public void Campos_do_catalogo_real_tem_ajuda_e_os_numericos_tem_limites_coerentes()
    {
        var parameters = Catalog.Endpoints.SelectMany(e => e.Parameters).ToList();
        // a ajuda do Scribe (transcrição) explica o language_code e os valores aceitos
        var scribe = Catalog.Endpoints.Single(e => e.Id == "elevenlabs-speech-to-text").Parameters.Single(p => p.Name == "language_code");
        Assert.Contains("pt", scribe.Help);
        Assert.Contains("ISO", scribe.Help);
        // todo campo com o nome de um dos pedidos do usuário tem ajuda
        string[] named = ["duration", "seed", "fps", "width", "height", "max_tokens", "safety_tolerance", "num_inference_steps", "guidance_scale", "num_images", "num_speakers", "prompt", "system", "negative_prompt"];
        Assert.All(parameters.Where(p => named.Contains(p.Name)), p => Assert.False(string.IsNullOrWhiteSpace(p.Help), p.Name));
        Assert.All(parameters.Where(p => p.Min is { } lo && p.Max is { } hi), p => Assert.True(p.Min <= p.Max, p.Name));
    }
}
