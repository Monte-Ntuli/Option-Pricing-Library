namespace OptionPricing.Core.Models;

/// <summary>Call or put.</summary>
public enum OptionType
{
    Call,
    Put,
}

/// <summary>When the holder may exercise the option.</summary>
public enum ExerciseStyle
{
    /// <summary>Exercise only at expiry.</summary>
    European,

    /// <summary>Exercise at any time up to and including expiry.</summary>
    American,
}

/// <summary>
/// The contract terms of a vanilla option. Market inputs (spot, rates, volatility)
/// live in <see cref="MarketData"/> so the same contract can be priced under different scenarios.
/// </summary>
public sealed record Option
{
    /// <param name="type">Call or put.</param>
    /// <param name="strike">Strike price K. Must be positive.</param>
    /// <param name="timeToExpiry">Time to expiry T in years (e.g. 0.5 = six months). Must be zero or positive.</param>
    /// <param name="style">European or American exercise.</param>
    public Option(OptionType type, double strike, double timeToExpiry, ExerciseStyle style = ExerciseStyle.European)
    {
        Guard.Positive(strike, nameof(strike));
        Guard.NonNegative(timeToExpiry, nameof(timeToExpiry));

        Type = type;
        Strike = strike;
        TimeToExpiry = timeToExpiry;
        Style = style;
    }

    public OptionType Type { get; }

    public double Strike { get; }

    public double TimeToExpiry { get; }

    public ExerciseStyle Style { get; }

    /// <summary>Payoff if exercised now at the given spot price: max(S - K, 0) for a call, max(K - S, 0) for a put.</summary>
    public double Payoff(double spot) => Type == OptionType.Call
        ? Math.Max(spot - Strike, 0.0)
        : Math.Max(Strike - spot, 0.0);
}
