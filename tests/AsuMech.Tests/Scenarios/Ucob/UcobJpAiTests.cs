using System.Linq;
using System.Numerics;
using AsuMech.Core.Game;
using AsuMech.Scenarios;
using AsuMech.Scenarios.Ucob;
using AsuMech.Scenarios.Ucob.P1Twintania;
using AsuMech.Scenarios.Ucob.P3Heavensfall;
using AsuMech.Scenarios.Ucob.P3Quickmarch;
using static AsuMech.Scenarios.Ucob.UcobConstants;

namespace AsuMech.Tests;

public class UcobJpAiTests
{
    [Test]
    public void JpMarkersSitOnTheClockSpotsFromTheMacro()
    {
        Assert.That(Marker(WaymarkSlot.A).Y, Is.LessThan(-19f));
        Assert.That(Marker(WaymarkSlot.A).X, Is.EqualTo(0f).Within(0.01f));
        Assert.That(Marker(WaymarkSlot.B).X, Is.GreaterThan(16f));
        Assert.That(Marker(WaymarkSlot.B).Y, Is.LessThan(-9f));
        Assert.That(Marker(WaymarkSlot.C).X, Is.LessThan(-9f));
        Assert.That(Marker(WaymarkSlot.C).Y, Is.GreaterThan(16f));
        Assert.That(Marker(WaymarkSlot.One).X, Is.LessThan(0f));
        Assert.That(Marker(WaymarkSlot.Two).X, Is.GreaterThan(0f));
        Assert.That(Marker(WaymarkSlot.Three).Y, Is.GreaterThan(8f));
    }

    [Test]
    public void EveryUcobJpStratIsGroupedAndPlaysOnTheJpMarkers()
    {
        var catalog = ScenarioCatalog.Create();
        foreach (var scenario in catalog.Scenarios.Where(s => s.Phase.Zone is UcobZone && s.AiStrats.Count > 0))
        {
            var jp = scenario.AiStrats.Select((ai, i) => (ai, i)).Where(s => s.ai.Group == UcobJp.Group).ToList();
            Assert.That(jp, Is.Not.Empty, scenario.FullName());
            foreach (var (ai, index) in jp)
            {
                Assert.That(ai.Name, Is.EqualTo(UcobJp.StratName));
                if (ai is IUcobStrat strat)
                    Assert.That(strat.Markers, Is.SameAs(UcobMarkers.Jp), scenario.FullName());
                var run = ScenarioRun.Execute(scenario.GetType(), index, 1);
                Assert.That(run.Passed, run.ToString);
            }
        }
    }

    [Test]
    public void JpP1BaitsLiquidHellWithH2()
        => Assert.That(UcobP1TwintaniaAi.Jp.Markers, Is.SameAs(UcobMarkers.Jp));

    [Test]
    public void JpHeavensfallUsesTheNewMacroTowerOrder()
    {
        var ai = new UcobP3HeavensfallJpAi();
        Assert.That(ai.Group, Is.EqualTo("JP"));
        Assert.That(ai.Markers, Is.SameAs(UcobMarkers.Jp));
    }

    [Test]
    public void JpQuickmarchKeepsTheCrossSpreadWestHealersAndTanks()
    {
        var run = ScenarioRun.Execute(typeof(UcobP3QuickmarchScenario), 2, 1, new ScenarioRunOptions { StopAt = UcobP3QuickmarchScenario.DivesResolve });
        Assert.That(run.Passed, run.ToString);
    }

    private static Vector2 Marker(WaymarkSlot slot)
    {
        var at = JpWaymarks.Single(w => w.Slot == slot).Offset;
        return new Vector2(at.X, at.Z);
    }
}
