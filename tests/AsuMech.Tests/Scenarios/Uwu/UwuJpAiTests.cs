using AsuMech.Core.Game;
using AsuMech.Scenarios;
using AsuMech.Scenarios.Uwu;
using AsuMech.Scenarios.Uwu.P1Garuda;
using AsuMech.Scenarios.Uwu.P2Ifrit;
using AsuMech.Scenarios.Uwu.P3Titan;
using AsuMech.Scenarios.Uwu.PrimalRoulette;
using AsuMech.Scenarios.Uwu.UltimateAnnihilation;
using AsuMech.Scenarios.Uwu.UltimatePredation;
using AsuMech.Scenarios.Uwu.UltimateSuppression;

namespace AsuMech.Tests;

public class UwuJpAiTests
{
    private static readonly Type[] UwuScenarios =
    [
        typeof(UwuP1GarudaScenario),
        typeof(UwuP2IfritScenario),
        typeof(UwuP3TitanScenario),
        typeof(UwuP3TitanGaolsScenario),
        typeof(UltimatePredationScenario),
        typeof(UltimateAnnihilationScenario),
        typeof(UltimateSuppressionScenario),
        typeof(PrimalRouletteScenario),
    ];

    [Test]
    public void EveryUwuScenarioOffersTheJapaneseStratInTheJpGroup()
    {
        Assert.Multiple(() =>
        {
            foreach (var type in UwuScenarios)
            {
                var scenario = ScenarioCatalog.Create().Scenarios.Single(s => s.GetType() == type);
                Assert.That(scenario.AiStrats.Select(ai => (ai.Name, ai.Group)),
                    Does.Contain((UwuJp.Name, UwuJp.Group)), type.Name);
                Assert.That(scenario.AiStrats[0].Group, Is.EqualTo(UwuJp.NaGroup), type.Name);
            }
        });
    }

    [Test]
    public void JpWaymarksPutOneAtTheCentreAndThreeOnTheNorthEastRim()
    {
        var jp = UwuZone.Instance.WaymarkPresets.Single(p => p.Name == UwuJp.Waymarks.Name);
        Assert.That(jp.Markers.Single(m => m.Slot == WaymarkSlot.One).Offset, Is.EqualTo(System.Numerics.Vector3.Zero));
        Assert.That(jp.Markers.Single(m => m.Slot == WaymarkSlot.A).Offset.Z, Is.LessThan(0f));
        Assert.That(jp.Markers.Single(m => m.Slot == WaymarkSlot.Three).Offset.X, Is.GreaterThan(0f));
        Assert.That(jp.Markers.Single(m => m.Slot == WaymarkSlot.Three).Offset.Z, Is.LessThan(0f));
    }

    [TestCaseSource(nameof(UwuScenarios))]
    public void JapaneseStratClearsWithNoDeaths(Type scenarioType)
    {
        var scenario = ScenarioCatalog.Create().Scenarios.Single(s => s.GetType() == scenarioType);
        var strat = scenario.AiStrats.Select((ai, index) => (ai, index)).Single(s => s.ai.Name == UwuJp.Name).index;
        var run = ScenarioRun.Execute(scenarioType, strat, 20261228);
        Assert.That(run.Passed, Is.True, run.ToString);
    }
}
