namespace PedidoFirme.Domain.Evaluation.Rules;

public sealed class NegativeExpectedValueRule : IDispatchRule
{
    public RuleOutcome? Apply(DispatchContext context) =>
        context.ExpectedValue <= 0m
            ? new RuleOutcome(DispatchDecision.DoNotDispatchCashOnDelivery, DecisionBasis.NegativeExpectedValue)
            : null;
}
