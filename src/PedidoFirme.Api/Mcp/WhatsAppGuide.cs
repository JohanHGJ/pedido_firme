namespace PedidoFirme.Api.Mcp;

public sealed record GuideStep(int Number, string Action, string Detail);

public sealed record WhatsAppGuide(
    string Summary,
    IReadOnlyList<GuideStep> ReviewAChat,
    IReadOnlyList<GuideStep> ConnectOfficialApi,
    IReadOnlyList<string> SafetyRules);

public static class WhatsAppGuideContent
{
    public static WhatsAppGuide Guide { get; } = new(
        Summary:
            "Hay dos caminos. El primero funciona hoy sin conectar nada: exportar el chat del comprador y " +
            "pasárselo a Claude. El segundo es la API oficial de WhatsApp Business (Cloud API) de Meta, " +
            "para que los mensajes lleguen solos; requiere una cuenta de Meta para desarrolladores.",
        ReviewAChat:
        [
            new(1, "Abrir el chat del comprador en WhatsApp",
                "Solo la conversación de ese pedido. No hace falta compartir otros chats."),
            new(2, "Exportar el chat sin archivos multimedia",
                "En el chat: menú > Más > Exportar chat > Sin archivos. Se genera un archivo .txt."),
            new(3, "Adjuntar el archivo en Claude",
                "Pedir que lo revise con Pedido Firme. Claude identifica teléfono, producto, ciudad y precio."),
            new(4, "Claude consulta Dropi y evalúa el pedido",
                "Busca el producto y el envío en Dropi, el perfil del comprador por su teléfono y llama a evaluar_pedido."),
            new(5, "Revisar la recomendación y la respuesta sugerida",
                "El vendedor decide y envía la respuesta desde su propio WhatsApp. Pedido Firme no envía mensajes.")
        ],
        ConnectOfficialApi:
        [
            new(1, "Crear una cuenta en Meta for Developers",
                "En developers.facebook.com, con la cuenta de Facebook del negocio."),
            new(2, "Crear una app de tipo Business y agregar el producto WhatsApp",
                "Meta asigna un número de prueba gratuito para no tocar el número real mientras se prueba."),
            new(3, "Registrar el número propio como destinatario de prueba",
                "Meta envía un código de verificación a ese número."),
            new(4, "Configurar el webhook de mensajes",
                "Meta envía cada mensaje entrante a una URL HTTPS del servidor. En Pedido Firme este paso está en desarrollo."),
            new(5, "Guardar el token de acceso como secreto del servidor",
                "Nunca en el repositorio ni en el chat. El token temporal de Meta vence en 24 horas; en producción se usa un token de usuario del sistema.")
        ],
        SafetyRules:
        [
            "Usar solo la API oficial de Meta. Las herramientas que vinculan WhatsApp Web con un código QR " +
                "no son oficiales y pueden hacer que Meta bloquee el número.",
            "No leer mensajes de Facebook Marketplace con extensiones, scraping ni cookies: va contra los " +
                "términos de Meta y pone en riesgo la cuenta.",
            "Los chats contienen datos personales del comprador. Compartir solo la conversación del pedido " +
                "y no guardarla más tiempo del necesario (Ley 1581 de 2012).",
            "Pedido Firme no envía mensajes ni crea pedidos: la decisión y el envío siempre son del vendedor."
        ]);
}
