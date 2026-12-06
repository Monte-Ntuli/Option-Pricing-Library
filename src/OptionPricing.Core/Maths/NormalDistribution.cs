namespace OptionPricing.Core.Maths;

/// <summary>Standard normal distribution N(0, 1).</summary>
public static class NormalDistribution
{
    private const double InvSqrt2Pi = 0.398942280401432677939946059934;

    /// <summary>Probability density φ(x) = exp(-x²/2) / √(2π).</summary>
    public static double Pdf(double x) => InvSqrt2Pi * Math.Exp(-0.5 * x * x);

    /// <summary>
    /// Cumulative distribution N(x) = P(Z ≤ x).
    /// Uses Hart's double-precision algorithm as published in G. West (2005),
    /// "Better approximations to cumulative normal functions", Wilmott Magazine.
    /// Accuracy is close to machine precision across the whole real line.
    /// </summary>
    public static double Cdf(double x)
    {
        double absX = Math.Abs(x);
        double tail;

        if (absX > 37.0)
        {
            tail = 0.0;
        }
        else
        {
            double exponential = Math.Exp(-absX * absX / 2.0);

            if (absX < 7.07106781186547)
            {
                double numerator = 3.52624965998911E-02 * absX + 0.700383064443688;
                numerator = numerator * absX + 6.37396220353165;
                numerator = numerator * absX + 33.912866078383;
                numerator = numerator * absX + 112.079291497871;
                numerator = numerator * absX + 221.213596169931;
                numerator = numerator * absX + 220.206867912376;

                double denominator = 8.83883476483184E-02 * absX + 1.75566716318264;
                denominator = denominator * absX + 16.064177579207;
                denominator = denominator * absX + 86.7807322029461;
                denominator = denominator * absX + 296.564248779674;
                denominator = denominator * absX + 637.333633378831;
                denominator = denominator * absX + 793.826512519948;
                denominator = denominator * absX + 440.413735824752;

                tail = exponential * numerator / denominator;
            }
            else
            {
                double fraction = absX + 0.65;
                fraction = absX + 4.0 / fraction;
                fraction = absX + 3.0 / fraction;
                fraction = absX + 2.0 / fraction;
                fraction = absX + 1.0 / fraction;
                tail = exponential / fraction / 2.506628274631;
            }
        }

        return x > 0.0 ? 1.0 - tail : tail;
    }
}
