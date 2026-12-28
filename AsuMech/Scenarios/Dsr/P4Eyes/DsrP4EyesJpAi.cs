using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AsuMech.Core.Game.Ai;
using AsuMech.Core.Game.Party;
using AsuMech.Core.SimObjects;
using static AsuMech.Scenarios.Dsr.DsrConstants;

namespace AsuMech.Scenarios.Dsr.P4Eyes;

public sealed class DsrP4EyesJpAi : IScenarioAi<DsrP4EyesState>, IDsrStrat
{
    public string Name => DsrJp.Name;
    public string Group => DsrJp.Group;
    public DsrWaymarks Waymarks => DsrWaymarks.Jp;

    public enum Corner { NorthWest, SouthWest, SouthEast, NorthEast }

    private const float Step = 0.5f;
    private static readonly Vector2 AlphinaudStack = new(0f, 8.8f);
    private static readonly Vector2 Estinien = Vector2.Zero;
    private static readonly Vector2 BlueEye = new(-10f, 0f);
    private static readonly PartyRole[] YellowPoppers = [PartyRole.MeleeDpsA, PartyRole.MeleeDpsB, PartyRole.PhysRangedDps, PartyRole.CasterDps];
    private static readonly Corner[] GroupOneSnake = [Corner.NorthWest, Corner.SouthWest, Corner.SouthEast, Corner.NorthEast];
    private static readonly Corner[] GroupTwoSnake = [Corner.NorthEast, Corner.SouthEast, Corner.SouthWest, Corner.NorthWest];

    private static readonly Dictionary<PartyRole, Vector2> EyeSpread = new()
    {
        [PartyRole.MainTank] = BlueEye + new Vector2(-4.2f, -2.2f),
        [PartyRole.MeleeDpsA] = BlueEye + new Vector2(-4.2f, 2.2f),
        [PartyRole.MeleeDpsB] = BlueEye + new Vector2(-1.8f, 4.2f),
        [PartyRole.RegenHealer] = BlueEye + new Vector2(-1.8f, -4.2f),
        [PartyRole.OffTank] = new(6.5f, -2.3f),
        [PartyRole.ShieldHealer] = new(5f, 6.6f),
        [PartyRole.PhysRangedDps] = new(5f, -5.6f),
        [PartyRole.CasterDps] = new(6.5f, 2.3f),
    };

    private static readonly Dictionary<PartyRole, Vector2> GildedOrbSpot = new()
    {
        [PartyRole.MeleeDpsA] = new(-14.4f, -1f),
        [PartyRole.MeleeDpsB] = new(-14.4f, 1f),
        [PartyRole.PhysRangedDps] = new(14.4f, -1f),
        [PartyRole.CasterDps] = new(14.4f, 1f),
    };

    private static readonly Dictionary<PartyRole, PartyRole> PassPartner = new()
    {
        [PartyRole.MeleeDpsA] = PartyRole.MainTank,
        [PartyRole.MeleeDpsB] = PartyRole.RegenHealer,
        [PartyRole.PhysRangedDps] = PartyRole.OffTank,
        [PartyRole.CasterDps] = PartyRole.ShieldHealer,
    };

    private static readonly Dictionary<PartyRole, Vector2> AzureOrb = new()
    {
        [PartyRole.MainTank] = new(-10f, -7f),
        [PartyRole.RegenHealer] = new(-10f, 7f),
        [PartyRole.OffTank] = new(10f, -7f),
        [PartyRole.ShieldHealer] = new(10f, 7f),
    };

    private static readonly Dictionary<PartyRole, Corner> HomeCorner = new()
    {
        [PartyRole.MainTank] = Corner.NorthWest,
        [PartyRole.OffTank] = Corner.NorthEast,
        [PartyRole.RegenHealer] = Corner.SouthWest,
        [PartyRole.ShieldHealer] = Corner.SouthEast,
    };

