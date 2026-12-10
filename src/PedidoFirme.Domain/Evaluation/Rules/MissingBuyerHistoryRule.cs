namespace PedidoFirme.Domain.Evaluation.Rules;

public sealed class MissingBuyerHistoryRule : IDispatchRule
{
    public RuleOutcome? Apply(DispatchContext context)
    {
        if (context.History is null)
            return new RuleOutcome(DispatchDecision.ConfirmFirst, DecisionBasis.NoBuyerHistory);

        // Cero entregas y cero devoluciones significa que el comprador no tiene pedidos terminados,
        // no que sea mal comprador.
        if (!context.History.HasFinishedOrders)
            return new RuleOutcome(DispatchDecision.ConfirmFirst, DecisionBasis.NoFinishedOrders);

        return null;
    }
}
