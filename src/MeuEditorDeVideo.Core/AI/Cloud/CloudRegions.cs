// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
namespace MeuEditorDeVideo.Core.AI.Cloud;

/// <summary>
/// Região de um provedor que separa recursos por região (Alibaba Model Studio). <see cref="Id"/> é o código curto usado pelo catálogo e
/// pelo aplicativo (minúsculas, sem ponto); <see cref="ProviderCode"/> é o identificador que a documentação do provedor usa (por exemplo
/// <c>ap-southeast-1</c>); <see cref="HostPattern"/> mostra o endereço com <c>{WorkspaceId}</c> no lugar do Workspace; <see cref="Description"/> explica, em linguagem comum, para que serve.
/// </summary>
public sealed record ProviderRegion(string Id, string Name, string ProviderCode, string Description, string HostPattern);

/// <summary>Resultado de guardar as credenciais de uma região.</summary>
public enum RegionSaveOutcome
{
    Saved,
    SecretStoreUnavailable,
    UnknownRegion,
    InvalidWorkspaceId,
    EmptyKey,

    /// <summary>A mesma chave já está guardada para outra região: chaves de regiões diferentes são independentes e não valem entre elas.</summary>
    KeyBelongsToAnotherRegion,
}

/// <summary>
/// Opcional: adaptadores de provedores que separam API Key, modelos habilitados e endpoint por região (Alibaba Model Studio). O destino de
/// cada região é montado pelo adaptador a partir de uma tabela FIXA de regiões (nunca de um endereço digitado ou do catálogo); o usuário
/// informa só a região, o Workspace ID e a chave. A chave e o Workspace ID de cada região ficam no cofre do sistema (<see cref="ISecretStore"/>),
/// numa entrada por região, e só são usados com o endereço da mesma região.
/// </summary>
public interface ICloudRegionalProvider
{
    IReadOnlyList<ProviderRegion> Regions { get; }

    /// <summary>O Workspace ID tem um formato aceito (vira parte do nome do host, então só letras, dígitos e hífen)?</summary>
    bool IsValidWorkspaceId(string? workspaceId);

    /// <summary>Regiões com credencial guardada neste computador.</summary>
    IReadOnlyList<string> ConfiguredRegions();

    /// <summary>Workspace ID guardado para a região, ou <c>null</c>.</summary>
    string? WorkspaceIdOf(string regionId);

    /// <summary>Host de destino da região para mostrar ao usuário: usa o Workspace guardado ou, sem ele, <c>{WorkspaceId}</c> no lugar.</summary>
    string HostFor(string regionId);

    /// <summary>Guarda o Workspace ID e a chave da região no cofre. Não faz rede.</summary>
    RegionSaveOutcome SaveRegion(string regionId, string workspaceId, string apiKey);

    void RemoveRegion(string regionId);

    /// <summary>
    /// Valida a combinação região, Workspace e chave no próprio provedor (só a chave vai ao host da região; nenhum dado do projeto).
    /// A chave de outra região, ou o Workspace de outra região, é recusada pelo provedor e aparece como credencial inválida.
    /// </summary>
    Task<ProviderConnection> ValidateRegionAsync(string regionId, CancellationToken cancellationToken);
}
