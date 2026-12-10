using PedidoFirme.Domain.Evaluation;
using PedidoFirme.Domain.Evaluation.Rules;

namespace PedidoFirme.Domain.Tests.Evaluation;

public class DispatchRulesTests
{
    private static readonly OrderEconomics Enterizo = new(97_000m, 50_000m, 16_000m);

    private static DispatchContext Context(BuyerHistory? history) =>
        new(Enterizo, history, DecisionPolicy.Default);

    [Fact]
    public void Missing_history_rule_ignores_buyers_with_finished_orders()
    {
        Assert.Null(new MissingBuyerHistoryRule().Apply(Context(new BuyerHistory(80m, 20m))));
    }

    [Fact]
    public void Negative_expected_value_rule_ignores_profitable_orders()
    {
        Assert.Null(new NegativeExpectedValueRule().Apply(Context(new BuyerHistory(100m, 0m))));
    }

    [Fact]
    public void High_return_rate_rule_ignores_low_risk_buyers()
    {
        Assert.Null(new HighReturnRateRule().Apply(Context(new BuyerHistory(90m, 10m))));
    }

    [Fact]
    public void Rules_that_need_a_return_rate_ignore_buyers_without_history()
    {
        var context = Context(history: null);

        Assert.Null(new NegativeExpectedValueRule().Apply(context));
        Assert.Null(new HighReturnRateRule().Apply(context));
        Assert.Null(new AcceptableRiskRule().Apply(context));
    }
}
