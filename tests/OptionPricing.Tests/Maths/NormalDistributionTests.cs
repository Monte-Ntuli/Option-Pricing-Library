using OptionPricing.Core.Maths;

namespace OptionPricing.Tests.Maths;

public class NormalDistributionTests
{
    // Expected values from scipy.stats.norm.cdf.
    [Theory]
    [InlineData(0.0, 0.5)]
    [InlineData(1.0, 0.8413447460685429)]
    [InlineData(-1.0, 0.15865525393145707)]
    [InlineData(1.959963984540054, 0.975)]
    [InlineData(-3.0, 0.0013498980316300946)]
    [InlineData(5.0, 0.9999997133484281)]
    [InlineData(-8.0, 6.22096057427178e-16)]
    public void Cdf_MatchesReferenceValues(double x, double expected)
    {
        Assert.Equal(expected, NormalDistribution.Cdf(x), 1e-15);
    }

    [Theory]
    [InlineData(0.3)]
    [InlineData(1.7)]
    [InlineData(4.2)]
    [InlineData(9.0)]
    public void Cdf_IsSymmetric(double x)
    {
        Assert.Equal(1.0, NormalDistribution.Cdf(x) + NormalDistribution.Cdf(-x), 1e-15);
    }

    [Fact]
    public void Cdf_IsZeroAndOneInTheFarTails()
    {
        Assert.Equal(0.0, NormalDistribution.Cdf(-40.0));
        Assert.Equal(1.0, NormalDistribution.Cdf(40.0));
    }

    [Fact]
    public void Pdf_AtZeroIsOneOverRootTwoPi()
    {
        Assert.Equal(1.0 / Math.Sqrt(2.0 * Math.PI), NormalDistribution.Pdf(0.0), 1e-15);
    }

    [Fact]
    public void GaussianRandom_SameSeedGivesSameSequence()
    {
        var first = new GaussianRandom(123);
        var second = new GaussianRandom(123);

        for (int i = 0; i < 10; i++)
        {
            Assert.Equal(first.Next(), second.Next());
        }
    }

    [Fact]
    public void GaussianRandom_HasMeanZeroAndVarianceOne()
    {
        var random = new GaussianRandom(2024);
        const int n = 200_000;
        double sum = 0.0;
        double sumOfSquares = 0.0;

        for (int i = 0; i < n; i++)
        {
            double z = random.Next();
            sum += z;
            sumOfSquares += z * z;
        }

        double mean = sum / n;
        double variance = sumOfSquares / n - mean * mean;

        // Standard error of the mean is 1/sqrt(n) ≈ 0.0022, so allow about 4 standard errors.
        Assert.InRange(mean, -0.01, 0.01);
        Assert.InRange(variance, 0.98, 1.02);
    }
}
