namespace PedidoFirme.Domain.Evaluation.Rules;

public sealed class AcceptableRiskRule : IDispatchRule
{
    public RuleOutcome? Apply(DispatchContext context) =>
        context.ExpectedValue > 0m
            ? new RuleOutcome(DispatchDecision.Dispatch, DecisionBasis.AcceptableRisk)
            : null;
}
