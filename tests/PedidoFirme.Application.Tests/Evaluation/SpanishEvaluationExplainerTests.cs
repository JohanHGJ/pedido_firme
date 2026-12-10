using PedidoFirme.Application.Evaluation;
using PedidoFirme.Domain.Evaluation;
using PedidoFirme.Domain.Evaluation.Rules;

namespace PedidoFirme.Application.Tests.Evaluation;

public class SpanishEvaluationExplainerTests
{
    private static readonly OrderEconomics Enterizo = new(97_000m, 50_000m, 16_000m);

    private readonly OrderEvaluator _evaluator = new(DispatchRules.Default);
    private readonly SpanishEvaluationExplainer _explainer = new();

    [Fact]
    public void Prepaid_shipping_explanation_states_the_amount_to_ask_for()
    {
        var evaluation = _evaluator.Evaluate(Enterizo, new BuyerHistory(50m, 50m));

        var text = _explainer.Explain(evaluation);

        Assert.Contains("7.500", text);
        Assert.Contains("16.000", text);
        Assert.Contains("por adelantado", text);
    }

    [Fact]
    public void Losing_order_explanation_states_the_average_loss()
    {
        var evaluation = _evaluator.Evaluate(Enterizo, new BuyerHistory(33.33m, 66.67m));

        var text = _explainer.Explain(evaluation);

        Assert.Contains("pierde", text);
        Assert.Contains("pago anticipado", text);
    }

    [Fact]
    public void Dispatch_explanation_states_the_return_rate()
    {
        var evaluation = _evaluator.Evaluate(Enterizo, new BuyerHistory(40m, 10m));

        Assert.Contains("20", _explainer.Explain(evaluation));
    }

    [Theory]
    [InlineData(DecisionBasis.NoBuyerHistory)]
    [InlineData(DecisionBasis.NoFinishedOrders)]
    public void Missing_data_explanations_ask_to_confirm(DecisionBasis basis)
    {
        var evaluation = new OrderEvaluation(DispatchDecision.ConfirmFirst, basis, 31_000m, 16_000m, 0.66m, null, null);

        Assert.Contains("Confirma", _explainer.Explain(evaluation));
    }

    [Fact]
    public void Every_decision_basis_has_an_explanation()
    {
        foreach (var basis in Enum.GetValues<DecisionBasis>())
        {
            var evaluation = new OrderEvaluation(DispatchDecision.Dispatch, basis, 31_000m, 16_000m, 0.66m, 0.1m, 26_300m);

            Assert.False(string.IsNullOrWhiteSpace(_explainer.Explain(evaluation)));
        }
    }

    [Fact]
    public void Inconsistent_evaluation_is_rejected()
    {
        var evaluation = new OrderEvaluation(DispatchDecision.Dispatch, DecisionBasis.AcceptableRisk, 31_000m, 16_000m, 0.66m, null, null);

        Assert.Throws<InvalidOperationException>(() => _explainer.Explain(evaluation));
    }
}
