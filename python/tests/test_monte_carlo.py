import pytest

from option_pricing import ExerciseStyle, MarketData, Option, OptionType, black_scholes, monte_carlo

MARKET = MarketData(spot=100, risk_free_rate=0.05, volatility=0.2, dividend_yield=0.01)


@pytest.mark.parametrize("option_type", list(OptionType))
def test_within_four_standard_errors_of_black_scholes(option_type):
    option = Option(option_type, 105, 1.0)
    result = monte_carlo.price(option, MARKET, paths=200_000, seed=7)
    exact = black_scholes.price(option, MARKET).price
    assert abs(result.price - exact) < 4 * result.standard_error


def test_same_seed_gives_same_price():
    option = Option(OptionType.CALL, 100, 1.0)
    assert monte_carlo.price(option, MARKET, seed=1).price == monte_carlo.price(option, MARKET, seed=1).price


def test_antithetic_variates_reduce_standard_error():
    option = Option(OptionType.CALL, 100, 1.0)
    plain = monte_carlo.price(option, MARKET, paths=50_000, antithetic=False)
    antithetic = monte_carlo.price(option, MARKET, paths=50_000, antithetic=True)
    assert antithetic.standard_error < plain.standard_error


def test_rejects_american_options():
    with pytest.raises(NotImplementedError):
        monte_carlo.price(Option(OptionType.PUT, 100, 1.0, ExerciseStyle.AMERICAN), MARKET)
