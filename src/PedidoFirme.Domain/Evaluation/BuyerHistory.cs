namespace PedidoFirme.Domain.Evaluation;

/// <summary>
/// Porcentajes de 0 a 100 tal como los entrega Dropi. Se calculan sobre todos los pedidos del
/// comprador, incluidos los que siguen en tránsito, así que entregas y devoluciones no suman 100.
/// </summary>
public sealed record BuyerHistory
{
    public decimal DeliveryPercent { get; }
    public decimal ReturnPercent { get; }

    public BuyerHistory(decimal deliveryPercent, decimal returnPercent)
    {
        if (deliveryPercent is < 0m or > 100m)
            throw new DomainValidationException("El porcentaje de entrega debe estar entre 0 y 100.");
        if (returnPercent is < 0m or > 100m)
            throw new DomainValidationException("El porcentaje de devolución debe estar entre 0 y 100.");
        if (deliveryPercent + returnPercent > 100m)
            throw new DomainValidationException("Entregas y devoluciones no pueden sumar más de 100 %.");

        DeliveryPercent = deliveryPercent;
        ReturnPercent = returnPercent;
    }

    public bool HasFinishedOrders => DeliveryPercent + ReturnPercent > 0m;

    // Excluye los pedidos en tránsito: la tasa se mide solo sobre los que ya se entregaron o volvieron.
    public decimal NormalizedReturnRate
    {
        get
        {
            if (!HasFinishedOrders)
                throw new DomainValidationException("El comprador no tiene pedidos terminados para calcular la tasa.");
            return ReturnPercent / (DeliveryPercent + ReturnPercent);
        }
    }
}
