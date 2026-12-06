using OptionPricing.Core.Models;

namespace OptionPricing.Tests.Models;

public class ModelValidationTests
{
    [Theory]
    [InlineData(0.0)]
    [InlineData(-5.0)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void Option_RejectsInvalidStrike(double strike)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Option(OptionType.Call, strike, 1.0));
    }

    [Fact]
    public void Option_RejectsNegativeExpiry()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Option(OptionType.Call, 100, -0.1));
    }

    [Theory]
    [InlineData(0.0, 0.05, 0.2)]
    [InlineData(100.0, 0.05, 0.0)]
    [InlineData(100.0, double.NaN, 0.2)]
    public void MarketData_RejectsInvalidInputs(double spot, double rate, double volatility)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new MarketData(spot, rate, volatility));
    }

    [Fact]
    public void MarketData_AllowsNegativeRates()
    {
        var market = new MarketData(spot: 100, riskFreeRate: -0.005, volatility: 0.2);

        Assert.Equal(-0.005, market.RiskFreeRate);
    }

    [Theory]
    [InlineData(OptionType.Call, 120.0, 20.0)]
    [InlineData(OptionType.Call, 80.0, 0.0)]
    [InlineData(OptionType.Put, 80.0, 20.0)]
    [InlineData(OptionType.Put, 120.0, 0.0)]
    public void Option_PayoffIsIntrinsicValue(OptionType type, double spot, double expected)
    {
        Assert.Equal(expected, new Option(type, 100, 1.0).Payoff(spot));
    }
}
