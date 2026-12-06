using OptionPricing.Core.Models;
using OptionPricing.Core.Pricers;

namespace OptionPricing.Core.Sensitivities;

/// <summary>
/// Bump-and-reprice Greeks using central finite differences. Works with any <see cref="IOptionPricer"/>,
/// so it gives Greeks for methods with no closed form (e.g. American options on a binomial tree).
/// </summary>
public sealed class FiniteDifferenceGreeks
{
    private readonly IOptionPricer _pricer;

    /// <param name="pricer">The pricer to bump and reprice.</param>
    /// <param name="relativeSpotBump">Spot bump as a fraction of spot (default 0.01 = 1%).</param>
    /// <param name="volatilityBump">Absolute volatility bump (default 0.001 = 0.1 vol points).</param>
    /// <param name="rateBump">Absolute rate bump (default 0.0001 = 1 basis point).</param>
    /// <param name="timeBump">Absolute time bump in years (default 1 / 365 = one day).</param>
    public FiniteDifferenceGreeks(
        IOptionPricer pricer,
        double relativeSpotBump = 0.01,
        double volatilityBump = 0.001,
        double rateBump = 0.0001,
        double timeBump = 1.0 / 365.0)
    {
        _pricer = pricer ?? throw new ArgumentNullException(nameof(pricer));
        Guard.Positive(relativeSpotBump, nameof(relativeSpotBump));
        Guard.Positive(volatilityBump, nameof(volatilityBump));
        Guard.Positive(rateBump, nameof(rateBump));
        Guard.Positive(timeBump, nameof(timeBump));

        RelativeSpotBump = relativeSpotBump;
        VolatilityBump = volatilityBump;
        RateBump = rateBump;
        TimeBump = timeBump;
    }

    public double RelativeSpotBump { get; }

    public double VolatilityBump { get; }

    public double RateBump { get; }

    public double TimeBump { get; }

    public Greeks Compute(Option option, MarketData market)
    {
        double basePrice = Price(option, market);

        double ds = market.Spot * RelativeSpotBump;
        double priceUp = Price(option, market.WithSpot(market.Spot + ds));
        double priceDown = Price(option, market.WithSpot(market.Spot - ds));

        double delta = (priceUp - priceDown) / (2.0 * ds);
        double gamma = (priceUp - 2.0 * basePrice + priceDown) / (ds * ds);

        double vega = (Price(option, market.WithVolatility(market.Volatility + VolatilityBump))
                     - Price(option, market.WithVolatility(market.Volatility - VolatilityBump)))
                     / (2.0 * VolatilityBump);

        double rho = (Price(option, market.WithRiskFreeRate(market.RiskFreeRate + RateBump))
                    - Price(option, market.WithRiskFreeRate(market.RiskFreeRate - RateBump)))
                    / (2.0 * RateBump);

        // Theta = -dV/dT: value lost as time to expiry shrinks. Use a one-sided step if T is tiny.
        double dt = Math.Min(TimeBump, option.TimeToExpiry / 2.0);
        double theta = dt > 0.0
            ? -(Price(WithExpiry(option, option.TimeToExpiry + dt), market)
              - Price(WithExpiry(option, option.TimeToExpiry - dt), market)) / (2.0 * dt)
            : 0.0;

        return new Greeks(delta, gamma, vega, theta, rho);
    }

    private double Price(Option option, MarketData market) => _pricer.Price(option, market).Price;

    private static Option WithExpiry(Option option, double timeToExpiry) =>
        new(option.Type, option.Strike, timeToExpiry, option.Style);
}
