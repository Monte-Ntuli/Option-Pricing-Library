using OptionPricing.Core.Maths;
using OptionPricing.Core.Models;

namespace OptionPricing.Core.Pricers;

/// <summary>
/// Monte Carlo pricing of European options under geometric Brownian motion.
/// Simulates the terminal spot directly (no time steps are needed for a path-independent payoff)
/// and returns the price with its standard error. Antithetic variates are on by default.
/// </summary>
/// <remarks>
/// Path-dependent options (Asian, barrier) need simulated paths with time steps — see docs/ROADMAP.md.
/// </remarks>
public sealed class MonteCarloPricer : IOptionPricer
{
    public const int DefaultPaths = 100_000;

    public MonteCarloPricer(int paths = DefaultPaths, int seed = 42, bool antithetic = true)
    {
        Guard.Positive(paths, nameof(paths));
        Paths = paths;
        Seed = seed;
        Antithetic = antithetic;
    }

    /// <summary>Number of random draws. With antithetic variates each draw produces a pair of paths.</summary>
    public int Paths { get; }

    public int Seed { get; }

    public bool Antithetic { get; }

    public string Name => $"Monte Carlo ({Paths:N0} paths{(Antithetic ? ", antithetic" : string.Empty)})";

    public bool Supports(Option option) => option.Style == ExerciseStyle.European;

    public PricingResult Price(Option option, MarketData market)
    {
        if (!Supports(option))
        {
            throw new NotSupportedException(
                $"{Name} prices European options only. Use {nameof(BinomialTreePricer)} for American options.");
        }

        if (option.TimeToExpiry == 0.0)
        {
            return new PricingResult(option.Payoff(market.Spot), 0.0);
        }

        double t = option.TimeToExpiry;
        double sigma = market.Volatility;
        double drift = (market.RiskFreeRate - market.DividendYield - 0.5 * sigma * sigma) * t;
        double diffusion = sigma * Math.Sqrt(t);
        double discount = Math.Exp(-market.RiskFreeRate * t);

        var random = new GaussianRandom(Seed);
        double sum = 0.0;
        double sumOfSquares = 0.0;

        for (int i = 0; i < Paths; i++)
        {
            double z = random.Next();
            double sample = option.Payoff(market.Spot * Math.Exp(drift + diffusion * z));

            if (Antithetic)
            {
                // Average the payoff of z and -z: the pair is one (less noisy) sample.
                sample = 0.5 * (sample + option.Payoff(market.Spot * Math.Exp(drift - diffusion * z)));
            }

            sum += sample;
            sumOfSquares += sample * sample;
        }

        double mean = sum / Paths;
        double variance = Paths > 1 ? (sumOfSquares - Paths * mean * mean) / (Paths - 1) : 0.0;
        double standardError = Math.Sqrt(Math.Max(variance, 0.0) / Paths);

        return new PricingResult(discount * mean, discount * standardError);
    }
}
