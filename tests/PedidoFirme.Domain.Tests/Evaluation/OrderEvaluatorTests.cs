using PedidoFirme.Domain.Evaluation;
using PedidoFirme.Domain.Evaluation.Rules;

namespace PedidoFirme.Domain.Tests.Evaluation;

public class OrderEvaluatorTests
{
    // Enterizo de Halloween de DropsBlues: $97.000 de venta, ~$50.000 de costo, ~$16.000 de flete.
    private static readonly OrderEconomics Enterizo = new(salePrice: 97_000m, productCost: 50_000m, shippingCost: 16_000m);

    private readonly OrderEvaluator _evaluator = new(DispatchRules.Default);

    [Fact]
    public void Without_history_asks_to_confirm_first()
    {
        var result = _evaluator.Evaluate(Enterizo, history: null);

        Assert.Equal(DispatchDecision.ConfirmFirst, result.Decision);
        Assert.Equal(DecisionBasis.NoBuyerHistory, result.Basis);
        Assert.Null(result.ReturnRate);
        Assert.Null(result.ExpectedValue);
        Assert.Equal(31_000m, result.MarginIfDelivered);
    }

    [Fact]
    public void Buyer_without_finished_orders_is_missing_data_not_a_bad_buyer()
    {
        var result = _evaluator.Evaluate(Enterizo, new BuyerHistory(0m, 0m));

        Assert.Equal(DispatchDecision.ConfirmFirst, result.Decision);
        Assert.Equal(DecisionBasis.NoFinishedOrders, result.Basis);
        Assert.Null(result.ExpectedValue);
    }

    [Fact]
    public void Reliable_buyer_is_dispatched()
    {
        var result = _evaluator.Evaluate(Enterizo, new BuyerHistory(100m, 0m));

        Assert.Equal(DispatchDecision.Dispatch, result.Decision);
        Assert.Equal(DecisionBasis.AcceptableRisk, result.Basis);
        Assert.Equal(0m, result.ReturnRate);
        Assert.Equal(31_000m, result.ExpectedValue);
    }

    [Fact]
    public void Half_returns_still_profitable_but_asks_for_prepaid_shipping()
    {
        var result = _evaluator.Evaluate(Enterizo, new BuyerHistory(50m, 50m));

        Assert.Equal(DispatchDecision.RequestPrepaidShipping, result.Decision);
        Assert.Equal(DecisionBasis.HighReturnRate, result.Basis);
        Assert.Equal(7_500m, result.ExpectedValue);
    }

    [Fact]
    public void Return_rate_above_break_even_is_not_dispatched_cash_on_delivery()
    {
        var result = _evaluator.Evaluate(Enterizo, new BuyerHistory(33.33m, 66.67m));

        Assert.Equal(DispatchDecision.DoNotDispatchCashOnDelivery, result.Decision);
        Assert.Equal(DecisionBasis.NegativeExpectedValue, result.Basis);
        Assert.True(result.ExpectedValue < 0m);
    }

    [Fact]
    public void Orders_in_transit_are_excluded_from_the_return_rate()
    {
        // 40 % entregado, 10 % devuelto, 50 % en tránsito: 20 % sobre pedidos terminados.
        var result = _evaluator.Evaluate(Enterizo, new BuyerHistory(40m, 10m));

        Assert.Equal(0.2m, result.ReturnRate);
        Assert.Equal(DispatchDecision.Dispatch, result.Decision);
    }

    [Fact]
    public void Product_sold_below_cost_is_never_dispatched_cash_on_delivery()
    {
        var losing = new OrderEconomics(salePrice: 60_000m, productCost: 50_000m, shippingCost: 16_000m);

        var result = _evaluator.Evaluate(losing, new BuyerHistory(100m, 0m));

        Assert.Equal(DispatchDecision.DoNotDispatchCashOnDelivery, result.Decision);
        Assert.Equal(0m, result.BreakEvenReturnRate);
    }

    [Fact]
    public void Seller_can_raise_the_prepaid_threshold()
    {
        var result = _evaluator.Evaluate(Enterizo, new BuyerHistory(50m, 50m), new DecisionPolicy(0.60m));

        Assert.Equal(DispatchDecision.Dispatch, result.Decision);
    }

    [Fact]
    public void New_rules_can_be_added_without_changing_the_evaluator()
    {
        var evaluator = new OrderEvaluator([new AlwaysConfirmRule(), .. DispatchRules.Default]);

        var result = evaluator.Evaluate(Enterizo, new BuyerHistory(100m, 0m));

        Assert.Equal(DispatchDecision.ConfirmFirst, result.Decision);
    }

    [Fact]
    public void Evaluator_requires_at_least_one_rule()
    {
        Assert.Throws<ArgumentException>(() => new OrderEvaluator([]));
    }

    [Fact]
    public void Evaluator_fails_loudly_when_no_rule_applies()
    {
        var evaluator = new OrderEvaluator([new MissingBuyerHistoryRule()]);

        Assert.Throws<InvalidOperationException>(() => evaluator.Evaluate(Enterizo, new BuyerHistory(100m, 0m)));
    }

    private sealed class AlwaysConfirmRule : IDispatchRule
    {
        public RuleOutcome? Apply(DispatchContext context) =>
            new(DispatchDecision.ConfirmFirst, DecisionBasis.NoBuyerHistory);
    }
}
