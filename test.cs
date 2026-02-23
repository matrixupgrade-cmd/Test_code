using System;
using System.Collections.Generic;
using System.Linq;

// Core enums & clarity types
public enum StrategyDecision { Wait, Act }

public sealed class ClarityResult
{
    public double TruthValue { get; init; }
    public double MarketTensionFlux { get; init; }
    public bool ClarityConfirmed { get; init; }
    public StrategyDecision Decision { get; init; }
    public string Reason { get; init; } = "";
}

public sealed class ClarityConfig
{
    public double FluxActionThreshold { get; init; } = 0.6;
    public double TruthConfirmThreshold { get; init; } = 0.6;
    public double MinFluxSense { get; init; } = 0.1;
}

// Market data
public sealed class StockMeasure
{
    public DateTime Time { get; init; }
    public double Price { get; init; }
    public double Volume { get; init; }
    public double Volatility { get; init; }
    public double Sentiment { get; init; }
}

public sealed class AssetMeasures
{
    public string Symbol { get; init; } = "";
    public LinkedList<StockMeasure> Measures { get; init; } = new();
}

// Portfolio types (abbreviated for brevity — add your full OptionLeg/SectorExposure/RiskProfile if needed)
public sealed class OptionLeg
{
    public string Underlying { get; init; } = "";
    public string Sector { get; init; } = "";
    public bool IsLong { get; init; }
    public string OptionType { get; init; } = "";
    public double Strike { get; init; }
    public int DaysToExpiry { get; init; }
    public double Quantity { get; init; }
    public double Delta { get; init; }
}

public sealed class SectorExposure
{
    public string Sector { get; init; } = "";
    public double Weight { get; init; }
    public double Beta { get; init; }
    public double CorrToSpy { get; init; }
}

public sealed class RiskProfile
{
    public double GrossExposure { get; init; }
    public double NetExposure { get; init; }
    public double Convexity { get; init; }
    public double TailRisk { get; init; }
}

public sealed class Env
{
    public IReadOnlyList<OptionLeg> Legs { get; init; }
    public IReadOnlyList<SectorExposure> SectorMix { get; init; }
    public RiskProfile Risk { get; init; }
    public double CashBuffer { get; init; }
    public string Tag { get; init; } = "";

    public double OptionCapacityScore { get; init; }
    public double AnchorProximity { get; init; }
    public double ParsimonyScore { get; init; }
    public double TrendAffinity { get; init; }

    public Env(
        IReadOnlyList<OptionLeg> legs,
        IReadOnlyList<SectorExposure> sectorMix,
        RiskProfile risk,
        double cashBuffer,
        string tag,
        double optionCapacityScore,
        double anchorProximity,
        double parsimonyScore,
        double trendAffinity)
    {
        Legs = legs ?? Array.Empty<OptionLeg>();
        SectorMix = sectorMix ?? Array.Empty<SectorExposure>();
        Risk = risk ?? new RiskProfile { GrossExposure = 1.0, NetExposure = 0.0, Convexity = 0.0, TailRisk = 0.0 };
        CashBuffer = cashBuffer;
        Tag = tag;
        OptionCapacityScore = optionCapacityScore;
        AnchorProximity = anchorProximity;
        ParsimonyScore = parsimonyScore;
        TrendAffinity = trendAffinity;
    }

    public Env With(
        IReadOnlyList<OptionLeg>? legs = null,
        IReadOnlyList<SectorExposure>? sectorMix = null,
        RiskProfile? risk = null,
        double? cashBuffer = null,
        string? tag = null,
        double? optionCapacityScore = null,
        double? anchorProximity = null,
        double? parsimonyScore = null,
        double? trendAffinity = null)
    {
        return new Env(
            legs ?? Legs,
            sectorMix ?? SectorMix,
            risk ?? Risk,
            cashBuffer ?? CashBuffer,
            tag ?? Tag,
            optionCapacityScore ?? OptionCapacityScore,
            anchorProximity ?? AnchorProximity,
            parsimonyScore ?? ParsimonyScore,
            trendAffinity ?? TrendAffinity);
    }

