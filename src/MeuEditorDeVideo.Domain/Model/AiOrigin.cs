// Desenvolvido por Diego Mendes Rodrigues - https://www.linkedin.com/in/diegomendesrodrigues/
namespace MeuEditorDeVideo.Domain.Model;

/// <summary>
/// De onde veio uma mídia gerada pela IA na nuvem: provedor, modelo, endpoint e tarefa. Fica no projeto (<c>.med</c>) para
/// rastreabilidade. O texto do pedido (<see cref="Prompt"/>) só é gravado se o usuário escolher; por padrão é nulo, para que um
/// projeto compartilhado não revele o que foi pedido. Nunca guarda chave de API.
/// </summary>
public sealed record AiOrigin
{
    public required string ProviderId { get; init; }
    public required string ModelId { get; init; }
    public string? EndpointId { get; init; }
    public Guid JobId { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public string? Prompt { get; init; }
}
