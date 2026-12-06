"""Monte Carlo pricing of European options under geometric Brownian motion."""

from __future__ import annotations

import math

import numpy as np

from .models import ExerciseStyle, MarketData, Option, OptionType, PricingResult

DEFAULT_PATHS = 100_000


def price(
    option: Option,
    market: MarketData,
    paths: int = DEFAULT_PATHS,
    seed: int = 42,
    antithetic: bool = True,
) -> PricingResult:
    if option.style is not ExerciseStyle.EUROPEAN:
        raise NotImplementedError("Monte Carlo prices European options only; use the binomial tree for American.")
    if paths <= 0:
        raise ValueError("paths must be greater than zero")
    if option.time_to_expiry == 0.0:
        return PricingResult(option.payoff(market.spot), 0.0)

    t = option.time_to_expiry
    sigma = market.volatility
    drift = (market.risk_free_rate - market.dividend_yield - 0.5 * sigma**2) * t
    diffusion = sigma * math.sqrt(t)
    discount = math.exp(-market.risk_free_rate * t)

    z = np.random.default_rng(seed).standard_normal(paths)

    def payoff(shocks: np.ndarray) -> np.ndarray:
        terminal = market.spot * np.exp(drift + diffusion * shocks)
        if option.type is OptionType.CALL:
            return np.maximum(terminal - option.strike, 0.0)
        return np.maximum(option.strike - terminal, 0.0)

    samples = 0.5 * (payoff(z) + payoff(-z)) if antithetic else payoff(z)
    standard_error = samples.std(ddof=1) / math.sqrt(paths) if paths > 1 else 0.0
    return PricingResult(float(discount * samples.mean()), float(discount * standard_error))
