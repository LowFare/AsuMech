using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AsuMech.Core.Game;
using AsuMech.Core.Game.Party;
using static AsuMech.Core.Game.Party.PartyRole;
using static AsuMech.Scenarios.Ucob.UcobConstants;

namespace AsuMech.Scenarios.Ucob.P3Tenstrike;

public sealed class UcobP3TenstrikeJpAi : UcobP3TenstrikeAi, IUcobStrat
{
    public override string Name => UcobJp.StratName;
    public override string? Group => UcobJp.Group;
    public UcobMarkers Markers => UcobMarkers.Jp;

    // V spread, north to south.
    private static readonly Dictionary<PartyRole, Vector2> VSpots = new()
    {
        [RegenHealer] = new(-8f, -12f), [MainTank] = new(-10f, -4f),
        [OffTank] = new(-10f, 4f), [ShieldHealer] = new(-8f, 12f),
        [MeleeDpsA] = new(8f, -12f), [CasterDps] = new(10f, -4f),
        [PhysRangedDps] = new(10f, 4f), [MeleeDpsB] = new(8f, 12f),
    };

    private static readonly IReadOnlyList<Vector2> NeurolinksWestToEast = UcobMarkers.Jp.Place(Geometry.Neurolinks).OrderBy(n => n.X).ToList();
    private static readonly Vector2 SouthNeurolink = NeurolinksWestToEast.MaxBy(n => n.Y);
    private static readonly float[] EdgesWestRoundTheSouthToEast = [265f, 225f, 150f, 115f, 95f];
    private static readonly int[] EdgeCuttingIntoEachNeurolinkWestToEast = [0, 1, 4];
    private static readonly float[] AlongTheNorthWestToEast = [255f, 325f, 395f, 465f];

    protected override IReadOnlyList<Vector2> Neurolinks => NeurolinksWestToEast;
    protected override float[] EdgeBearings => EdgesWestRoundTheSouthToEast;
    protected override float EdgeRadius => 18.5f;
    protected override int[] EdgeCuttingIntoNeurolink => EdgeCuttingIntoEachNeurolinkWestToEast;
    protected override float[] ShakerBearings => AlongTheNorthWestToEast;
    protected override float ShakerArcStart => 240f;
    protected override float ShakerArcEnd => 480f;
    protected override float FirstShakerRadius => 18f;
    protected override float SecondShakerRadius => 11.5f;
    protected override Vector2 WaitingSpot => SouthNeurolink;

    protected override void AssignHatchesAndEdges()
    {
        hatchByNeurolink = HatchRolesInNeurolinkOrder(state.HatchTargets);
        waitingAtEdge = Enum.GetValues<PartyRole>().Except(state.HatchTargets).OrderBy(r => VSpots[r].X).ToList();
    }

    protected override Vector2?[] HomeSpots()
    {
        var spots = new Vector2?[8];
        foreach (var (role, spot) in VSpots) spots[(int)role] = spot;
        return spots;
    }

    protected override Vector2 OutBehind(Vector2 neurolink) => Vector2.Normalize(neurolink) * (neurolink.Length() + 10f);

    protected override float BearingToAssignFrom(PartyRole role) => BearingOf(VSpots[role]);

    // Roles in NeurolinksWestToEast order. One north-most takes a north link; two take the sides; three take all.
    private IReadOnlyList<PartyRole> HatchRolesInNeurolinkOrder(IReadOnlyList<PartyRole> marked)
    {
        var northToSouth = marked.OrderBy(r => VSpots[r].Y).ThenBy(r => VSpots[r].X).ToList();
        var west = NeurolinksWestToEast[0];
        var south = SouthNeurolink;
        var east = NeurolinksWestToEast.First(n => n != west && n != south);
        var assigned = new Dictionary<Vector2, PartyRole>();
        if (northToSouth.Count == 1) assigned[west] = northToSouth[0];
        else if (northToSouth.Count == 2)
        {
            assigned[west] = northToSouth[0];
            assigned[east] = northToSouth[1];
        }
        else
        {
            assigned[west] = northToSouth[0];
            assigned[east] = northToSouth[1];
            assigned[south] = northToSouth[2];
        }
        return NeurolinksWestToEast.Select(n => assigned[n]).ToList();
    }
}
