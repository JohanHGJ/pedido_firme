namespace PedidoFirme.Domain.Evaluation;

/// <summary>Montos en pesos colombianos (COP).</summary>
public sealed record OrderEconomics
{
    public decimal SalePrice { get; }
    public decimal ProductCost { get; }
    public decimal ShippingCost { get; }
    public decimal Commission { get; }

    public OrderEconomics(decimal salePrice, decimal productCost, decimal shippingCost, decimal commission = 0m)
    {
        if (salePrice <= 0m)
            throw new DomainValidationException("El precio de venta debe ser mayor que cero.");
        if (productCost < 0m)
            throw new DomainValidationException("El costo del producto no puede ser negativo.");
        if (shippingCost < 0m)
            throw new DomainValidationException("El costo del envío no puede ser negativo.");
        if (commission < 0m)
            throw new DomainValidationException("La comisión no puede ser negativa.");

        SalePrice = salePrice;
        ProductCost = productCost;
        ShippingCost = shippingCost;
        Commission = commission;
    }

    public decimal MarginIfDelivered => SalePrice - ProductCost - ShippingCost - Commission;

    // Dropi descuenta el flete de ida aunque el pedido se devuelva; el flete de vuelta no se cobra.
    public decimal LossIfReturned => ShippingCost;

    /// <summary>
    /// Tasa de devolución (0 a 1) desde la cual despachar deja de ser rentable.
    /// Es 0 cuando el pedido no deja margen ni siquiera si se entrega.
    /// </summary>
    public decimal BreakEvenReturnRate =>
        MarginIfDelivered <= 0m ? 0m : MarginIfDelivered / (MarginIfDelivered + LossIfReturned);

    public decimal ExpectedValue(decimal returnRate)
    {
        if (returnRate is < 0m or > 1m)
            throw new DomainValidationException("La probabilidad de devolución debe estar entre 0 y 1.");

        return (1m - returnRate) * MarginIfDelivered - returnRate * LossIfReturned;
    }
}
