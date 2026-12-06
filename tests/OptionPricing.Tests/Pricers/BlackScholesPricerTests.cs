using OptionPricing.Core.Models;
using OptionPricing.Core.Pricers;

namespace OptionPricing.Tests.Pricers;

public class BlackScholesPricerTests
{
    private readonly BlackScholesPricer _pricer = new();

    [Fact]
    public void Price_MatchesHullTextbookExample()
    {
        // Hull, Options, Futures and Other Derivatives: S=42, K=40, r=10%, σ=20%, T=0.5 years.
        var market = new MarketData(spot: 42, riskFreeRate: 0.10, volatility: 0.20);

        double call = _pricer.Price(new Option(OptionType.Call, 40, 0.5), market).Price;
        double put = _pricer.Price(new Option(OptionType.Put, 40, 0.5), market).Price;

        Assert.Equal(4.7594, call, 1e-4);
        Assert.Equal(0.8086, put, 1e-4);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(0.04)]
    public void Price_SatisfiesPutCallParity(double dividendYield)
    {
        // C - P = S·e^(-qT) - K·e^(-rT)
        var market = new MarketData(spot: 100, riskFreeRate: 0.07, volatility: 0.25, dividendYield: dividendYield);
        const double strike = 95;
        const double expiry = 1.5;

        double call = _pricer.Price(new Option(OptionType.Call, strike, expiry), market).Price;
        double put = _pricer.Price(new Option(OptionType.Put, strike, expiry), market).Price;
        double parity = market.Spot * Math.Exp(-dividendYield * expiry) - strike * Math.Exp(-market.RiskFreeRate * expiry);

        Assert.Equal(parity, call - put, 1e-10);
    }

    [Fact]
    public void Price_AtExpiryReturnsIntrinsicValue()
    {
        var market = new MarketData(spot: 105, riskFreeRate: 0.05, volatility: 0.2);

        Assert.Equal(5.0, _pricer.Price(new Option(OptionType.Call, 100, 0.0), market).Price);
        Assert.Equal(0.0, _pricer.Price(new Option(OptionType.Put, 100, 0.0), market).Price);
    }

    [Fact]
    public void Price_CallIncreasesWithVolatility()
    {
        var option = new Option(OptionType.Call, 100, 1.0);
        double low = _pricer.Price(option, new MarketData(100, 0.05, 0.15)).Price;
        double high = _pricer.Price(option, new MarketData(100, 0.05, 0.35)).Price;

        Assert.True(high > low, $"Expected higher volatility to raise the price ({high} > {low}).");
    }

    [Fact]
    public void Price_RejectsAmericanOptions()
    {
        var american = new Option(OptionType.Put, 100, 1.0, ExerciseStyle.American);

        Assert.False(_pricer.Supports(american));
        Assert.Throws<NotSupportedException>(() => _pricer.Price(american, new MarketData(100, 0.05, 0.2)));
    }

    [Fact]
    public void CalculateGreeks_CallAndPutShareGammaAndVega()
    {
        var market = new MarketData(spot: 100, riskFreeRate: 0.05, volatility: 0.3, dividendYield: 0.02);
        var call = _pricer.CalculateGreeks(new Option(OptionType.Call, 110, 0.75), market);
        var put = _pricer.CalculateGreeks(new Option(OptionType.Put, 110, 0.75), market);

        Assert.Equal(call.Gamma, put.Gamma, 1e-14);
        Assert.Equal(call.Vega, put.Vega, 1e-12);
        // Delta(call) - Delta(put) = e^(-qT)
        Assert.Equal(Math.Exp(-0.02 * 0.75), call.Delta - put.Delta, 1e-14);
    }

    [Fact]
    public void CalculateGreeks_UndefinedAtExpiry()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _pricer.CalculateGreeks(new Option(OptionType.Call, 100, 0.0), new MarketData(100, 0.05, 0.2)));
    }
}
