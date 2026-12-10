namespace PedidoFirme.Api.Mcp;

/// <summary>
/// Montos en COP y tasas de 0 a 1. <see cref="ReturnRate"/> y <see cref="ExpectedValue"/>
/// son nulos cuando el comprador no tiene pedidos terminados.
/// </summary>
public sealed record OrderEvaluationResult(
    string Decision,
    string Basis,
    string Explanation,
    decimal MarginIfDelivered,
    decimal LossIfReturned,
    decimal BreakEvenReturnRate,
    decimal? ReturnRate,
    decimal? ExpectedValue,
    OrderEvaluationInput Input);

/// <summary>Los datos recibidos, devueltos tal cual para que cada decisión se pueda rastrear.</summary>
public sealed record OrderEvaluationInput(
    decimal SalePrice,
    decimal ProductCost,
    decimal ShippingCost,
    decimal Commission,
    decimal? DeliveryPercent,
    decimal? ReturnPercent,
    decimal PrepaidShippingReturnRate);
