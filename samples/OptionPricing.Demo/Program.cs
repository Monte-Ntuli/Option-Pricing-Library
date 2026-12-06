using System.Diagnostics;
using System.Globalization;
using OptionPricing.Core.Models;
using OptionPricing.Core.Pricers;
using OptionPricing.Core.Sensitivities;

// Prices one contract with every method so you can compare them side by side.
// Run with: dotnet run --project samples/OptionPricing.Demo

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var market = new MarketData(spot: 100, riskFreeRate: 0.08, volatility: 0.25, dividendYield: 0.03);
var european = new Option(OptionType.Put, strike: 100, timeToExpiry: 1.0);
var american = new Option(OptionType.Put, strike: 100, timeToExpiry: 1.0, ExerciseStyle.American);

Console.WriteLine($"Market: S={market.Spot}, r={market.RiskFreeRate:P1}, σ={market.Volatility:P0}, q={market.DividendYield:P1}");
Console.WriteLine($"Contract: {european.Type}, K={european.Strike}, T={european.TimeToExpiry} years");
Console.WriteLine();
Console.WriteLine($"{"Method",-42} {"Style",-9} {"Price",10} {"Std err",9} {"Time",9}");
Console.WriteLine(new string('-', 83));

IOptionPricer[] pricers =
[
    new BlackScholesPricer(),
    new BinomialTreePricer(steps: 1000),
    new MonteCarloPricer(paths: 500_000),
];

foreach (var pricer in pricers)
{
    foreach (var option in new[] { european, american }.Where(pricer.Supports))
    {
        var stopwatch = Stopwatch.StartNew();
        var result = pricer.Price(option, market);
        stopwatch.Stop();

        string standardError = result.StandardError is double se ? se.ToString("F4", CultureInfo.InvariantCulture) : "-";
        Console.WriteLine(
            $"{pricer.Name,-42} {option.Style,-9} {result.Price,10:F4} {standardError,9} {stopwatch.Elapsed.TotalMilliseconds,7:F1}ms");
    }
}

Console.WriteLine();
Console.WriteLine("Greeks (European put): analytic vs finite difference");
var analytic = new BlackScholesPricer().CalculateGreeks(european, market);
var numeric = new FiniteDifferenceGreeks(new BlackScholesPricer()).Compute(european, market);
Console.WriteLine($"  Delta {analytic.Delta,10:F5} {numeric.Delta,10:F5}");
Console.WriteLine($"  Gamma {analytic.Gamma,10:F5} {numeric.Gamma,10:F5}");
Console.WriteLine($"  Vega  {analytic.Vega,10:F5} {numeric.Vega,10:F5}   (per 1.00 vol)");
Console.WriteLine($"  Theta {analytic.Theta,10:F5} {numeric.Theta,10:F5}   (per year)");
Console.WriteLine($"  Rho   {analytic.Rho,10:F5} {numeric.Rho,10:F5}   (per 1.00 rate)");
