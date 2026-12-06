"""Cox-Ross-Rubinstein binomial tree for European and American options (vectorised with NumPy)."""

from __future__ import annotations

import math

import numpy as np

from .models import ExerciseStyle, MarketData, Option, OptionType, PricingResult

DEFAULT_STEPS = 500


def _payoff(option: Option, spots: np.ndarray) -> np.ndarray:
    if option.type is OptionType.CALL:
        return np.maximum(spots - option.strike, 0.0)
    return np.maximum(option.strike - spots, 0.0)


def price(option: Option, market: MarketData, steps: int = DEFAULT_STEPS) -> PricingResult:
    if steps <= 0:
        raise ValueError("steps must be greater than zero")
    if option.time_to_expiry == 0.0:
        return PricingResult(option.payoff(market.spot))

    dt = option.time_to_expiry / steps
    up = math.exp(market.volatility * math.sqrt(dt))
    down = 1.0 / up
    growth = math.exp((market.risk_free_rate - market.dividend_yield) * dt)
    p = (growth - down) / (up - down)
    if not 0.0 < p < 1.0:
        raise ValueError(f"Risk-neutral probability {p:.4f} is outside (0, 1); increase the number of steps.")
    discount = math.exp(-market.risk_free_rate * dt)
    american = option.style is ExerciseStyle.AMERICAN

    # Terminal spots: S * u^(2j - N) for j = 0..N up-moves.
    j = np.arange(steps + 1)
    values = _payoff(option, market.spot * up ** (2 * j - steps))

    for step in range(steps - 1, -1, -1):
        values = discount * (p * values[1:] + (1.0 - p) * values[:-1])
        if american:
            node_spots = market.spot * up ** (2 * np.arange(step + 1) - step)
            values = np.maximum(values, _payoff(option, node_spots))

    return PricingResult(float(values[0]))
