using System.ComponentModel;
using ModelContextProtocol.Server;

namespace PedidoFirme.Api.Mcp;

[McpServerToolType]
public sealed class WhatsAppGuideTools
{
    [McpServerTool(
        Name = "guia_whatsapp",
        Title = "Guía para revisar chats de WhatsApp",
        ReadOnly = true,
        Idempotent = true,
        Destructive = false,
        OpenWorld = false,
        UseStructuredContent = true)]
    [Description(
        "Devuelve la guía para que el vendedor revise con Pedido Firme las conversaciones de WhatsApp de " +
        "sus compradores: cómo exportar un chat y pasárselo a Claude, cómo conectar la API oficial de " +
        "WhatsApp Business y las reglas de seguridad. Úsala cuando el vendedor pregunte cómo conectar " +
        "WhatsApp o cómo revisar los mensajes de un comprador. Muéstrale los pasos en orden.")]
    public WhatsAppGuide GetWhatsAppGuide() => WhatsAppGuideContent.Guide;
}
