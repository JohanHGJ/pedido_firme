namespace PedidoFirme.Domain.Evaluation.Rules;

public sealed class HighReturnRateRule : IDispatchRule
{
    public RuleOutcome? Apply(DispatchContext context) =>
        context.ReturnRate >= context.Policy.PrepaidShippingReturnRate
            ? new RuleOutcome(DispatchDecision.RequestPrepaidShipping, DecisionBasis.HighReturnRate)
            : null;
}
