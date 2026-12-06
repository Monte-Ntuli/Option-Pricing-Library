"""Closed-form Black-Scholes-Merton pricing for European options with a continuous dividend yield."""

from __future__ import annotations

import math

from scipy.stats import norm

from .models import ExerciseStyle, Greeks, MarketData, Option, OptionType, PricingResult


def _d1_d2(option: Option, market: MarketData) -> tuple[float, float]:
    sigma_sqrt_t = market.volatility * math.sqrt(option.time_to_expiry)
    d1 = (
        math.log(market.spot / option.strike)
        + (market.risk_free_rate - market.dividend_yield + 0.5 * market.volatility**2) * option.time_to_expiry
    ) / sigma_sqrt_t
    return d1, d1 - sigma_sqrt_t


def _ensure_european(option: Option) -> None:
    if option.style is not ExerciseStyle.EUROPEAN:
        raise NotImplementedError("Black-Scholes prices European options only; use the binomial tree for American.")


def price(option: Option, market: MarketData) -> PricingResult:
    _ensure_european(option)
    if option.time_to_expiry == 0.0:
        return PricingResult(option.payoff(market.spot))

    d1, d2 = _d1_d2(option, market)
    t = option.time_to_expiry
    discounted_spot = market.spot * math.exp(-market.dividend_yield * t)
    discounted_strike = option.strike * math.exp(-market.risk_free_rate * t)

    if option.type is OptionType.CALL:
        value = discounted_spot * norm.cdf(d1) - discounted_strike * norm.cdf(d2)
    else:
        value = discounted_strike * norm.cdf(-d2) - discounted_spot * norm.cdf(-d1)
    return PricingResult(float(value))


def greeks(option: Option, market: MarketData) -> Greeks:
    _ensure_european(option)
    if option.time_to_expiry == 0.0:
        raise ValueError("Greeks are undefined at expiry (time to expiry is zero).")

    d1, d2 = _d1_d2(option, market)
    t = option.time_to_expiry
    s, k = market.spot, option.strike
    r, q, sigma = market.risk_free_rate, market.dividend_yield, market.volatility
    sqrt_t = math.sqrt(t)
    pdf_d1 = norm.pdf(d1)
    dividend_discount = math.exp(-q * t)
    discounted_spot = s * dividend_discount
    discounted_strike = k * math.exp(-r * t)

    gamma = dividend_discount * pdf_d1 / (s * sigma * sqrt_t)
    vega = discounted_spot * pdf_d1 * sqrt_t
    theta_decay = -discounted_spot * pdf_d1 * sigma / (2.0 * sqrt_t)

    if option.type is OptionType.CALL:
        return Greeks(
            delta=float(dividend_discount * norm.cdf(d1)),
            gamma=float(gamma),
            vega=float(vega),
            theta=float(theta_decay - r * discounted_strike * norm.cdf(d2) + q * discounted_spot * norm.cdf(d1)),
            rho=float(t * discounted_strike * norm.cdf(d2)),
        )
    return Greeks(
        delta=float(-dividend_discount * norm.cdf(-d1)),
        gamma=float(gamma),
        vega=float(vega),
        theta=float(theta_decay + r * discounted_strike * norm.cdf(-d2) - q * discounted_spot * norm.cdf(-d1)),
        rho=float(-t * discounted_strike * norm.cdf(-d2)),
    )
