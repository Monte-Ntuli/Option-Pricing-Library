# Roadmap

The foundation prices vanilla European and American options three ways, with tests that tie
them together. Work through these in order; tick them off as you go.

## Next: finish the core library

- [ ] **Implied volatility** — solve Black-Scholes for σ given a market price. Newton-Raphson using vega, with a bisection (or Brent) fallback when vega is tiny. Test: price → implied vol → price round-trips.
- [ ] **Benchmarks** — add a `benchmarks/` project with BenchmarkDotNet. Measure Black-Scholes, binomial (100 / 1,000 / 5,000 steps) and Monte Carlo (10k / 100k / 1M paths). Put the table in the README.
- [ ] **Coverage gate in CI** — switch the C# tests to `coverlet.msbuild` and fail the build below 80%, like the Python job does at 90%.
- [ ] **Binomial Greeks from the tree** — read delta and gamma off the first two levels of the tree instead of bumping, and compare with `FiniteDifferenceGreeks`.

## Then: path-dependent options (Monte Carlo with time steps)

- [ ] Simulate full paths with `n` time steps (not just the terminal value).
- [ ] **Asian options** (average-price) — add a geometric Asian as a **control variate**; it has a closed form, so it cuts the variance of the arithmetic Asian estimate sharply.
- [ ] **Barrier options** (up-and-out, down-and-in) — compare with the closed-form barrier formulas.
- [ ] Parallelise path generation (`Parallel.For` with one seeded generator per thread) and benchmark the speed-up.
- [ ] Replace Box-Muller with a faster normal generator, or try quasi-random (Sobol) numbers.

## Then: American options beyond the tree

- [ ] **Longstaff-Schwartz** least-squares Monte Carlo for American options. Check it against the binomial tree.
- [ ] Finite-difference PDE solver (Crank-Nicolson) for European and American options.

## Then: make it a service (ties in with the Pricing Service API project)

- [ ] ASP.NET Core minimal API: `POST /price` and `POST /greeks`, with OpenAPI docs.
- [ ] Docker image and a GitHub Actions deploy to AWS (Lambda or ECS).
- [ ] Load test it and publish the latency numbers.

## Ideas for South African context

- [ ] Price options on a JSE share (e.g. a Top 40 constituent) using historical volatility from daily prices.
- [ ] Compare historical volatility with implied volatility from listed SAFEX options where data is available.
