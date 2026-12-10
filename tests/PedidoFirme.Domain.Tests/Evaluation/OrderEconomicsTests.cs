using PedidoFirme.Domain.Evaluation;

namespace PedidoFirme.Domain.Tests.Evaluation;

public class OrderEconomicsTests
{
    [Fact]
    public void Computes_margin_loss_and_break_even()
    {
        var economics = new OrderEconomics(97_000m, 50_000m, 16_000m);

        Assert.Equal(31_000m, economics.MarginIfDelivered);
        Assert.Equal(16_000m, economics.LossIfReturned);
        Assert.Equal(31m / 47m, economics.BreakEvenReturnRate);
    }

    [Fact]
    public void Expensive_shipping_lowers_the_break_even_rate()
    {
        var farCity = new OrderEconomics(97_000m, 50_000m, shippingCost: 25_000m);

        Assert.Equal(22m / 47m, farCity.BreakEvenReturnRate);
    }

    [Fact]
    public void Commission_reduces_the_margin()
    {
        var withCommission = new OrderEconomics(97_000m, 50_000m, 16_000m, commission: 4_850m);

        Assert.Equal(26_150m, withCommission.MarginIfDelivered);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1.01)]
    public void Expected_value_rejects_rates_outside_zero_and_one(decimal returnRate)
    {
        var economics = new OrderEconomics(97_000m, 50_000m, 16_000m);

        Assert.Throws<DomainValidationException>(() => economics.ExpectedValue(returnRate));
    }

    [Theory]
    [InlineData(0, 50_000, 16_000, 0)]
    [InlineData(97_000, -1, 16_000, 0)]
    [InlineData(97_000, 50_000, -1, 0)]
    [InlineData(97_000, 50_000, 16_000, -1)]
    public void Invalid_values_are_rejected(decimal price, decimal cost, decimal shipping, decimal commission)
    {
        Assert.Throws<DomainValidationException>(() => new OrderEconomics(price, cost, shipping, commission));
    }
}
