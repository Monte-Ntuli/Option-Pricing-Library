using OptionPricing.Core.Models;
using OptionPricing.Core.Pricers;

namespace OptionPricing.Tests.Pricers;

public class MonteCarloPricerTests
{
    private static readonly MarketData Market = new(spot: 100, riskFreeRate: 0.05, volatility: 0.2, dividendYield: 0.01);

    [Theory]
    [InlineData(OptionType.Call)]
    [InlineData(OptionType.Put)]
    public void Price_IsWithinFourStandardErrorsOfBlackScholes(OptionType type)
    {
        var option = new Option(type, 105, 1.0);

        var result = new MonteCarloPricer(paths: 200_000, seed: 7).Price(option, Market);
        double exact = new BlackScholesPricer().Price(option, Market).Price;

        double standardError = result.StandardError.GetValueOrDefault();
        double error = Math.Abs(result.Price - exact);
        Assert.True(standardError > 0.0, "Monte Carlo should report a standard error.");
        Assert.True(
            error < 4.0 * standardError,
            $"Monte Carlo {result.Price:F4} vs Black-Scholes {exact:F4}: error {error:F4}, standard error {standardError:F4}.");
    }

    [Fact]
    public void Price_SameSeedGivesSamePrice()
    {
        var option = new Option(OptionType.Call, 100, 1.0);

        double first = new MonteCarloPricer(seed: 1).Price(option, Market).Price;
        double second = new MonteCarloPricer(seed: 1).Price(option, Market).Price;

        Assert.Equal(first, second);
    }

    [Fact]
    public void Price_AntitheticVariatesReduceStandardError()
    {
        var option = new Option(OptionType.Call, 100, 1.0);

        var plain = new MonteCarloPricer(paths: 50_000, antithetic: false).Price(option, Market);
        var antithetic = new MonteCarloPricer(paths: 50_000, antithetic: true).Price(option, Market);

        Assert.True(
            antithetic.StandardError < plain.StandardError,
            $"Antithetic {antithetic.StandardError} should be below plain {plain.StandardError}.");
    }

    [Fact]
    public void Price_RejectsAmericanOptions()
    {
        var american = new Option(OptionType.Put, 100, 1.0, ExerciseStyle.American);

        Assert.Throws<NotSupportedException>(() => new MonteCarloPricer().Price(american, Market));
    }
}
