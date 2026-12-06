using OptionPricing.Core.Maths;
using OptionPricing.Core.Models;

namespace OptionPricing.Core.Pricers;

/// <summary>
/// Closed-form Black-Scholes-Merton pricing for European options on an asset paying a
/// continuous dividend yield q. See docs/MATHS.md for the formulas.
/// </summary>
public sealed class BlackScholesPricer : IOptionPricer, IGreeksProvider
{
    public string Name => "Black-Scholes";

    public bool Supports(Option option) => option.Style == ExerciseStyle.European;

    public PricingResult Price(Option option, MarketData market)
    {
        EnsureSupported(option);

        if (option.TimeToExpiry == 0.0)
        {
            return new PricingResult(option.Payoff(market.Spot));
        }

        var t = Terms.Compute(option, market);

        double price = option.Type == OptionType.Call
            ? t.DiscountedSpot * NormalDistribution.Cdf(t.D1) - t.DiscountedStrike * NormalDistribution.Cdf(t.D2)
            : t.DiscountedStrike * NormalDistribution.Cdf(-t.D2) - t.DiscountedSpot * NormalDistribution.Cdf(-t.D1);

        return new PricingResult(price);
    }

    public Greeks CalculateGreeks(Option option, MarketData market)
    {
        EnsureSupported(option);

        if (option.TimeToExpiry == 0.0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(option), "Greeks are undefined at expiry (time to expiry is zero).");
        }

        var t = Terms.Compute(option, market);
        double s = market.Spot;
        double sigma = market.Volatility;
        double r = market.RiskFreeRate;
        double q = market.DividendYield;
        double sqrtT = Math.Sqrt(option.TimeToExpiry);
        double pdfD1 = NormalDistribution.Pdf(t.D1);
        double dividendDiscount = Math.Exp(-q * option.TimeToExpiry);

        double gamma = dividendDiscount * pdfD1 / (s * sigma * sqrtT);
        double vega = t.DiscountedSpot * pdfD1 * sqrtT;
        double thetaDecay = -t.DiscountedSpot * pdfD1 * sigma / (2.0 * sqrtT);

        if (option.Type == OptionType.Call)
        {
            double nD1 = NormalDistribution.Cdf(t.D1);
            double nD2 = NormalDistribution.Cdf(t.D2);
            return new Greeks(
                Delta: dividendDiscount * nD1,
                Gamma: gamma,
                Vega: vega,
                Theta: thetaDecay - r * t.DiscountedStrike * nD2 + q * t.DiscountedSpot * nD1,
                Rho: option.TimeToExpiry * t.DiscountedStrike * nD2);
        }
        else
        {
            double nMinusD1 = NormalDistribution.Cdf(-t.D1);
            double nMinusD2 = NormalDistribution.Cdf(-t.D2);
            return new Greeks(
                Delta: -dividendDiscount * nMinusD1,
                Gamma: gamma,
                Vega: vega,
                Theta: thetaDecay + r * t.DiscountedStrike * nMinusD2 - q * t.DiscountedSpot * nMinusD1,
                Rho: -option.TimeToExpiry * t.DiscountedStrike * nMinusD2);
        }
    }

    private void EnsureSupported(Option option)
    {
        if (!Supports(option))
        {
            throw new NotSupportedException(
                $"{Name} prices European options only. Use {nameof(BinomialTreePricer)} for American options.");
        }
    }

    /// <summary>The intermediate quantities shared by the price and the Greeks.</summary>
    private readonly record struct Terms(double D1, double D2, double DiscountedSpot, double DiscountedStrike)
    {
        public static Terms Compute(Option option, MarketData market)
        {
            double s = market.Spot;
            double k = option.Strike;
            double r = market.RiskFreeRate;
            double q = market.DividendYield;
            double sigma = market.Volatility;
            double tte = option.TimeToExpiry;
            double sigmaSqrtT = sigma * Math.Sqrt(tte);

            double d1 = (Math.Log(s / k) + (r - q + 0.5 * sigma * sigma) * tte) / sigmaSqrtT;
            double d2 = d1 - sigmaSqrtT;

            return new Terms(d1, d2, s * Math.Exp(-q * tte), k * Math.Exp(-r * tte));
        }
    }
}
