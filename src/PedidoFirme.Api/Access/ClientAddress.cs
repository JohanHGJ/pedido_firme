using System.Net;

namespace PedidoFirme.Api.Access;

public static class ClientAddress
{
    // Render atiende el tráfico detrás de Cloudflare, que escribe la IP real del cliente
    // en CF-Connecting-IP y reemplaza cualquier valor que el cliente haya enviado.
    // X-Forwarded-For y True-Client-IP no sirven: Render deja pasar lo que mande el
    // cliente, así que se pueden falsificar para saltarse el cupo por IP.
    private const string ClientIpHeader = "CF-Connecting-IP";

    public static string Resolve(HttpContext context)
    {
        var header = context.Request.Headers[ClientIpHeader].ToString();

        if (IPAddress.TryParse(header, out var forwarded))
            return forwarded.ToString();

        return context.Connection.RemoteIpAddress?.ToString() ?? "desconocida";
    }
}
