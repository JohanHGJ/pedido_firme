namespace PedidoFirme.Domain.Evaluation;

public sealed record DispatchContext
{
    public OrderEconomics Economics { get; }
    public BuyerHistory? History { get; }
    public DecisionPolicy Policy { get; }

    // Ambos quedan nulos cuando el comprador no tiene pedidos terminados: sin tasa no hay valor esperado.
    public decimal? ReturnRate { get; }
    public decimal? ExpectedValue { get; }

    public DispatchContext(OrderEconomics economics, BuyerHistory? history, DecisionPolicy policy)
    {
        ArgumentNullException.ThrowIfNull(economics);
        ArgumentNullException.ThrowIfNull(policy);

        Economics = economics;
        History = history;
        Policy = policy;

        if (history is { HasFinishedOrders: true })
        {
            ReturnRate = history.NormalizedReturnRate;
            ExpectedValue = economics.ExpectedValue(ReturnRate.Value);
        }
    }
}
