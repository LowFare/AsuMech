using System.Linq;
using AsuMech.Scenarios.Dsr;
using AsuMech.Scenarios.Dsr.P1Knights;
using AsuMech.Scenarios.Dsr.P2Thordan;
using AsuMech.Scenarios.Dsr.P3Nidhogg;
using AsuMech.Scenarios.Dsr.P4Eyes;
using AsuMech.Scenarios.Dsr.P5Death;
using AsuMech.Scenarios.Dsr.P5Wrath;
using AsuMech.Scenarios.Dsr.P6DoubleDragons;
using AsuMech.Scenarios.Dsr.P7DragonKing;
using AsuMech.Core.Game;

namespace AsuMech.Tests;

public class DsrJpAiTests
{
    private static readonly AsuMech.Scenarios.IScenario[] Phases =
    [
        new DsrP1KnightsScenario(), new DsrP2ThordanScenario(), new DsrP3NidhoggScenario(),
        new DsrP4EyesScenario(), new DsrP5WrathScenario(), new DsrP5DeathScenario(),
        new DsrP6DoubleDragonsScenario(), new DsrP6CauterizeScenario(), new DsrP7DragonKingScenario(),
    ];

    [Test]
    public void EveryDsrPhaseOffersTheJpStratInTheJpGroup()
    {
        foreach (var phase in Phases)
        {
            var jp = phase.AiStrats.Select((ai, index) => (ai, index)).Single(p => p.ai.Group == DsrJp.Group);
            Assert.That(jp.ai.Name, Is.EqualTo(DsrJp.Name), phase.Name);
            Assert.That(DsrWaymarks.Of(phase.AiStrats, jp.index), Is.SameAs(DsrWaymarks.Jp), phase.Name);
        }
    }

    [Test]
    public void JpArenaWaymarksSitOnTheWallCardinalsAndIntercardinals()
    {
        Assert.That(DsrConstants.JpWaymarks.Single(w => w.Slot == WaymarkSlot.A).Offset.Z, Is.LessThan(-19f));
        Assert.That(DsrConstants.JpWaymarks.Single(w => w.Slot == WaymarkSlot.B).Offset.X, Is.GreaterThan(19f));
        Assert.That(DsrConstants.JpWaymarks.Single(w => w.Slot == WaymarkSlot.C).Offset.Z, Is.GreaterThan(19f));
        Assert.That(DsrConstants.JpWaymarks.Single(w => w.Slot == WaymarkSlot.D).Offset.X, Is.LessThan(-19f));
        Assert.That(DsrConstants.JpWaymarks.Single(w => w.Slot == WaymarkSlot.One).Offset.X, Is.GreaterThan(0f));
        Assert.That(DsrConstants.JpWaymarks.Single(w => w.Slot == WaymarkSlot.Four).Offset.X, Is.LessThan(0f));
    }

    [Test]
    public void JpP7FirstMornAfahTowersAreHealerWestMainTankSouthHealerEast()
    {
        var jp = new DsrP7DragonKingScenario().AiStrats.Select((ai, index) => (ai, index)).Single(p => p.ai.Group == DsrJp.Group).index;
        var seen = false;
        var run = ScenarioRun.Execute(typeof(DsrP7DragonKingScenario), jp, 1, new ScenarioRunOptions
        {
            Probe = p =>
            {
                if (!p.Crossed(DsrP7DragonKingScenario.MornAfahsEdgeFirstTowers - 0.15f)) return;
                seen = true;
                Assert.That(p.Member(AsuMech.Core.Game.Party.PartyRole.RegenHealer)!.Position.X, Is.LessThan(-3f));
                Assert.That(p.Member(AsuMech.Core.Game.Party.PartyRole.MainTank)!.Position.Z, Is.GreaterThan(3f));
                Assert.That(p.Member(AsuMech.Core.Game.Party.PartyRole.ShieldHealer)!.Position.X, Is.GreaterThan(3f));
            },
        });
        Assert.That(run.Passed, run.ToString());
        Assert.That(seen, Is.True);
    }

    [Test]
    public void JpP1WaymarksPutAAndOneAndTwoOnTheWest()
    {
        Assert.That(DsrConstants.JpP1Waymarks.Single(w => w.Slot == WaymarkSlot.A).Offset.X, Is.LessThan(0f));
        Assert.That(DsrConstants.JpP1Waymarks.Single(w => w.Slot == WaymarkSlot.One).Offset.X, Is.LessThan(0f));
        Assert.That(DsrConstants.JpP1Waymarks.Single(w => w.Slot == WaymarkSlot.Two).Offset.X, Is.LessThan(0f));
        Assert.That(DsrConstants.JpP1Waymarks.Single(w => w.Slot == WaymarkSlot.C).Offset.X, Is.GreaterThan(0f));
        Assert.That(DsrConstants.JpP1Waymarks.Single(w => w.Slot == WaymarkSlot.A).Offset.Z,
            Is.LessThan(DsrConstants.JpP1Waymarks.Single(w => w.Slot == WaymarkSlot.Two).Offset.Z));
    }
}
