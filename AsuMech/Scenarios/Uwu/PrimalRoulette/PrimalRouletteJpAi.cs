using System.Numerics;
using AsuMech.Core.Game.Ai;
using AsuMech.Core.SimObjects;
using AsuMech.Scenarios.Uwu;

namespace AsuMech.Scenarios.Uwu.PrimalRoulette;

public sealed class PrimalRouletteJpAi : IScenarioAi<PrimalRouletteState>
{
    public string Name => UwuJp.Name;
    public string Group => UwuJp.Group;

    private const float WickedWheelEdge = 10.5f;
    private const float InsideTheTornado = 3.5f;

    private static readonly Vector2 TanksBesideUltima = new(-4.3f, 3.5f);
    private static readonly Vector2 PartyBesideUltima = new(4f, 4.5f);
    private static readonly Vector2 TanksSouthOrb = new(-9.5f, 6.5f);
    private static readonly Vector2 PartySouthOrb = new(9.5f, 6.5f);
    private static readonly Vector2 TanksNorthOrb = new(-9.5f, -6.5f);
    private static readonly Vector2 PartyNorthOrb = new(9.5f, -6.5f);

    private PrimalRouletteState state = null!;

    public void Run(PrimalRouletteState stateParam, SimWorld world)
    {
        state = stateParam;
        var ai = new AiManager(world);

        ai.Move(0.5f, () => TanksAndParty(TanksBesideUltima, PartyBesideUltima));
        ai.Move(30.15f, () => TanksAndParty(TanksSouthOrb, PartySouthOrb));
        ai.Move(32.20f, () => TanksAndParty(TanksNorthOrb, PartyNorthOrb));
        ai.Move(35.30f, () => AiMove.All(UwuJp.Two));

        for (var segment = 0; segment < PrimalRouletteState.SegmentStarts.Length; segment++)
        {
            var start = PrimalRouletteState.SegmentStarts[segment];
            var anchor = JpAnchor(segment);
            switch (state.Order[segment])
            {
                case Primal.Titan: DodgeTripleWeights(ai, start, anchor); break;
                case Primal.Ifrit: BaitEruptionsThenSprintToTheIntercard(ai, start); break;
                default: OutOfTheWheelThenIntoTheTornado(ai, start, anchor); break;
            }
        }

        ai.Move(115.50f, () => AiMove.All(UwuJp.Two));
    }

    private Vector2 JpAnchor(int segment) =>
        segment > 0 && state.Order[segment - 1] == Primal.Ifrit ? UwuJp.Three : UwuJp.Two;

    private static IAiMove TanksAndParty(Vector2 tanks, Vector2 party) =>
        AiMove.Create(tanks, tanks, party, party, party, party, party, party).NaturalOrder();

    private static void DodgeTripleWeights(AiManager ai, float start, Vector2 anchor)
    {
        var other = Vector2.Lerp(UwuJp.Two, UwuJp.Three, 0.5f);
        ai.Move(start + 4.30f, () => AiMove.All(other), sprint: true);
        ai.Move(start + 7.30f, () => AiMove.All(anchor), sprint: true);
        ai.Move(start + 10.30f, () => AiMove.All(other), sprint: true);
        ai.Move(start + 16.50f, () => AiMove.All(UwuJp.Two));
    }

    private static void BaitEruptionsThenSprintToTheIntercard(AiManager ai, float start) =>
        ai.Move(start + 6.40f, () => AiMove.All(UwuJp.Three), sprint: true);

    private static void OutOfTheWheelThenIntoTheTornado(AiManager ai, float start, Vector2 anchor)
    {
        ai.Move(start + 1.00f, () => AiMove.All(PrimalRouletteState.TowardCentre(anchor, WickedWheelEdge)));
        ai.Move(start + 9.25f, () => AiMove.All(PrimalRouletteState.TowardCentre(anchor, InsideTheTornado)));
        ai.Move(start + 22.65f, () => AiMove.All(anchor == UwuJp.Three ? UwuJp.Three : UwuJp.Two), sprint: true);
    }
}
