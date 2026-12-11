using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace PedidoFirme.Api.Access;

public sealed class AccessControlMiddleware
{
    private const string Scheme = "Bearer ";

    private readonly RequestDelegate _next;
    private readonly bool _allowAnonymous;
    private readonly IReadOnlyList<(string Name, byte[] Hash)> _tokens;

    public AccessControlMiddleware(RequestDelegate next, IOptions<AccessOptions> options)
    {
        _next = next;
        _allowAnonymous = options.Value.AllowAnonymous;
        _tokens = options.Value.Tokens.Select(pair => (pair.Key, Hash(pair.Value))).ToList();
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var caller = Identify(context);

        if (caller is null)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.Headers.WWWAuthenticate = "Bearer";
            return;
        }

        caller.AttachTo(context);
        await _next(context);
    }

    private Caller? Identify(HttpContext context)
    {
        var header = context.Request.Headers.Authorization.ToString();

        if (string.IsNullOrEmpty(header))
            return _allowAnonymous ? Caller.Anonymous(ClientAddress.Resolve(context)) : null;

        // Un token presente pero inválido se rechaza en vez de tratarse como anónimo,
        // para que quien lo configuró mal se entere y no quede con el cupo reducido.
        if (!header.StartsWith(Scheme, StringComparison.OrdinalIgnoreCase))
            return null;

        var providedHash = Hash(header[Scheme.Length..].Trim());
        string? match = null;

        // Se recorren todos los tokens sin cortar al encontrar uno y se comparan en tiempo
        // constante, para que la duración de la respuesta no revele nada sobre ellos.
        foreach (var (name, hash) in _tokens)
        {
            if (CryptographicOperations.FixedTimeEquals(providedHash, hash))
                match = name;
        }

        return match is null ? null : Caller.TokenHolder(match);
    }

    private static byte[] Hash(string value) => SHA256.HashData(Encoding.UTF8.GetBytes(value));
}
