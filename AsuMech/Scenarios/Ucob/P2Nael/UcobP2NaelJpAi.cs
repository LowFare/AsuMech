using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AsuMech.Core.Game;
using AsuMech.Core.Game.Party;

namespace AsuMech.Scenarios.Ucob.P2Nael;

public sealed class UcobP2NaelJpAi : UcobP2NaelTuuflessAi
{
    public override string Name => UcobJp.StratName;
    public override string? Group => UcobJp.Group;
    public override UcobMarkers Markers => UcobMarkers.Jp;

    protected override Vector2 FirstThunderEar(Vector2 naelAt, Vector2 inward, IReadOnlyList<PartyRole> holders, int holder)
    {
        var ordered = holders.OrderBy(r => System.Array.IndexOf(UcobJp.ThunderDumpOrder, r)).ToList();
        var goesLeft = ordered[0] == holders[holder];
        return naelAt + Rotate(inward, goesLeft ? 118f : -118f) * 5.2f;
    }
}
