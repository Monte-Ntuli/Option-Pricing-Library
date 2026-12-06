import json
import math
from pathlib import Path

import pytest

from option_pricing import ExerciseStyle, MarketData, Option, OptionType, black_scholes

REFERENCE_FILE = Path(__file__).resolve().parents[2] / "reference-data" / "black_scholes_cases.json"


def test_matches_hull_textbook_example():
    # Hull, Options, Futures and Other Derivatives: S=42, K=40, r=10%, sigma=20%, T=0.5.
    market = MarketData(spot=42, risk_free_rate=0.10, volatility=0.20)
    call = black_scholes.price(Option(OptionType.CALL, 40, 0.5), market).price
    put = black_scholes.price(Option(OptionType.PUT, 40, 0.5), market).price
    assert call == pytest.approx(4.7594, abs=1e-4)
    assert put == pytest.approx(0.8086, abs=1e-4)


@pytest.mark.parametrize("dividend_yield", [0.0, 0.04])
def test_put_call_parity(dividend_yield):
    market = MarketData(spot=100, risk_free_rate=0.07, volatility=0.25, dividend_yield=dividend_yield)
    t = 1.5
    call = black_scholes.price(Option(OptionType.CALL, 95, t), market).price
    put = black_scholes.price(Option(OptionType.PUT, 95, t), market).price
    parity = market.spot * math.exp(-dividend_yield * t) - 95 * math.exp(-market.risk_free_rate * t)
    assert call - put == pytest.approx(parity, abs=1e-10)


def test_at_expiry_returns_intrinsic_value():
    market = MarketData(spot=105, risk_free_rate=0.05, volatility=0.2)
    assert black_scholes.price(Option(OptionType.CALL, 100, 0.0), market).price == 5.0
    assert black_scholes.price(Option(OptionType.PUT, 100, 0.0), market).price == 0.0


def test_rejects_american_options():
    market = MarketData(spot=100, risk_free_rate=0.05, volatility=0.2)
    with pytest.raises(NotImplementedError):
        black_scholes.price(Option(OptionType.PUT, 100, 1.0, ExerciseStyle.AMERICAN), market)


@pytest.mark.parametrize("bad_strike", [0.0, -1.0, math.nan, math.inf])
def test_rejects_invalid_strike(bad_strike):
    with pytest.raises(ValueError):
        Option(OptionType.CALL, bad_strike, 1.0)


def test_reference_file_is_in_sync_with_code():
    """If the formulas change, regenerate reference-data with scripts/generate_reference_data.py."""
    cases = json.loads(REFERENCE_FILE.read_text(encoding="utf-8"))["cases"]
    assert len(cases) > 0
    for case in cases:
        option = Option(OptionType(case["type"]), case["strike"], case["timeToExpiry"])
        market = MarketData(case["spot"], case["riskFreeRate"], case["volatility"], case["dividendYield"])
        greeks = black_scholes.greeks(option, market)
        assert black_scholes.price(option, market).price == pytest.approx(case["price"], abs=1e-12)
        assert greeks.delta == pytest.approx(case["delta"], abs=1e-12)
        assert greeks.vega == pytest.approx(case["vega"], abs=1e-10)
