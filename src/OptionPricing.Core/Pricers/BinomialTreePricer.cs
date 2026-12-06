using OptionPricing.Core.Models;

namespace OptionPricing.Core.Pricers;

/// <summary>
/// Cox-Ross-Rubinstein (CRR) binomial tree. Prices European and American options.
/// Runs in O(steps²) time and O(steps) memory. Converges to Black-Scholes for European
/// options as the number of steps grows (with a small odd/even oscillation).
/// </summary>
public sealed class BinomialTreePricer : IOptionPricer
{
    public const int DefaultSteps = 500;

    public BinomialTreePricer(int steps = DefaultSteps)
    {
        Guard.Positive(steps, nameof(steps));
        Steps = steps;
    }

    public int Steps { get; }

    public string Name => $"Binomial (CRR, {Steps} steps)";

    public bool Supports(Option option) => true;

    public PricingResult Price(Option option, MarketData market)
    {
        if (option.TimeToExpiry == 0.0)
        {
            return new PricingResult(option.Payoff(market.Spot));
        }

        double dt = option.TimeToExpiry / Steps;
        double up = Math.Exp(market.Volatility * Math.Sqrt(dt));
        double down = 1.0 / up;
        double growth = Math.Exp((market.RiskFreeRate - market.DividendYield) * dt);
        double probabilityUp = (growth - down) / (up - down);
        double discount = Math.Exp(-market.RiskFreeRate * dt);

        if (probabilityUp <= 0.0 || probabilityUp >= 1.0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(market),
                $"Risk-neutral probability {probabilityUp:F4} is outside (0, 1). Increase the number of steps.");
        }

        bool american = option.Style == ExerciseStyle.American;
        double probabilityDown = 1.0 - probabilityUp;

        // values[j] holds the option value at the node with j up-moves at the current time step.
        var values = new double[Steps + 1];
        for (int j = 0; j <= Steps; j++)
        {
            values[j] = option.Payoff(NodeSpot(market.Spot, up, Steps, j));
        }

        for (int step = Steps - 1; step >= 0; step--)
        {
            for (int j = 0; j <= step; j++)
            {
                double continuation = discount * (probabilityUp * values[j + 1] + probabilityDown * values[j]);
                values[j] = american
                    ? Math.Max(continuation, option.Payoff(NodeSpot(market.Spot, up, step, j)))
                    : continuation;
            }
        }

        return new PricingResult(values[0]);
    }

    /// <summary>Spot price after <paramref name="step"/> moves of which <paramref name="ups"/> were up.</summary>
    private static double NodeSpot(double spot, double up, int step, int ups) =>
        spot * Math.Pow(up, 2 * ups - step);
}
