using System.Globalization;
using System.Text.Json;
using OptionPricing.Core.Models;
using OptionPricing.Core.Pricers;

namespace OptionPricing.Tests.ReferenceData;

/// <summary>
/// Checks every case in reference-data/black_scholes_cases.json, which was generated with SciPy's
/// normal distribution. This proves our own normal CDF and formulas agree with an independent implementation.
/// </summary>
public class BlackScholesReferenceTests
{
    private const double PriceTolerance = 1e-10;
    private const double GreekTolerance = 1e-9;

    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    [Fact]
    public void PricesAndGreeks_MatchSciPyReferenceValues()
    {
        var cases = LoadCases();
        var pricer = new BlackScholesPricer();
        var failures = new List<string>();

        Assert.True(cases.Count > 0, "Reference file contained no cases.");

        foreach (var c in cases)
        {
            var option = new Option(c.Type == "call" ? OptionType.Call : OptionType.Put, c.Strike, c.TimeToExpiry);
            var market = new MarketData(c.Spot, c.RiskFreeRate, c.Volatility, c.DividendYield);

            double price = pricer.Price(option, market).Price;
            var greeks = pricer.CalculateGreeks(option, market);

            Check(failures, c, "price", c.Price, price, PriceTolerance);
            Check(failures, c, "delta", c.Delta, greeks.Delta, GreekTolerance);
            Check(failures, c, "gamma", c.Gamma, greeks.Gamma, GreekTolerance);
            Check(failures, c, "vega", c.Vega, greeks.Vega, GreekTolerance);
            Check(failures, c, "theta", c.Theta, greeks.Theta, GreekTolerance);
            Check(failures, c, "rho", c.Rho, greeks.Rho, GreekTolerance);
        }

        Assert.Empty(failures);
    }

    private static void Check(List<string> failures, ReferenceCase c, string field, double expected, double actual, double tolerance)
    {
        if (Math.Abs(expected - actual) > tolerance)
        {
            failures.Add(string.Create(CultureInfo.InvariantCulture,
                $"{c.Type} S={c.Spot} K={c.Strike} σ={c.Volatility} T={c.TimeToExpiry} r={c.RiskFreeRate} q={c.DividendYield}: " +
                $"{field} expected {expected:R}, got {actual:R}"));
        }
    }

    private static List<ReferenceCase> LoadCases()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "reference-data", "black_scholes_cases.json");
        using var stream = File.OpenRead(path);
        var file = JsonSerializer.Deserialize<ReferenceFile>(stream, JsonOptions);
        return file?.Cases ?? [];
    }

    private sealed record ReferenceFile(List<ReferenceCase> Cases);

    private sealed record ReferenceCase(
        string Type,
        double Spot,
        double Strike,
        double Volatility,
        double TimeToExpiry,
        double RiskFreeRate,
        double DividendYield,
        double Price,
        double Delta,
        double Gamma,
        double Vega,
        double Theta,
        double Rho);
}
