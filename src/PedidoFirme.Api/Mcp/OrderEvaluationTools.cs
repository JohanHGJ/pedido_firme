using System.ComponentModel;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using PedidoFirme.Application.Evaluation;
using PedidoFirme.Domain.Evaluation;

namespace PedidoFirme.Api.Mcp;

[McpServerToolType]
public sealed class OrderEvaluationTools(
    IOrderEvaluator evaluator,
    IEvaluationExplainer explainer,
    ILogger<OrderEvaluationTools> logger)
{
    [McpServerTool(
        Name = "evaluar_pedido",
        Title = "Evaluar pedido contraentrega",
        ReadOnly = true,
        Idempotent = true,
        Destructive = false,
        OpenWorld = false,
        UseStructuredContent = true)]
    [Description(
        "Decide si conviene despachar un pedido contraentrega de Dropi, pedir el envío por adelantado " +
        "o confirmar primero. Calcula la utilidad si se entrega, la pérdida si se devuelve y el valor " +
        "esperado. Todos los montos van en pesos colombianos (COP). Obtén el costo del producto del " +
        "catálogo de Dropi, el costo del envío con la cotización de Dropi para la ciudad de destino y " +
        "los porcentajes de entrega y devolución con el perfil del comprador en Dropi a partir de su " +
        "teléfono. Si no hay teléfono o Dropi no encuentra al comprador, omite ambos porcentajes.")]
    public OrderEvaluationResult EvaluateOrder(
        [Description("Precio de venta al cliente en COP, con el envío incluido si así se publicó.")]
        decimal salePrice,
        [Description("Costo del producto para el vendedor en COP (precio de proveedor en Dropi).")]
        decimal productCost,
        [Description("Costo del envío en COP según la cotización de Dropi para la ciudad de destino.")]
        decimal shippingCost,
        [Description("Comisión por pedido en COP. Cero si no aplica.")]
        decimal commission = 0m,
        [Description("Porcentaje de pedidos entregados del comprador (0 a 100), tal como lo da Dropi.")]
        decimal? deliveryPercent = null,
        [Description("Porcentaje de pedidos devueltos del comprador (0 a 100), tal como lo da Dropi.")]
        decimal? returnPercent = null,
        [Description("Tasa de devolución (0 a 1) desde la cual pedir el envío por adelantado. Por defecto 0,30.")]
        decimal? prepaidShippingReturnRate = null)
    {
        if (deliveryPercent.HasValue != returnPercent.HasValue)
            throw new McpException("Envía ambos porcentajes del comprador (entrega y devolución) u omite los dos.");

        try
        {
            var economics = new OrderEconomics(salePrice, productCost, shippingCost, commission);
            var history = deliveryPercent.HasValue
                ? new BuyerHistory(deliveryPercent.Value, returnPercent!.Value)
                : null;
            var policy = prepaidShippingReturnRate.HasValue
                ? new DecisionPolicy(prepaidShippingReturnRate.Value)
                : DecisionPolicy.Default;

            var evaluation = evaluator.Evaluate(economics, history, policy);

            logger.LogInformation(
                "Pedido evaluado: {Decision} ({Basis}), valor esperado {ExpectedValue}",
                evaluation.Decision, evaluation.Basis, evaluation.ExpectedValue);

            return new OrderEvaluationResult(
                evaluation.Decision.ToString(),
                evaluation.Basis.ToString(),
                explainer.Explain(evaluation),
                Pesos(evaluation.MarginIfDelivered),
                Pesos(evaluation.LossIfReturned),
                Rate(evaluation.BreakEvenReturnRate),
                evaluation.ReturnRate is { } rate ? Rate(rate) : null,
                evaluation.ExpectedValue is { } value ? Pesos(value) : null,
                new OrderEvaluationInput(
                    salePrice, productCost, shippingCost, commission,
                    deliveryPercent, returnPercent, policy.PrepaidShippingReturnRate));
        }
        catch (DomainValidationException ex)
        {
            // El SDK oculta el mensaje de cualquier otra excepción; McpException lo entrega al cliente.
            throw new McpException(ex.Message);
        }
    }

    private static decimal Pesos(decimal amount) => Math.Round(amount, 0, MidpointRounding.AwayFromZero);

    private static decimal Rate(decimal rate) => Math.Round(rate, 4, MidpointRounding.AwayFromZero);
}
