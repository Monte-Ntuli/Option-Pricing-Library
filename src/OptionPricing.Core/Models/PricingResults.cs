namespace OptionPricing.Core.Models;

/// <summary>The price of an option, with a standard error when the method is statistical (Monte Carlo).</summary>
/// <param name="Price">Present value of the option.</param>
/// <param name="StandardError">Standard error of the estimate, or null for deterministic methods.</param>
public sealed record PricingResult(double Price, double? StandardError = null);

/// <summary>
/// Sensitivities of the option price. Units:
/// Delta per 1.00 move in spot; Gamma per 1.00 move in spot;
/// Vega per 1.00 (100 percentage points) of volatility — divide by 100 for "per 1 vol point";
/// Theta per year — divide by 365 for "per calendar day";
/// Rho per 1.00 (100 percentage points) of rate — divide by 100 for "per 1%".
/// </summary>
public sealed record Greeks(double Delta, double Gamma, double Vega, double Theta, double Rho);
