"""Generate reference-data/black_scholes_cases.json.

The file holds Black-Scholes prices and Greeks computed with SciPy's normal distribution.
Both test suites load it: the C# tests check that our own normal-CDF implementation and
formulas agree with SciPy, and the Python tests check the file is still in sync with the code.

Run from the python/ folder:
    python scripts/generate_reference_data.py
"""

from __future__ import annotations

import itertools
import json
from pathlib import Path

from option_pricing import MarketData, Option, OptionType, black_scholes

OUTPUT = Path(__file__).resolve().parents[2] / "reference-data" / "black_scholes_cases.json"

SPOTS = [80.0, 100.0, 120.0]
STRIKES = [90.0, 100.0, 110.0]
VOLATILITIES = [0.15, 0.35]
EXPIRIES = [0.25, 1.0, 2.0]
RATES_AND_YIELDS = [(0.0, 0.0), (0.08, 0.0), (0.08, 0.03)]


def build_cases() -> list[dict]:
    cases = []
    grid = itertools.product(OptionType, SPOTS, STRIKES, VOLATILITIES, EXPIRIES, RATES_AND_YIELDS)
    for option_type, spot, strike, vol, expiry, (rate, dividend) in grid:
        option = Option(option_type, strike, expiry)
        market = MarketData(spot, rate, vol, dividend)
        greeks = black_scholes.greeks(option, market)
        cases.append(
            {
                "type": option_type.value,
                "spot": spot,
                "strike": strike,
                "volatility": vol,
                "timeToExpiry": expiry,
                "riskFreeRate": rate,
                "dividendYield": dividend,
                "price": black_scholes.price(option, market).price,
                "delta": greeks.delta,
                "gamma": greeks.gamma,
                "vega": greeks.vega,
                "theta": greeks.theta,
                "rho": greeks.rho,
            }
        )
    return cases


def main() -> None:
    OUTPUT.parent.mkdir(parents=True, exist_ok=True)
    payload = {
        "description": "Black-Scholes-Merton European option prices and Greeks computed with scipy.stats.norm. "
        "Regenerate with python/scripts/generate_reference_data.py.",
        "units": "vega and rho per 1.00 change; theta per year",
        "cases": build_cases(),
    }
    OUTPUT.write_text(json.dumps(payload, indent=2) + "\n", encoding="utf-8")
    print(f"Wrote {len(payload['cases'])} cases to {OUTPUT}")


if __name__ == "__main__":
    main()
