namespace PedidoFirme.Api.Info;

public static class ApiInfoEndpoints
{
    private const string Documentation = "https://github.com/JohanHGJ/pedido_firme#readme";

    private static readonly object Description = new
    {
        name = "Pedido Firme",
        type = "API / servidor MCP",
        description =
            "Ayuda a vendedores de contraentrega en Dropi a decidir si despachar un pedido, pedir el envío " +
            "por adelantado o confirmar primero. Se usa desde Claude como conector MCP; no tiene interfaz web.",
        documentation = Documentation,
        endpoints = new[]
        {
            new { path = "/mcp", method = "POST", use = "Protocolo MCP. Agrégalo en Claude como conector personalizado." },
            new { path = "/health", method = "GET", use = "Estado del servicio." }
        },
        tools = new[]
        {
            new { name = "evaluar_pedido", use = "Calcula la decisión de despacho de un pedido contraentrega." },
            new { name = "guia_whatsapp", use = "Explica cómo revisar con Claude los chats de WhatsApp de los compradores." }
        }
    };

    public static void MapApiInfo(this WebApplication app)
    {
        app.MapGet("/", () => Results.Ok(Description));

        // Cualquier ruta desconocida responde en JSON con el enlace a la documentación,
        // en lugar de una página de error vacía.
        app.MapFallback(() => Results.Json(
            new
            {
                error = "Ruta no encontrada.",
                message = "Pedido Firme es una API, no una página web. Revisa la documentación para usarla.",
                documentation = Documentation
            },
            statusCode: StatusCodes.Status404NotFound));
    }
}
