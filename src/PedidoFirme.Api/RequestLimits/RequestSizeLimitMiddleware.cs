using Microsoft.AspNetCore.Http.Features;

namespace PedidoFirme.Api.RequestLimits;

public sealed class RequestSizeLimitMiddleware(RequestDelegate next)
{
    // Las llamadas a las herramientas pesan unos cientos de bytes; un cuerpo más grande
    // solo puede ser un error o un intento de agotar memoria.
    public const long MaxBodyBytes = 16 * 1024;

    public async Task InvokeAsync(HttpContext context)
    {
        // Rechazo inmediato cuando el cliente declara el tamaño, sin leer el cuerpo.
        if (context.Request.ContentLength > MaxBodyBytes)
        {
            context.Response.StatusCode = StatusCodes.Status413PayloadTooLarge;
            return;
        }

        // Para cuerpos sin tamaño declarado, el servidor corta la lectura al pasar el límite.
        var sizeFeature = context.Features.Get<IHttpMaxRequestBodySizeFeature>();
        if (sizeFeature is { IsReadOnly: false })
            sizeFeature.MaxRequestBodySize = MaxBodyBytes;

        await next(context);
    }
}