    private static readonly Dictionary<PartyRole, Vector2> BlueEyeHuddle = new()
    {
        [PartyRole.MainTank] = new(-2.2f, -1.2f),
        [PartyRole.OffTank] = new(-1.2f, -1.2f),
        [PartyRole.MeleeDpsA] = new(-2.2f, 0f),
        [PartyRole.MeleeDpsB] = new(-1.2f, 0f),
        [PartyRole.RegenHealer] = new(-2.2f, 1.2f),
        [PartyRole.ShieldHealer] = new(-1.2f, 1.2f),
        [PartyRole.PhysRangedDps] = new(-3.2f, -0.6f),
        [PartyRole.CasterDps] = new(-3.2f, 0.6f),
    };

    private const float AzureWaitDistance = 3.1f;
    private const float AzurePopDistance = 2.6f;
    private const float PassOffset = 1f;

    private DsrP4EyesState state = null!;
    private SimWorld world = null!;
    private readonly Dictionary<PartyRole, Corner>[] swapPlans = [[], [], [], []];
    private readonly Dictionary<PartyRole, Corner> firstDiveCorners = [];

    public void Run(DsrP4EyesState stateParam, SimWorld worldParam)
    {
        state = stateParam;
        world = worldParam;
        foreach (var plan in swapPlans) plan.Clear();
        firstDiveCorners.Clear();
        var ai = new AiManager(world);

        ai.Move(0.3f, () => AiMove.Create(Stacked(AlphinaudStack)).NaturalOrder());
        ai.Move(18.0f, () => AiMove.Create(BlueGroupWestRedGroupEast()).NaturalOrder(), jitter: 0f);
        Every(ai, 35.5f, 40.5f, TradeWrongColoursOnEstinienThenPreposition);
        Every(ai, 41.2f, 45.4f, DpsHandRedToSupportsAfterGildedPop);
        Every(ai, 45.5f, 48.8f, SupportsPopAzureAfterThePass);
        Every(ai, 48.9f, 58.5f, SupportsToBoxCornersAfterAzurePop);
        for (var dive = 0; dive < DsrP4EyesState.Dives - 1; dive++)
        {
            var d = dive;
            world.Events.Add(DsrP4EyesScenario.DiveTimes[d] + 0.2f, () => PlanSwaps(d));
            Every(ai, DsrP4EyesScenario.DiveTimes[d] + 0.3f, DsrP4EyesScenario.DiveTimes[d] + 4.8f, () => SwapIntoDivedCorners(d));
        }
        world.Events.Add(DsrP4EyesScenario.DiveTimes[0] + 0.2f, RememberFirstDiveCorners);
    }

    private void Every(AiManager ai, float from, float to, Func<Vector2?[]> spots)
    {
        for (var t = from; t <= to + 0.001f; t += Step)
            ai.Move(t, Live(t, spots), jitter: 0f, sprint: true);
    }

    private Func<IAiMove> Live(float at, Func<Vector2?[]> spots) => () => state.LivePlan.Decide(at, () => AiMove.Create(spots()).NaturalOrder(), sprint: true);

    private static Vector2?[] BlueGroupWestRedGroupEast()
    {
        var spots = new Vector2?[8];
        foreach (var (role, spot) in EyeSpread) spots[(int)role] = spot;
        return spots;
    }

    private static bool WantsRed(PartyRole role) => YellowPoppers.Contains(role);

    private bool HasWrongColour(PartyRole role) => state.HoldsRed(role) != WantsRed(role);

    private Vector2?[] TradeWrongColoursOnEstinienThenPreposition()
    {
        var spots = new Vector2?[8];
        foreach (var role in Enum.GetValues<PartyRole>())
            spots[(int)role] = HasWrongColour(role) ? Estinien : WantsRed(role) ? GildedOrbSpot[role] : AzureWait(role);
        return spots;
    }

    private Vector2?[] DpsHandRedToSupportsAfterGildedPop()
    {
        var spots = new Vector2?[8];
        foreach (var (dps, support) in PassPartner)
        {
            if (!state.HoldsRed(dps)) spots[(int)dps] = BlueEyeHuddle[dps];
            else if (Popped(dps)) spots[(int)dps] = PassSpot(support);
            spots[(int)support] = PassSpot(support);
        }
        return spots;
    }

    private Vector2?[] SupportsPopAzureAfterThePass()
    {
        var spots = new Vector2?[8];
        foreach (var (dps, support) in PassPartner)
        {
            spots[(int)dps] = BlueEyeHuddle[dps];
            spots[(int)support] = !state.HoldsRed(support) ? PassSpot(support) : Popped(support) ? AzureWait(support) : AzurePop(support);
        }
        return spots;
    }

