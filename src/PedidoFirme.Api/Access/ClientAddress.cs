using System.Net;

namespace PedidoFirme.Api.Access;

public static class ClientAddress
{
    // Render atiende el tráfico detrás de Cloudflare, que escribe la IP real del cliente
    // en True-Client-IP. No se usa X-Forwarded-For porque el proxy de Render conserva lo
    // que envíe el cliente y solo agrega al final, así que se puede falsificar.
    private const string TrueClientIpHeader = "True-Client-IP";

    public static string Resolve(HttpContext context)
    {
        var header = context.Request.Headers[TrueClientIpHeader].ToString();

        if (IPAddress.TryParse(header, out var forwarded))
            return forwarded.ToString();

        return context.Connection.RemoteIpAddress?.ToString() ?? "desconocida";
    }
}
