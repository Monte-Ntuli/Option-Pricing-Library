using OptionPricing.Core.Models;

namespace OptionPricing.Core.Pricers;

/// <summary>A method for pricing options. Each implementation states which contracts it can price.</summary>
public interface IOptionPricer
{
    /// <summary>Short human-readable name, e.g. "Black-Scholes".</summary>
    string Name { get; }

    /// <summary>True if this pricer can value the given option (e.g. Black-Scholes cannot price American options).</summary>
    bool Supports(Option option);

    /// <summary>Price the option under the given market data.</summary>
    /// <exception cref="NotSupportedException">The option is not supported by this pricer.</exception>
    PricingResult Price(Option option, MarketData market);
}

/// <summary>A pricer that can also return Greeks directly (analytically or from its own model).</summary>
public interface IGreeksProvider
{
    Greeks CalculateGreeks(Option option, MarketData market);
}
