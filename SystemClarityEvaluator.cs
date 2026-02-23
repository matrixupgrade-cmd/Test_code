using System;
using System.Collections.Generic;

namespace WisdomOfTheAncients;

public enum StrategyDecision
{
    Wait,
    Act,
    Undetermined
}

public sealed record StockMeasure(
    double PriceImpulse,
    double VolumePressure,
    double SignedSentiment,
    double Volatility,
    double MarketAlignment,
    double DriftComplexity,
    double AttractorStrength,
    double NoiseLevel,
    int FluxSense // NEW: discrete curl / structural flux
);

public sealed record ClarityConfig(
    double ComputePower,
    double FluxActionThreshold,
    double TruthConfirmThreshold,
    double TruthRejectThreshold,
    int MinSamples,
    double CumulativeFluxScale,
    double NonLinearity,
    double NonIidness,
    double FluxSenseScale,   // NEW: scale for normalizing FluxSense
    int MinFluxSense         // NEW: minimum structural flux for Act
);

public sealed record ClarityResult(
    StrategyDecision Decision,
    bool ClarityConfirmed,
    double MarketTensionFlux,
    double CumulativeFlux,
    double Convergence,
    double TruthValue,
    double AlignmentWindow,
    double DriftComplexity,
    double EmergentAttractor,
    int SamplesUsed,
    string Reason);

public sealed class AcceptanceConditions<TState>
{
    public IReadOnlyCollection<TState> PersistenceSet { get; }
    public double BoundedDriftBound { get; }
    public double SeparationConstant { get; }
    public Func<TState, bool> Accepts { get; }

    public AcceptanceConditions(
        IReadOnlyCollection<TState> persistenceSet,
        double boundedDriftBound,
        double separationConstant,
        Func<TState, bool> accepts)
    {
        PersistenceSet = persistenceSet;
        BoundedDriftBound = boundedDriftBound;
        SeparationConstant = separationConstant;
        Accepts = accepts;
    }
}

public sealed record EvaluatorAcceptanceConfig<TState>(
    AcceptanceConditions<TState> Acceptance);

public static class SystemClarityEvaluator
{
    public static ClarityResult Evaluate(
        LinkedList<StockMeasure> measures,
        ClarityConfig config)
        => Evaluate<StockMeasure>(measures, config, null);

    public static ClarityResult Evaluate<TState>(
        LinkedList<StockMeasure> measures,
        ClarityConfig config,
        EvaluatorAcceptanceConfig<TState>? acceptanceConfig)
    {
        if (measures is null) throw new ArgumentNullException(nameof(measures));
        if (config is null) throw new ArgumentNullException(nameof(config));

        if (measures.Count == 0)
        {
            return new ClarityResult(
                StrategyDecision.Undetermined,
                ClarityConfirmed: false,
                MarketTensionFlux: 0.0,
                CumulativeFlux: 0.0,
                Convergence: 0.0,
                TruthValue: 0.0,
                AlignmentWindow: 0.0,
                DriftComplexity: 0.0,
                EmergentAttractor: 0.0,
                SamplesUsed: 0,
                Reason: "No stock measures provided.");
        }

        double cumulativeFlux = 0.0;
        double maxFluxSeen = 0.0;
        double alignmentEwma = 0.0;
        double driftComplexityEwma = 0.0;
        double emergentAttractorEwma = 0.0;
        double currentFlux = 0.0;

        int i = 0;

        foreach (var m in measures)
        {
            i++;

            currentFlux = ComputeMarketTensionFlux(m, config);
            cumulativeFlux += currentFlux;
            maxFluxSeen = Math.Max(maxFluxSeen, currentFlux);

            alignmentEwma = 0.85 * alignmentEwma + 0.15 * Clamp01(m.MarketAlignment);
            driftComplexityEwma = 0.80 * driftComplexityEwma + 0.20 * Clamp01(m.DriftComplexity);
            emergentAttractorEwma = 0.75 * emergentAttractorEwma + 0.25 * Clamp01(m.AttractorStrength);

            var convergence = ComputeConvergence(currentFlux, cumulativeFlux, maxFluxSeen, config.CumulativeFluxScale);
            var truthValue = ComputeTruthValue(
                convergence,
                alignmentEwma,
                emergentAttractorEwma,
                driftComplexityEwma,
                m,
                config,
                i);

            // Optional acceptance gating
            if (acceptanceConfig is not null)
            {
                var acc = acceptanceConfig.Acceptance;
                if (!acc.Accepts((TState)(object)m))
                {
                    return new ClarityResult(
                        StrategyDecision.Wait,
                        ClarityConfirmed: false,
                        MarketTensionFlux: currentFlux,
                        CumulativeFlux: cumulativeFlux,
                        Convergence: convergence,
                        TruthValue: truthValue,
                        AlignmentWindow: alignmentEwma,
                        DriftComplexity: driftComplexityEwma,
                        EmergentAttractor: emergentAttractorEwma,
                        SamplesUsed: i,
                        Reason: "Acceptance conditions not satisfied.");
                }
            }

            if (i >= config.MinSamples)
            {
                // Structural flux gate
                if (m.FluxSense >= config.MinFluxSense &&
                    currentFlux >= config.FluxActionThreshold &&
                    truthValue >= config.TruthConfirmThreshold)
                {
                    return new ClarityResult(
                        StrategyDecision.Act,
                        ClarityConfirmed: true,
                        MarketTensionFlux: currentFlux,
                        CumulativeFlux: cumulativeFlux,
                        Convergence: convergence,
                        TruthValue: truthValue,
                        AlignmentWindow: alignmentEwma,
                        DriftComplexity: driftComplexityEwma,
                        EmergentAttractor: emergentAttractorEwma,
                        SamplesUsed: i,
                        Reason: "Truth value, tension flux, and structural flux indicate actionable clarity.");
                }

                if (truthValue <= config.TruthRejectThreshold)
                {
                    return new ClarityResult(
                        StrategyDecision.Wait,
                        ClarityConfirmed: false,
                        MarketTensionFlux: currentFlux,
                        CumulativeFlux: cumulativeFlux,
                        Convergence: convergence,
                        TruthValue: truthValue,
                        AlignmentWindow: alignmentEwma,
                        DriftComplexity: driftComplexityEwma,
                        EmergentAttractor: emergentAttractorEwma,
                        SamplesUsed: i,
                        Reason: "System clarity is too weak; wait for additional structure.");
                }
            }
        }

        var finalConvergence = ComputeConvergence(currentFlux, cumulativeFlux, maxFluxSeen, config.CumulativeFluxScale);
        var finalTruthValue = ComputeTruthValue(
            finalConvergence,
            alignmentEwma,
            emergentAttractorEwma,
            driftComplexityEwma,
            measures.Last!.Value,
            config,
            i);

        return new ClarityResult(
            StrategyDecision.Wait,
            ClarityConfirmed: finalTruthValue >= config.TruthConfirmThreshold &&
                              measures.Last!.Value.FluxSense >= config.MinFluxSense,
            MarketTensionFlux: currentFlux,
            CumulativeFlux: cumulativeFlux,
            Convergence: finalConvergence,
            TruthValue: finalTruthValue,
            AlignmentWindow: alignmentEwma,
            DriftComplexity: driftComplexityEwma,
            EmergentAttractor: emergentAttractorEwma,
            SamplesUsed: i,
            Reason: "Finite observation window ended without strong act trigger.");
    }

