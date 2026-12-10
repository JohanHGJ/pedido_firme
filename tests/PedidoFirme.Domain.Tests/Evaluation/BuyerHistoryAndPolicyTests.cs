using PedidoFirme.Domain.Evaluation;

namespace PedidoFirme.Domain.Tests.Evaluation;

public class BuyerHistoryAndPolicyTests
{
    [Fact]
    public void Return_rate_without_finished_orders_is_rejected()
    {
        var history = new BuyerHistory(0m, 0m);

        Assert.Throws<DomainValidationException>(() => history.NormalizedReturnRate);
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(101, 0)]
    [InlineData(0, 101)]
    [InlineData(60, 50)]
    public void Invalid_history_is_rejected(decimal delivered, decimal returned)
    {
        Assert.Throws<DomainValidationException>(() => new BuyerHistory(delivered, returned));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1.01)]
    public void Invalid_policy_is_rejected(decimal threshold)
    {
        Assert.Throws<DomainValidationException>(() => new DecisionPolicy(threshold));
    }
}
