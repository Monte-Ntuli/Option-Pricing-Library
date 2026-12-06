namespace OptionPricing.Core.Models;

/// <summary>
/// Market inputs for pricing. All rates are continuously compounded and annualised.
/// </summary>
public sealed record MarketData
{
    /// <param name="spot">Current price of the underlying S. Must be positive.</param>
    /// <param name="riskFreeRate">Risk-free rate r (e.g. 0.08 = 8%).</param>
    /// <param name="volatility">Volatility σ of the underlying (e.g. 0.20 = 20%). Must be positive.</param>
    /// <param name="dividendYield">Continuous dividend yield q (e.g. 0.03 = 3%). Use 0 for no dividends.</param>
    public MarketData(double spot, double riskFreeRate, double volatility, double dividendYield = 0.0)
    {
        Guard.Positive(spot, nameof(spot));
        Guard.Finite(riskFreeRate, nameof(riskFreeRate));
        Guard.Positive(volatility, nameof(volatility));
        Guard.Finite(dividendYield, nameof(dividendYield));

        Spot = spot;
        RiskFreeRate = riskFreeRate;
        Volatility = volatility;
        DividendYield = dividendYield;
    }

    public double Spot { get; }

    public double RiskFreeRate { get; }

    public double Volatility { get; }

    public double DividendYield { get; }

    public MarketData WithSpot(double spot) => new(spot, RiskFreeRate, Volatility, DividendYield);

    public MarketData WithRiskFreeRate(double rate) => new(Spot, rate, Volatility, DividendYield);

    public MarketData WithVolatility(double volatility) => new(Spot, RiskFreeRate, volatility, DividendYield);
}
