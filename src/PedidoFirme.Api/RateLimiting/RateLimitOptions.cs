using System.ComponentModel.DataAnnotations;

namespace PedidoFirme.Api.RateLimiting;

public sealed class RateLimitOptions
{
    public const string SectionName = "RateLimiting";

    // Peticiones simultáneas que atiende el servidor. La instancia gratuita de Render
    // tiene una fracción de CPU, así que lo que exceda se rechaza en lugar de encolarse.
    [Range(1, 1000)]
    public int MaxConcurrentRequests { get; init; } = 8;

    // Cupo por minuto de cada persona con token.
    [Range(1, 100_000)]
    public int TokenHolderPerMinute { get; init; } = 120;

    // Cupo por minuto de cada dirección IP sin token.
    [Range(1, 100_000)]
    public int AnonymousPerClientPerMinute { get; init; } = 30;

    // Cupo por minuto que comparten todas las peticiones sin token. Las que llegan desde
    // Claude salen de servidores de Anthropic y comparten IP, así que este tope es el que
    // de verdad acota la carga anónima.
    [Range(1, 100_000)]
    public int AnonymousTotalPerMinute { get; init; } = 90;
}
