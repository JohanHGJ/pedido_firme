namespace PedidoFirme.Api.Mcp;

public static class ServerInstructions
{
    // Claude recibe este texto al conectarse y lo usa para saber cómo combinar estas
    // herramientas con el conector de Dropi.
    public const string Text =
        "Pedido Firme ayuda a vendedores de Dropi a decidir si despachar un pedido contraentrega. " +
        "Cuando el vendedor comparta la conversación de WhatsApp de un comprador: identifica el teléfono, " +
        "el producto, la ciudad y el precio acordado; con el conector de Dropi consulta el costo del producto, " +
        "cotiza el envío a esa ciudad y busca el perfil del comprador por su teléfono; luego llama a " +
        "evaluar_pedido y presenta la decisión con una respuesta sugerida para el comprador. " +
        "Nunca envíes mensajes ni crees pedidos sin que el vendedor lo pida. " +
        "Si el vendedor pregunta cómo conectar WhatsApp, llama a guia_whatsapp.";
}
