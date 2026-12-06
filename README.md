# Option Pricing Library

Vanilla option pricing in **C#** and **Python** — Black-Scholes, binomial trees and Monte Carlo — with Greeks, and a test suite that proves the methods agree with each other and with textbook values.

<!-- After your first push, replace YOUR-USERNAME and uncomment the badge:
[![CI](https://github.com/YOUR-USERNAME/option-pricing-lib/actions/workflows/ci.yml/badge.svg)](https://github.com/Monte-Ntuli/option-pricing-lib/actions/workflows/ci.yml)
-->

## What it does

| Method | European | American | Greeks | Notes |
|---|:---:|:---:|:---:|---|
| Black-Scholes-Merton | ✅ | — | Analytic | Closed form, continuous dividend yield |
| Binomial tree (CRR) | ✅ | ✅ | Finite difference | Early exercise at every node |
| Monte Carlo (GBM) | ✅ | — | Finite difference | Antithetic variates, standard error, seeded |

`FiniteDifferenceGreeks` bumps and reprices **any** pricer, so you get Greeks for American options too.

## Sample output

```
$ dotnet run --project samples/OptionPricing.Demo -c Release

Market: S=100, r=8.0 %, σ=25 %, q=3.0 %
Contract: Put, K=100, T=1 years

Method                                     Style          Price   Std err      Time
-----------------------------------------------------------------------------------
Black-Scholes                              European      7.2385         -     0.6ms
Binomial (CRR, 1000 steps)                 European      7.2361         -     3.4ms
Binomial (CRR, 1000 steps)                 American      7.8377         -     6.2ms
Monte Carlo (500,000 paths, antithetic)    European      7.2331    0.0077    17.8ms

Greeks (European put): analytic vs finite difference
  Delta   -0.36158   -0.36164
  Gamma    0.01469    0.01469
  Vega    36.72358   36.72357   (per 1.00 vol)
  Theta   -2.20347   -2.20348   (per year)
  Rho    -43.39638  -43.39638   (per 1.00 rate)
```

The binomial and Monte Carlo prices converge to Black-Scholes, and the American put is worth more than the European put — the early-exercise premium.

## How correctness is tested

| Check | What it proves |
|---|---|
| Hull textbook examples (Black-Scholes call 4.7594 / put 0.8086; American put 4.49 on a 5-step tree, converging to 4.283) | Formulas and tree match the standard reference |
| 324 Black-Scholes prices and Greeks vs SciPy, to 1e-10 | The hand-written normal CDF and formulas are exact |
| Put-call parity, with and without dividends | No-arbitrage relationship holds |
| Binomial (2,000 steps) → Black-Scholes | The tree converges |
| Monte Carlo within 4 standard errors of Black-Scholes | The simulation is unbiased |
| Antithetic variates lower the standard error | Variance reduction works |
| Finite-difference Greeks ≈ analytic Greeks | Greeks are consistent |
| American call (no dividends) = European call | Early-exercise logic is correct |
| Invalid inputs throw | Pricing never silently returns NaN |

The SciPy reference values live in [`reference-data/`](reference-data/) and are shared by both test suites, so the C# and Python implementations cannot drift apart.

## Project structure

```
option-pricing-lib/
├── src/OptionPricing.Core/          C# library
│   ├── Models/                      Option, MarketData, PricingResult, Greeks
│   ├── Maths/                       Normal CDF/PDF, seeded Gaussian generator
│   ├── Pricers/                     Black-Scholes, binomial tree, Monte Carlo
│   └── Sensitivities/               Finite-difference Greeks for any pricer
├── tests/OptionPricing.Tests/       xUnit tests
├── samples/OptionPricing.Demo/      Console app comparing all methods
├── python/                          Python mirror (NumPy/SciPy) + pytest suite
│   └── scripts/generate_reference_data.py
├── reference-data/                  SciPy reference values used by both test suites
├── docs/MATHS.md                    Formulas and derivations
├── docs/ROADMAP.md                  What to build next
└── .github/workflows/ci.yml         Build, lint, test and coverage on every push
```

## Getting started

### C# (.NET 10)

```bash
dotnet build
dotnet test
dotnet run --project samples/OptionPricing.Demo -c Release
```

```csharp
using OptionPricing.Core.Models;
using OptionPricing.Core.Pricers;

var market = new MarketData(spot: 100, riskFreeRate: 0.08, volatility: 0.25, dividendYield: 0.03);
var put = new Option(OptionType.Put, strike: 100, timeToExpiry: 1.0, ExerciseStyle.American);

double price = new BinomialTreePricer(steps: 1000).Price(put, market).Price;
```

### Python (3.11+)

```bash
cd python
python -m venv .venv && source .venv/bin/activate   # Windows: .venv\Scripts\activate
pip install -e ".[dev]"
pytest
```

```python
from option_pricing import MarketData, Option, OptionType, black_scholes

market = MarketData(spot=100, risk_free_rate=0.08, volatility=0.25, dividend_yield=0.03)
print(black_scholes.price(Option(OptionType.CALL, 100, 1.0), market).price)
```

## Design choices

- **Contract and market are separate types.** `Option` holds the terms; `MarketData` holds spot, rate, volatility and dividend yield. The same contract can be repriced under bumped or stressed markets, which is how risk systems work.
- **One interface, many methods.** Every pricer implements `IOptionPricer`, and says what it supports, so methods can be swapped and compared.
- **Fail loudly.** Inputs are validated on construction; bad data throws instead of producing NaN prices.
- **Reproducible randomness.** Monte Carlo takes a seed, so tests are deterministic.
- **Warnings are errors.** The build runs .NET's recommended analysers and fails on any warning.

## Maths

See [docs/MATHS.md](docs/MATHS.md) for the model, formulas, Greeks and references.

## Roadmap

See [docs/ROADMAP.md](docs/ROADMAP.md): implied volatility, benchmarks, Asian and barrier options with control variates, Longstaff-Schwartz, and a pricing API.
