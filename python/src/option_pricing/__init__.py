"""Vanilla option pricing: Black-Scholes, binomial trees and Monte Carlo.

The Python package mirrors the C# library in ``src/OptionPricing.Core``. Both are checked
against the same reference values in ``reference-data/`` so the two implementations stay in step.
"""

from . import binomial, black_scholes, monte_carlo
from .models import ExerciseStyle, Greeks, MarketData, Option, OptionType, PricingResult

__all__ = [
    "ExerciseStyle",
    "Greeks",
    "MarketData",
    "Option",
    "OptionType",
    "PricingResult",
    "binomial",
    "black_scholes",
    "monte_carlo",
]
