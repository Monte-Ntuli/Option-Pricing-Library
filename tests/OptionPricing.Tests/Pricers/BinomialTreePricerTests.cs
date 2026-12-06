using OptionPricing.Core.Models;
using OptionPricing.Core.Pricers;

namespace OptionPricing.Tests.Pricers;

public class BinomialTreePricerTests
{
    // Hull, Options, Futures and Other Derivatives: American put, S=50, K=50, r=10%, σ=40%, T=5 months.
    private static readonly MarketData HullMarket = new(spot: 50, riskFreeRate: 0.10, volatility: 0.40);
    private static readonly Option HullAmericanPut = new(OptionType.Put, 50, 5.0 / 12.0, ExerciseStyle.American);

    [Fact]
    public void Price_MatchesHullFiveStepTree()
    {
        double price = new BinomialTreePricer(steps: 5).Price(HullAmericanPut, HullMarket).Price;

        Assert.Equal(4.49, price, 5e-3);
    }

    [Theory]
    [InlineData(30, 4.263)]
    [InlineData(50, 4.272)]
    [InlineData(100, 4.278)]
    [InlineData(500, 4.283)]
    public void Price_ConvergesLikeHullTable(int steps, double expected)
    {
        double price = new BinomialTreePricer(steps).Price(HullAmericanPut, HullMarket).Price;

        Assert.Equal(expected, price, 5e-4);
    }

    [Theory]
    [InlineData(OptionType.Call)]
    [InlineData(OptionType.Put)]
    public void Price_EuropeanConvergesToBlackScholes(OptionType type)
    {
        var option = new Option(type, 100, 1.0);
        var market = new MarketData(spot: 100, riskFreeRate: 0.06, volatility: 0.3, dividendYield: 0.02);

        double tree = new BinomialTreePricer(steps: 2000).Price(option, market).Price;
        double exact = new BlackScholesPricer().Price(option, market).Price;

        Assert.Equal(exact, tree, 5e-3);
    }

    [Fact]
    public void Price_AmericanPutIsWorthAtLeastEuropeanPut()
    {
        var pricer = new BinomialTreePricer();
        var european = new Option(OptionType.Put, 50, 5.0 / 12.0);

        double americanPrice = pricer.Price(HullAmericanPut, HullMarket).Price;
        double europeanPrice = pricer.Price(european, HullMarket).Price;

        Assert.True(americanPrice > europeanPrice, $"Early exercise premium should be positive ({americanPrice} > {europeanPrice}).");
    }

    [Fact]
    public void Price_AmericanCallWithoutDividendsEqualsEuropeanCall()
    {
        // Without dividends it is never optimal to exercise a call early.
        var pricer = new BinomialTreePricer();
        var market = new MarketData(spot: 100, riskFreeRate: 0.05, volatility: 0.25);

        double american = pricer.Price(new Option(OptionType.Call, 100, 1.0, ExerciseStyle.American), market).Price;
        double european = pricer.Price(new Option(OptionType.Call, 100, 1.0), market).Price;

        Assert.Equal(european, american, 1e-10);
    }

    [Fact]
    public void Constructor_RejectsNonPositiveSteps()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new BinomialTreePricer(steps: 0));
    }
}
