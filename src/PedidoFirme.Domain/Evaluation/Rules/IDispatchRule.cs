namespace PedidoFirme.Domain.Evaluation.Rules;

public interface IDispatchRule
{
    /// <returns>El resultado de la regla, o nulo si la regla no aplica a este pedido.</returns>
    RuleOutcome? Apply(DispatchContext context);
}

public sealed record RuleOutcome(DispatchDecision Decision, DecisionBasis Basis);