    private Vector2?[] SupportsToBoxCornersAfterAzurePop()
    {
        var spots = new Vector2?[8];
        foreach (var (dps, support) in PassPartner)
        {
            spots[(int)dps] = BlueEyeHuddle[dps];
            if (!state.HoldsRed(support)) spots[(int)support] = AzureWait(support);
            else spots[(int)support] = Popped(support) ? CornerSpot(HomeCorner[support]) : AzurePop(support);
        }
        return spots;
    }

    private bool Popped(PartyRole role) => world.Party.Get(role) is { } member && member.HasStatus(StatusId.FireResistanceDownII);

    private void RememberFirstDiveCorners()
    {
        foreach (var role in state.DiveTargets[0])
            if (world.Party.Get(role) is { } member)
                firstDiveCorners[role] = NearestCorner(member.Position);
    }

    private void PlanSwaps(int dive)
    {
        var plan = swapPlans[dive];
        plan.Clear();
        var dived = state.DiveTargets[dive]
            .Select(r => world.Party.Get(r))
            .Where(m => m != null)
            .Select(m => NearestCorner(m!.Position))
            .ToList();
        if (dived.Count == 0) return;
        var (groupOne, groupTwo) = SwappersFor(dive);
        if (groupOne is { } one) plan[one] = GroupOneSnake.First(dived.Contains);
        if (groupTwo is { } two && dived.Count > 1)
            plan[two] = GroupTwoSnake.First(c => dived.Contains(c) && !plan.ContainsValue(c));
    }

    private (PartyRole?, PartyRole?) SwappersFor(int dive)
    {
        switch (dive)
        {
            case 0: return (PartyRole.MeleeDpsA, PartyRole.MeleeDpsB);
            case 1: return (PartyRole.PhysRangedDps, PartyRole.CasterDps);
            default:
            {
                PartyRole[] priority = [PartyRole.MainTank, PartyRole.OffTank, PartyRole.ShieldHealer, PartyRole.RegenHealer];
                var firsts = firstDiveCorners.OrderBy(kv => Array.IndexOf(priority, kv.Key)).Select(kv => (PartyRole?)kv.Key).ToList();
                return (firsts.ElementAtOrDefault(0), firsts.ElementAtOrDefault(1));
            }
        }
    }

    private Vector2?[] SwapIntoDivedCorners(int dive)
    {
        var spots = new Vector2?[8];
        foreach (var (role, corner) in swapPlans[dive])
            spots[(int)role] = CornerSpot(corner);
        foreach (var role in state.DiveTargets[dive].Where(r => !state.HoldsRed(r)))
            spots[(int)role] = BlueEyeHuddle[role];
        return spots;
    }

    public static Vector2 CornerSpot(Corner corner) => corner switch
    {
        Corner.NorthWest => new Vector2(-15f, -5f),
        Corner.SouthWest => new Vector2(-15f, 5f),
        Corner.SouthEast => new Vector2(-5f, 5f),
        _ => new Vector2(-5f, -5f),
    };

    private Corner NearestCorner(Vector3 at) =>
        Enum.GetValues<Corner>().OrderBy(c => Vector2.Distance(CornerSpot(c), new Vector2(at.X, at.Z))).First();

    private static Vector2 TowardsCentreLine(Vector2 orb, float distance) => orb - new Vector2(0f, MathF.Sign(orb.Y) * distance);

    private static Vector2 AzureWait(PartyRole role) => TowardsCentreLine(AzureOrb[role], AzureWaitDistance);

    private static Vector2 AzurePop(PartyRole role) => TowardsCentreLine(AzureOrb[role], AzurePopDistance);

    private static Vector2 PassSpot(PartyRole support) => TowardsCentreLine(AzureOrb[support], 3.4f);

    private static Vector2?[] Stacked(Vector2 centre) =>
        Enumerable.Range(0, 8).Select(i => (Vector2?)(centre + new Vector2(0.5f * (i % 3 - 1), 0.5f * (i / 3 - 1)))).ToArray();
}
