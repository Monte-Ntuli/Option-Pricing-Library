namespace OptionPricing.Core.Maths;

/// <summary>
/// Generates standard normal draws using the Box–Muller transform.
/// Seeded so that Monte Carlo results are reproducible in tests.
/// </summary>
public sealed class GaussianRandom
{
    private readonly Random _uniform;
    private double? _spare;

    public GaussianRandom(int seed) => _uniform = new Random(seed);

    public double Next()
    {
        if (_spare is double spare)
        {
            _spare = null;
            return spare;
        }

        // 1 - NextDouble() is in (0, 1], so Log never sees zero.
        double u1 = 1.0 - _uniform.NextDouble();
        double u2 = _uniform.NextDouble();
        double radius = Math.Sqrt(-2.0 * Math.Log(u1));
        double angle = 2.0 * Math.PI * u2;

        _spare = radius * Math.Sin(angle);
        return radius * Math.Cos(angle);
    }
}