    public override string ToString() => Tag;
}

// Regime types
public sealed class AssetRegime
{
    public string Symbol { get; init; } = "";
    public string Sector { get; init; } = "";
    public double AlignmentWindow { get; init; }
    public double DriftComplexity { get; init; }
    public double EmergentAttractor { get; init; }
    public double Volatility { get; init; }
    public double FluxSense { get; init; }
}

public sealed class SectorRegime
{
    public string Sector { get; init; } = "";
    public double Alignment { get; init; }
    public double Coherence { get; init; }
    public double RiskOn { get; init; }
    public double Flux { get; init; }
}

public sealed class FusedRegime
{
    public double GlobalAlignment { get; init; }
    public double CrossAssetCoherence { get; init; }
    public double RiskOnScore { get; init; }
    public double StructuralFlux { get; init; }
}

public sealed class FusionWeights
{
    public double WAlignment { get; set; } = 0.4;
    public double WCoherence { get; set; } = 0.3;
    public double WRiskOn { get; set; } = 0.2;
    public double WFlux { get; set; } = 0.1;
}

public sealed class SectorWeights
{
    public Dictionary<string, double> Weights { get; } = new();
}

// Regime builders (your code, unchanged)
public static class SectorRegimeBuilder
{
    public static IReadOnlyList<SectorRegime> Build(IReadOnlyList<AssetRegime> assets)
    {
        return assets
            .GroupBy(a => a.Sector)
            .Select(g =>
            {
                var list = g.ToList();
                double align = list.Average(x => x.AlignmentWindow);
                double meanDrift = list.Average(x => x.DriftComplexity);
                double driftDisp = list.Average(x => Math.Abs(x.DriftComplexity - meanDrift));
                double coherence = 1.0 - driftDisp;
                double riskOn = list.Average(x => x.EmergentAttractor * Math.Max(0.0, x.FluxSense));
                double flux = list.Average(x => x.FluxSense);

                return new SectorRegime
                {
                    Sector = g.Key,
                    Alignment = align,
                    Coherence = coherence,
                    RiskOn = riskOn,
                    Flux = flux
                };
            })
            .ToList();
    }
}

public static class SectorWeightedFusion
{
    public static FusedRegime Fuse(IReadOnlyList<SectorRegime> sectors, SectorWeights w)
    {
        double sumW = sectors.Sum(s => w.Weights.GetValueOrDefault(s.Sector, 0.0));
        if (sumW <= 0) sumW = 1.0;

        double globalAlignment = sectors.Sum(s => w.Weights.GetValueOrDefault(s.Sector, 0.0) * s.Alignment) / sumW;
        double coherence = sectors.Sum(s => w.Weights.GetValueOrDefault(s.Sector, 0.0) * s.Coherence) / sumW;
        double riskOn = sectors.Sum(s => w.Weights.GetValueOrDefault(s.Sector, 0.0) * s.RiskOn) / sumW;
        double flux = sectors.Sum(s => w.Weights.GetValueOrDefault(s.Sector, 0.0) * s.Flux) / sumW;

        return new FusedRegime
        {
            GlobalAlignment = globalAlignment,
            CrossAssetCoherence = coherence,
            RiskOnScore = riskOn,
            StructuralFlux = flux
        };
    }
}

// Clarity evaluator (your code, unchanged)
public static class MultiAssetClarityEvaluator
{
    public static ClarityResult Evaluate(FusedRegime fused, FusionWeights w, ClarityConfig config)
    {
        double truth = w.WAlignment * fused.GlobalAlignment +
                       w.WCoherence * fused.CrossAssetCoherence +
                       w.WRiskOn * fused.RiskOnScore +
                       w.WFlux * fused.StructuralFlux;

        double flux = 0.5 * fused.StructuralFlux + 0.5 * fused.RiskOnScore;

        bool act = flux >= config.FluxActionThreshold &&
                   truth >= config.TruthConfirmThreshold &&
                   fused.StructuralFlux >= config.MinFluxSense;

        return new ClarityResult
        {
            TruthValue = truth,
            MarketTensionFlux = flux,
            ClarityConfirmed = act,
            Decision = act ? StrategyDecision.Act : StrategyDecision.Wait,
            Reason = act ? "Actionable coherence detected" : "Clarity insufficient"
        };
    }
}

