using PedidoFirme.Domain.Evaluation.Rules;

namespace PedidoFirme.Domain.Evaluation;

public sealed class OrderEvaluator : IOrderEvaluator
{
    private readonly IReadOnlyList<IDispatchRule> _rules;

    public OrderEvaluator(IEnumerable<IDispatchRule> rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        _rules = rules.ToList();

        if (_rules.Count == 0)
            throw new ArgumentException("Se necesita al menos una regla de despacho.", nameof(rules));
    }

    public OrderEvaluation Evaluate(OrderEconomics economics, BuyerHistory? history, DecisionPolicy? policy = null)
    {
        var context = new DispatchContext(economics, history, policy ?? DecisionPolicy.Default);

        var outcome = _rules
            .Select(rule => rule.Apply(context))
            .FirstOrDefault(result => result is not null)
            ?? throw new InvalidOperationException("Ninguna regla de despacho aplicó al pedido.");

        return new OrderEvaluation(
            outcome.Decision,
            outcome.Basis,
            economics.MarginIfDelivered,
            economics.LossIfReturned,
            economics.BreakEvenReturnRate,
            context.ReturnRate,
            context.ExpectedValue);
    }
}
