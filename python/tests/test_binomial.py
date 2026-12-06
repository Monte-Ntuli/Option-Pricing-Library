import pytest

from option_pricing import ExerciseStyle, MarketData, Option, OptionType, binomial, black_scholes

# Hull, Options, Futures and Other Derivatives: American put, S=50, K=50, r=10%, sigma=40%, T=5 months.
HULL_MARKET = MarketData(spot=50, risk_free_rate=0.10, volatility=0.40)
HULL_AMERICAN_PUT = Option(OptionType.PUT, 50, 5 / 12, ExerciseStyle.AMERICAN)


def test_matches_hull_five_step_tree():
    assert binomial.price(HULL_AMERICAN_PUT, HULL_MARKET, steps=5).price == pytest.approx(4.49, abs=5e-3)


@pytest.mark.parametrize("steps, expected", [(30, 4.263), (50, 4.272), (100, 4.278), (500, 4.283)])
def test_converges_like_hull_table(steps, expected):
    assert binomial.price(HULL_AMERICAN_PUT, HULL_MARKET, steps=steps).price == pytest.approx(expected, abs=5e-4)


@pytest.mark.parametrize("option_type", list(OptionType))
def test_european_converges_to_black_scholes(option_type):
    option = Option(option_type, 100, 1.0)
    market = MarketData(spot=100, risk_free_rate=0.06, volatility=0.3, dividend_yield=0.02)
    tree = binomial.price(option, market, steps=2000).price
    assert tree == pytest.approx(black_scholes.price(option, market).price, abs=5e-3)


def test_american_put_is_worth_at_least_european_put():
    european = Option(OptionType.PUT, 50, 5 / 12)
    assert binomial.price(HULL_AMERICAN_PUT, HULL_MARKET).price > binomial.price(european, HULL_MARKET).price


def test_american_call_without_dividends_equals_european_call():
    market = MarketData(spot=100, risk_free_rate=0.05, volatility=0.25)
    american = binomial.price(Option(OptionType.CALL, 100, 1.0, ExerciseStyle.AMERICAN), market).price
    european = binomial.price(Option(OptionType.CALL, 100, 1.0), market).price
    assert american == pytest.approx(european, abs=1e-10)
