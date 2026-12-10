namespace PedidoFirme.Domain.Evaluation;

public sealed record DecisionPolicy
{
    public static DecisionPolicy Default { get; } = new(0.30m);

    /// <summary>Tasa de devolución (0 a 1) desde la cual se pide el envío por adelantado.</summary>
    public decimal PrepaidShippingReturnRate { get; }

    public DecisionPolicy(decimal prepaidShippingReturnRate)
    {
        if (prepaidShippingReturnRate is <= 0m or > 1m)
            throw new DomainValidationException("El umbral de devolución debe ser mayor que 0 y como máximo 1.");

        PrepaidShippingReturnRate = prepaidShippingReturnRate;
    }
}
