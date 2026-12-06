# The maths behind the pricers

Notation used throughout:

| Symbol | Meaning | Code |
|---|---|---|
| $S$ | Spot price of the underlying | `MarketData.Spot` |
| $K$ | Strike price | `Option.Strike` |
| $T$ | Time to expiry in years | `Option.TimeToExpiry` |
| $r$ | Risk-free rate, continuously compounded | `MarketData.RiskFreeRate` |
| $q$ | Continuous dividend yield | `MarketData.DividendYield` |
| $\sigma$ | Volatility of the underlying | `MarketData.Volatility` |
| $N(x)$ | Standard normal CDF | `NormalDistribution.Cdf` |
| $\varphi(x)$ | Standard normal PDF | `NormalDistribution.Pdf` |

## 1. The model

Under the risk-neutral measure the underlying follows geometric Brownian motion:

$$dS_t = (r - q)\,S_t\,dt + \sigma\,S_t\,dW_t$$

which has the exact solution

$$S_T = S_0 \exp\left[\left(r - q - \tfrac{1}{2}\sigma^2\right)T + \sigma\sqrt{T}\,Z\right], \qquad Z \sim N(0,1).$$

The price of any European payoff is its discounted risk-neutral expectation: $V_0 = e^{-rT}\,\mathbb{E}[\text{payoff}(S_T)]$.

## 2. Black-Scholes-Merton (`BlackScholesPricer`)

$$d_1 = \frac{\ln(S/K) + (r - q + \tfrac{1}{2}\sigma^2)T}{\sigma\sqrt{T}}, \qquad d_2 = d_1 - \sigma\sqrt{T}$$

$$C = S e^{-qT} N(d_1) - K e^{-rT} N(d_2)$$

$$P = K e^{-rT} N(-d_2) - S e^{-qT} N(-d_1)$$

**Put-call parity** (a test in both suites): $C - P = S e^{-qT} - K e^{-rT}$.

### Greeks

| Greek | Call | Put |
|---|---|---|
| Delta $\partial V/\partial S$ | $e^{-qT} N(d_1)$ | $-e^{-qT} N(-d_1)$ |
| Gamma $\partial^2 V/\partial S^2$ | $\dfrac{e^{-qT}\varphi(d_1)}{S\sigma\sqrt{T}}$ | same |
| Vega $\partial V/\partial \sigma$ | $S e^{-qT}\varphi(d_1)\sqrt{T}$ | same |
| Theta $-\partial V/\partial T$ | $-\dfrac{S e^{-qT}\varphi(d_1)\sigma}{2\sqrt{T}} - rKe^{-rT}N(d_2) + qSe^{-qT}N(d_1)$ | $-\dfrac{S e^{-qT}\varphi(d_1)\sigma}{2\sqrt{T}} + rKe^{-rT}N(-d_2) - qSe^{-qT}N(-d_1)$ |
| Rho $\partial V/\partial r$ | $K T e^{-rT} N(d_2)$ | $-K T e^{-rT} N(-d_2)$ |

Units: vega and rho are per 1.00 change (divide by 100 for "per 1 vol point" or "per 1%"); theta is per year (divide by 365 for "per day").

### The normal CDF

.NET has no built-in normal CDF, so `NormalDistribution.Cdf` implements Hart's double-precision rational approximation as published by Graeme West (2005), *Better approximations to cumulative normal functions*. The `BlackScholesReferenceTests` check it — and every price and Greek — against SciPy on 324 cases to within $10^{-10}$.

## 3. Binomial tree (`BinomialTreePricer`)

Cox-Ross-Rubinstein parameters for $n$ steps of length $\Delta t = T/n$:

$$u = e^{\sigma\sqrt{\Delta t}}, \qquad d = 1/u, \qquad p = \frac{e^{(r-q)\Delta t} - d}{u - d}$$

Start from the payoff at each terminal node $S_0 u^{j} d^{\,n-j}$ and step backwards:

$$V_{i,j} = e^{-r\Delta t}\left[p\,V_{i+1,j+1} + (1-p)\,V_{i+1,j}\right]$$

For **American** options, take $\max(V_{i,j},\ \text{payoff}(S_{i,j}))$ at every node — the holder exercises early when that is worth more than waiting.

Properties checked by the tests:
- European prices converge to Black-Scholes as $n \to \infty$ (error roughly $O(1/n)$, with odd/even oscillation).
- An American put is worth more than the European put (early-exercise premium).
- An American call on a non-dividend-paying asset equals the European call (never optimal to exercise early).
- Hull's textbook American put (S = K = 50, r = 10%, σ = 40%, T = 5 months) gives 4.49 with 5 steps and 4.263, 4.272, 4.278, 4.283 with 30, 50, 100, 500 steps.

## 4. Monte Carlo (`MonteCarloPricer`)

Draw $Z_1,\dots,Z_M \sim N(0,1)$, simulate $S_T^{(i)}$ with the exact solution above, and estimate

$$\hat V = e^{-rT}\,\frac{1}{M}\sum_{i=1}^{M} \text{payoff}\left(S_T^{(i)}\right), \qquad \text{SE} = e^{-rT}\,\frac{s}{\sqrt{M}}$$

where $s$ is the sample standard deviation of the payoffs. A 95% confidence interval is $\hat V \pm 1.96\,\text{SE}$.

**Antithetic variates:** for each $Z_i$ also use $-Z_i$ and average the two payoffs. The pair is negatively correlated, so the variance falls at no extra random-number cost. The tests check that the standard error drops.

## 5. Finite-difference Greeks (`FiniteDifferenceGreeks`)

Bump an input, reprice, and take central differences — works with any pricer, including the binomial tree for American options:

$$\Delta \approx \frac{V(S+h) - V(S-h)}{2h}, \qquad \Gamma \approx \frac{V(S+h) - 2V(S) + V(S-h)}{h^2}$$

Vega, rho and theta use the same central difference on $\sigma$, $r$ and $T$. The tests check these against the analytic Black-Scholes Greeks.

## References

- John C. Hull, *Options, Futures, and Other Derivatives* — chapters on binomial trees, Black-Scholes-Merton and the Greeks.
- Paul Glasserman, *Monte Carlo Methods in Financial Engineering* — variance reduction.
- Graeme West (2005), "Better approximations to cumulative normal functions", *Wilmott Magazine*.