// Oracle & scoring (your code, unchanged)
public interface IOracle
{
    Env SelectTarget(ProtoMolecule pm, IEnumerable<Env> candidates, Func<Env, double> scoreFn);
}

public sealed class Oracle : IOracle
{
    public Env SelectTarget(ProtoMolecule pm, IEnumerable<Env> candidates, Func<Env, double> scoreFn)
    {
        return candidates.OrderByDescending(scoreFn).FirstOrDefault() ?? pm.State;
    }
}

public sealed class OracleScoring
{
    public double Score(Env env, FusedRegime regime)
    {
        double regimeAlignment = 1.0 - Math.Abs(env.Risk.Convexity - regime.StructuralFlux);
        return 0.3 * regimeAlignment + 0.2 * env.Risk.Convexity + 0.2 * (1 - env.Risk.TailRisk) +
               0.15 * env.AnchorProximity + 0.1 * env.OptionCapacityScore + 0.05 * env.ParsimonyScore;
    }
}

// Patched ProtoMolecule (injectable)
public sealed class ProtoMolecule
{
    public Env State { get; }
    public HashSet<Env> AnchorPoints { get; }
    public int OptionCapacity { get; }
    public HashSet<Env> EdgeOfComputability { get; }

    public Func<Env, IReadOnlyList<Env>> ComputeFn { get; }
    public Func<Env, Env, Env> RecombineFn { get; }

    public ProtoMolecule(
        Env state,
        HashSet<Env> anchorPoints,
        int optionCapacity,
        HashSet<Env> edgeOfComputability,
        Func<Env, IReadOnlyList<Env>> computeFn,
        Func<Env, Env, Env> recombineFn)
    {
        State = state;
        AnchorPoints = anchorPoints ?? new HashSet<Env>();
        OptionCapacity = optionCapacity;
        EdgeOfComputability = edgeOfComputability ?? new HashSet<Env> { state };
        ComputeFn = computeFn ?? (_ => Array.Empty<Env>());
        RecombineFn = recombineFn ?? ((a, b) => a);
    }

    public IReadOnlyList<Env> Compute(Env env) => ComputeFn(env);
    public Env Recombine(Env a, Env b) => RecombineFn(a, b);

    public ProtoMolecule Step()
    {
        var candidates = Compute(State);
        if (candidates.Count == 0) return this;

        var next = candidates[0];
        var newAnchors = new HashSet<Env>(AnchorPoints);
        int newCap = OptionCapacity + candidates.Count;

        return new ProtoMolecule(next, newAnchors, newCap, EdgeOfComputability, ComputeFn, RecombineFn);
    }

    public ProtoMolecule CollapseStep(Env target)
    {
        if (!EdgeOfComputability.Contains(target))
            throw new InvalidOperationException("Target not safe");

        var newAnchors = new HashSet<Env>(AnchorPoints) { target };
        int newCap = OptionCapacity + 1;

        return new ProtoMolecule(target, newAnchors, newCap, EdgeOfComputability, ComputeFn, RecombineFn);
    }
}

// IntegrationEngine (your code)
public sealed class IntegrationEngine
{
    private ProtoMolecule _pm;
    private readonly IOracle _oracle;
    private readonly OracleScoring _scoring;
    private readonly ClarityConfig _clarityConfig;
    private readonly FusionWeights _fusionWeights;

