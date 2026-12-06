namespace OptionPricing.Core;

/// <summary>Input validation helpers. Pricing code should fail loudly on bad inputs, never return NaN.</summary>
internal static class Guard
{
    public static void Finite(double value, string name)
    {
        if (double.IsNaN(value) || double.IsInfinity(value))
        {
            throw new ArgumentOutOfRangeException(name, value, $"{name} must be a finite number.");
        }
    }

    public static void Positive(double value, string name)
    {
        Finite(value, name);
        if (value <= 0.0)
        {
            throw new ArgumentOutOfRangeException(name, value, $"{name} must be greater than zero.");
        }
    }

    public static void NonNegative(double value, string name)
    {
        Finite(value, name);
        if (value < 0.0)
        {
            throw new ArgumentOutOfRangeException(name, value, $"{name} must be zero or greater.");
        }
    }

    public static void Positive(int value, string name)
    {
        if (value <= 0)
        {
            throw new ArgumentOutOfRangeException(name, value, $"{name} must be greater than zero.");
        }
    }
}
