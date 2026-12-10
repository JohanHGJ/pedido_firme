using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace PedidoFirme.Api.Authentication;

public sealed class BearerTokenMiddleware
{
    private const string Scheme = "Bearer ";

    private readonly RequestDelegate _next;
    private readonly byte[] _expectedTokenHash;

    public BearerTokenMiddleware(RequestDelegate next, IOptions<ApiTokenOptions> options)
    {
        _next = next;
        _expectedTokenHash = Hash(options.Value.ApiToken);
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!IsAuthorized(context.Request))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.Headers.WWWAuthenticate = "Bearer";
            return;
        }

        await _next(context);
    }

    private bool IsAuthorized(HttpRequest request)
    {
        var header = request.Headers.Authorization.ToString();

        if (!header.StartsWith(Scheme, StringComparison.OrdinalIgnoreCase))
            return false;

        var providedToken = header[Scheme.Length..].Trim();

        // Se comparan los hashes en tiempo constante para que el tiempo de respuesta
        // no revele cuántos caracteres del token coinciden.
        return CryptographicOperations.FixedTimeEquals(Hash(providedToken), _expectedTokenHash);
    }

    private static byte[] Hash(string value) => SHA256.HashData(Encoding.UTF8.GetBytes(value));
}