    public IntegrationEngine(
        ProtoMolecule initialPm,
        IOracle oracle,
        OracleScoring scoring,
        ClarityConfig clarityConfig,
        FusionWeights fusionWeights)
    {
        _pm = initialPm;
        _oracle = oracle;
        _scoring = scoring;
        _clarityConfig = clarityConfig;
        _fusionWeights = fusionWeights;
    }

    public (ProtoMolecule pm, ClarityResult clarity) Step(
        IReadOnlyList<AssetMeasures> universe,
        IReadOnlyList<AssetRegime> assetRegimes,
        SectorWeights sectorWeights)
    {
        var sectorRegimes = SectorRegimeBuilder.Build(assetRegimes);
        var fused = SectorWeightedFusion.Fuse(sectorRegimes, sectorWeights);

        var clarity = MultiAssetClarityEvaluator.Evaluate(fused, _fusionWeights, _clarityConfig);

        if (clarity.Decision == StrategyDecision.Wait)
        {
            _pm = _pm.Step();
            return (_pm, clarity);
        }

        if (clarity.Decision == StrategyDecision.Act)
        {
            var direct = _pm.Compute(_pm.State);
            var recombos = direct.Select(d => _pm.Recombine(_pm.State, d));
            var anchors = _pm.AnchorPoints;

            var allCandidates = direct.Concat(recombos).Concat(anchors).Distinct().ToList();

            if (allCandidates.Count == 0) return (_pm, clarity);

            Env target = _oracle.SelectTarget(_pm, allCandidates, env => _scoring.Score(env, fused));

            _pm = _pm.CollapseStep(target);
        }

        return (_pm, clarity);
    }
}

// Dummy data
public static class DummyData
{
    public static IReadOnlyList<AssetMeasures> CreateUniverse()
    {
        var today = DateTime.Today;
        var spy = new LinkedList<StockMeasure>(Enumerable.Range(0, 10).Select(i => new StockMeasure
        {
            Time = today.AddDays(-9 + i),
            Price = 500 + i * 2.5,
            Volume = 70000000 + i * 5000000,
            Volatility = 0.12 + i * 0.005,
            Sentiment = 0.3 + i * 0.05
        }));

        var xlk = new LinkedList<StockMeasure>(Enumerable.Range(0, 10).Select(i => new StockMeasure
        {
            Time = today.AddDays(-9 + i),
            Price = 220 + i * 4.0,
            Volume = 25000000 + i * 3000000,
            Volatility = 0.18 + i * 0.01,
            Sentiment = 0.4 + i * 0.08
        }));

        var xle = new LinkedList<StockMeasure>(Enumerable.Range(0, 10).Select(i => new StockMeasure
        {
            Time = today.AddDays(-9 + i),
            Price = 90 + Math.Sin(i) * 3,
            Volume = 18000000,
            Volatility = 0.15,
            Sentiment = Math.Sin(i) * 0.6
        }));

        return new List<AssetMeasures>
        {
            new AssetMeasures { Symbol = "SPY", Measures = spy },
            new AssetMeasures { Symbol = "XLK", Measures = xlk },
            new AssetMeasures { Symbol = "XLE", Measures = xle }
        };
    }

    public static IReadOnlyList<AssetRegime> CreateDummyRegimes(IReadOnlyList<AssetMeasures> universe)
    {
        return universe.Select(am => new AssetRegime
        {
            Symbol = am.Symbol,
            Sector = am.Symbol == "SPY" ? "Broad" : am.Symbol == "XLK" ? "Technology" : "Energy",
            AlignmentWindow = 0.65 + (am.Symbol == "XLK" ? 0.15 : 0.0),
            DriftComplexity = 0.4,
            EmergentAttractor = 0.7,
            Volatility = am.Measures.Last.Value.Volatility,
            FluxSense = am.Measures.Last.Value.Sentiment
        }).ToList();
    }
}

