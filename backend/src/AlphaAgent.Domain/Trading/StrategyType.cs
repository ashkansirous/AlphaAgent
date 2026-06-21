namespace AlphaAgent.Domain.Trading;

// Deterministic strategy presets the user picks from when creating a portfolio.
// Each maps to a fixed parameter set (see StrategyConfig) — the "deterministic"
// half of the deterministic-vs-probabilistic story.
public enum StrategyType
{
    Conservative,
    Balanced,
    Aggressive
}