    private static double ComputeMarketTensionFlux(StockMeasure m, ClarityConfig c)
    {
        var impulse = Clamp01(m.PriceImpulse);
        var volume = Clamp01(m.VolumePressure);
        var sentiment = 0.5 + 0.5 * Clamp(m.SignedSentiment, -1.0, 1.0);
        var volatility = Clamp01(m.Volatility);

        // Structural flux from discrete curl (FluxSense)
        double structuralFlux = 0.0;
        if (c.FluxSenseScale > 0.0)
        {
            structuralFlux = Math.Tanh(m.FluxSense / c.FluxSenseScale); // [-1,1]
        }

        var rawFlux =
            0.30 * impulse +
            0.20 * volume +
            0.15 * sentiment +
            0.15 * volatility +
            0.20 * structuralFlux;

        var nonlinearLift = 1.0 + Clamp01(c.NonLinearity) * Math.Pow(Clamp01(rawFlux), 0.40);
        var noisePenalty = 1.0 - 0.40 * Clamp01(m.NoiseLevel);

        return Clamp01(rawFlux * nonlinearLift * noisePenalty);
    }

    private static double ComputeConvergence(double currentFlux, double cumulativeFlux, double maxFluxSeen, double cumulativeFluxScale)
    {
        var safeScale = Math.Max(0.0001, cumulativeFluxScale);
        var normalizedCumFlux = 1.0 - Math.Exp(-Math.Max(0.0, cumulativeFlux) / safeScale);
        var normalizedCurrent = maxFluxSeen <= 0.0 ? 0.0 : Clamp01(currentFlux / maxFluxSeen);

        return Clamp01(1.0 - (normalizedCurrent * (1.0 - normalizedCumFlux)));
    }

    private static double ComputeTruthValue(
        double convergence,
        double alignmentWindow,
        double emergentAttractor,
        double driftComplexity,
        StockMeasure m,
        ClarityConfig config,
        int sampleIndex)
    {
        var baseTruth = (convergence + alignmentWindow) / 2.0;
        var attractorBoost = 0.25 * Clamp01(emergentAttractor);
        var complexityPenalty = 0.20 * Clamp01(driftComplexity);
        var nonIidPenalty = 0.15 * Clamp01(config.NonIidness);
        var computeBoost = Math.Log1p(Math.Max(0.0, config.ComputePower)) / (1.0 + 0.06 * sampleIndex);

        double structuralFlux = 0.0;
        if (config.FluxSenseScale > 0.0)
        {
            structuralFlux = Math.Tanh(m.FluxSense / config.FluxSenseScale);
        }
        var fluxBoost = 0.15 * structuralFlux;

        return Clamp01(
            baseTruth +
            attractorBoost +
            0.08 * computeBoost +
            fluxBoost -
            complexityPenalty -
            nonIidPenalty);
    }

    private static double Clamp(double value, double min, double max)
        => Math.Max(min, Math.Min(max, value));

    private static double Clamp01(double value)
        => Clamp(value, 0.0, 1.0);
}