// Main program
class Program
{
    static void Main()
    {
        var universe = DummyData.CreateUniverse();
        var regimes = DummyData.CreateDummyRegimes(universe);

        // Initial simple Env
        var initialLegs = new List<OptionLeg>
        {
            new OptionLeg { Underlying = "SPY", Sector = "Broad", IsLong = true, OptionType = "call", Strike = 505, DaysToExpiry = 30, Quantity = 10, Delta = 0.55 },
            new OptionLeg { Underlying = "XLK", Sector = "Technology", IsLong = true, OptionType = "call", Strike = 225, DaysToExpiry = 45, Quantity = 5, Delta = 0.6 },
            new OptionLeg { Underlying = "XLE", Sector = "Energy", IsLong = false, OptionType = "put", Strike = 88, DaysToExpiry = 21, Quantity = 8, Delta = -0.45 }
        };

        var initialSectors = new List<SectorExposure>
        {
            new SectorExposure { Sector = "Broad", Weight = 0.5, Beta = 1.0, CorrToSpy = 1.0 },
            new SectorExposure { Sector = "Technology", Weight = 0.3, Beta = 1.2, CorrToSpy = 0.85 },
            new SectorExposure { Sector = "Energy", Weight = 0.2, Beta = 0.9, CorrToSpy = 0.6 }
        };

        var initialRisk = new RiskProfile
        {
            GrossExposure = 1.2,
            NetExposure = 0.8,
            Convexity = 0.45,
            TailRisk = 0.12
        };

        var initialEnv = new Env(
            initialLegs, initialSectors, initialRisk, 0.1, "initial-balanced",
            0.7, 0.0, 0.8, 0.6);

        // Simple compute: tilt tech sector
        Func<Env, IReadOnlyList<Env>> computeFn = env =>
        {
            var mutated = env.With(
                sectorMix: env.SectorMix.Select(s => s.Sector == "Technology"
                    ? new SectorExposure { Sector = s.Sector, Weight = Math.Min(1.0, s.Weight + 0.05), Beta = s.Beta, CorrToSpy = s.CorrToSpy }
                    : s).ToList()
            );
            return new[] { mutated };
        };

        // Simple recombine: average weights
        Func<Env, Env, Env> recombineFn = (a, b) => a.With(
            sectorMix: a.SectorMix.Zip(b.SectorMix, (sa, sb) =>
                new SectorExposure { Sector = sa.Sector, Weight = (sa.Weight + sb.Weight) / 2, Beta = (sa.Beta + sb.Beta) / 2, CorrToSpy = (sa.CorrToSpy + sb.CorrToSpy) / 2 }
            ).ToList()
        );

        // Edge of criticality: initial + one mutated
        var edge = new HashSet<Env> { initialEnv, computeFn(initialEnv).First() };

        var pm = new ProtoMolecule(
            initialEnv,
            new HashSet<Env>(),
            0,
            edge,
            computeFn,
            recombineFn);

        var config = new ClarityConfig();
        var fusionWeights = new FusionWeights();
        var sectorWeights = new SectorWeights();
        sectorWeights.Weights["Broad"] = 0.5;
        sectorWeights.Weights["Technology"] = 0.3;
        sectorWeights.Weights["Energy"] = 0.2;

        var engine = new IntegrationEngine(pm, new Oracle(), new OracleScoring(), config, fusionWeights);

        Console.WriteLine("Simulation started (20 steps)...\n");

        for (int step = 0; step < 20; step++)
        {
            var (updatedPm, clarity) = engine.Step(universe, regimes, sectorWeights);

            Console.WriteLine(
                $"Step {step + 1,2}: {clarity.Decision,-6} | " +
                $"Truth: {clarity.TruthValue:F3} | Flux: {clarity.MarketTensionFlux:F3} | " +
                $"Confirmed: {clarity.ClarityConfirmed}");

            if (clarity.Decision == StrategyDecision.Act)
            {
                Console.WriteLine($"  → Collapsed → Anchors: {updatedPm.AnchorPoints.Count} | Capacity: {updatedPm.OptionCapacity}");
            }
        }

        Console.WriteLine("\nSimulation complete.");
    }
}
