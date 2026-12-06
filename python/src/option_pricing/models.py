"""Contract and market inputs, mirroring the C# models in src/OptionPricing.Core/Models."""

from __future__ import annotations

import math
from dataclasses import dataclass
from enum import StrEnum


class OptionType(StrEnum):
    CALL = "call"
    PUT = "put"


class ExerciseStyle(StrEnum):
    EUROPEAN = "european"
    AMERICAN = "american"


def _require_positive(value: float, name: str) -> None:
    if not math.isfinite(value) or value <= 0.0:
        raise ValueError(f"{name} must be a finite number greater than zero, got {value!r}")


def _require_non_negative(value: float, name: str) -> None:
    if not math.isfinite(value) or value < 0.0:
        raise ValueError(f"{name} must be a finite number of zero or more, got {value!r}")


def _require_finite(value: float, name: str) -> None:
    if not math.isfinite(value):
        raise ValueError(f"{name} must be a finite number, got {value!r}")


@dataclass(frozen=True)
class Option:
    """Contract terms. ``time_to_expiry`` is in years (0.5 = six months)."""

    type: OptionType
    strike: float
    time_to_expiry: float
    style: ExerciseStyle = ExerciseStyle.EUROPEAN

    def __post_init__(self) -> None:
        _require_positive(self.strike, "strike")
        _require_non_negative(self.time_to_expiry, "time_to_expiry")

    def payoff(self, spot: float) -> float:
        if self.type is OptionType.CALL:
            return max(spot - self.strike, 0.0)
        return max(self.strike - spot, 0.0)


@dataclass(frozen=True)
class MarketData:
    """Market inputs. Rates are continuously compounded and annualised."""

    spot: float
    risk_free_rate: float
    volatility: float
    dividend_yield: float = 0.0

    def __post_init__(self) -> None:
        _require_positive(self.spot, "spot")
        _require_finite(self.risk_free_rate, "risk_free_rate")
        _require_positive(self.volatility, "volatility")
        _require_finite(self.dividend_yield, "dividend_yield")


@dataclass(frozen=True)
class PricingResult:
    price: float
    standard_error: float | None = None


@dataclass(frozen=True)
class Greeks:
    """Same units as the C# Greeks: vega and rho per 1.00, theta per year."""

    delta: float
    gamma: float
    vega: float
    theta: float
    rho: float
