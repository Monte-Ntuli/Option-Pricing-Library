using OptionPricing.Core.Models;
using OptionPricing.Core.Pricers;
using OptionPricing.Core.Sensitivities;

namespace OptionPricing.Tests.Sensitivities;

public class FiniteDifferenceGreeksTests
{
    [Theory]
    [InlineData(OptionType.Call, 90.0)]
    [InlineData(OptionType.Call, 110.0)]
    [InlineData(OptionType.Put, 90.0)]
    [InlineData(OptionType.Put, 110.0)]
    public void Compute_MatchesAnalyticBlackScholesGreeks(OptionType type, double strike)
    {
        var pricer = new BlackScholesPricer();
        var option = new Option(type, strike, 1.0);
        var market = new MarketData(spot: 100, riskFreeRate: 0.06, volatility: 0.25, dividendYield: 0.02);

        var analytic = pricer.CalculateGreeks(option, market);
        var numeric = new FiniteDifferenceGreeks(pricer).Compute(option, market);

        Assert.Equal(analytic.Delta, numeric.Delta, 1e-4);
        Assert.Equal(analytic.Gamma, numeric.Gamma, 1e-4);
        Assert.Equal(analytic.Vega, numeric.Vega, 1e-3);
        Assert.Equal(analytic.Theta, numeric.Theta, 1e-2);
        Assert.Equal(analytic.Rho, numeric.Rho, 1e-3);
    }

    [Fact]
    public void Compute_GivesSensibleGreeksForAmericanPutOnBinomialTree()
    {
        var option = new Option(OptionType.Put, 50, 5.0 / 12.0, ExerciseStyle.American);
        var market = new MarketData(spot: 50, riskFreeRate: 0.10, volatility: 0.40);

        var greeks = new FiniteDifferenceGreeks(new BinomialTreePricer(steps: 500)).Compute(option, market);

        Assert.InRange(greeks.Delta, -1.0, 0.0);
        Assert.True(greeks.Gamma > 0.0, $"Gamma should be positive, was {greeks.Gamma}.");
        Assert.True(greeks.Vega > 0.0, $"Vega should be positive, was {greeks.Vega}.");
    }

    [Fact]
    public void Constructor_RejectsNullPricer()
    {
        Assert.Throws<ArgumentNullException>(() => new FiniteDifferenceGreeks(null!));
    }
}
