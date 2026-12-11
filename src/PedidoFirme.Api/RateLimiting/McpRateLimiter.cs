using System.Threading.RateLimiting;
using PedidoFirme.Api.Access;

namespace PedidoFirme.Api.RateLimiting;

public static class McpRateLimiter
{
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);

    // Una petición pasa solo si obtiene permiso de los tres limitadores, en orden:
    // capacidad del servidor, cupo de quien llama y cupo total de los anónimos.
    public static PartitionedRateLimiter<HttpContext> Create(RateLimitOptions options) =>
        PartitionedRateLimiter.CreateChained(
            ServerCapacity(options),
            PerCaller(options),
            AnonymousPool(options));

    private static PartitionedRateLimiter<HttpContext> ServerCapacity(RateLimitOptions options) =>
        PartitionedRateLimiter.Create<HttpContext, string>(_ =>
            RateLimitPartition.GetConcurrencyLimiter("servidor", _ => new ConcurrencyLimiterOptions
            {
                PermitLimit = options.MaxConcurrentRequests,
                QueueLimit = 0
            }));

    private static PartitionedRateLimiter<HttpContext> PerCaller(RateLimitOptions options) =>
        PartitionedRateLimiter.Create<HttpContext, string>(context =>
        {
            var caller = Caller.From(context);

            return caller.Kind == CallerKind.TokenHolder
                ? FixedWindow($"token:{caller.Id}", options.TokenHolderPerMinute)
                : FixedWindow($"ip:{caller.Id}", options.AnonymousPerClientPerMinute);
        });

    private static PartitionedRateLimiter<HttpContext> AnonymousPool(RateLimitOptions options) =>
        PartitionedRateLimiter.Create<HttpContext, string>(context =>
            Caller.From(context).Kind == CallerKind.Anonymous
                ? FixedWindow("anonimos", options.AnonymousTotalPerMinute)
                : RateLimitPartition.GetNoLimiter("con-token"));

    private static RateLimitPartition<string> FixedWindow(string key, int permitsPerMinute) =>
        RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = permitsPerMinute,
            Window = Window,
            QueueLimit = 0,
            AutoReplenishment = true
        });
}
