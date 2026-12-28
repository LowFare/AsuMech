using System;
using System.Collections.Generic;
using System.Numerics;
using AsuMech.Core.Game;
using AsuMech.Core.Game.Party;
using static AsuMech.Core.Game.Party.PartyRole;

namespace AsuMech.Scenarios.Ucob;

// JP 新みんとっと H3 seats on AsuMech's eight jobs: the second melee slot plays H3.
// D1 melee, D2 caster, D3 ranged. Mechanic rolls still use the sim's 2-healer / 4-DPS pools.
public static class UcobJp
{
    public const string Group = "JP";
    public const string StratName = "JP · 新みんとっと";

    public const PartyRole Mt = MainTank;
    public const PartyRole St = OffTank;
    public const PartyRole H1 = RegenHealer;
    public const PartyRole H2 = ShieldHealer;
    public const PartyRole H3 = MeleeDpsB;
    public const PartyRole D1 = MeleeDpsA;
    public const PartyRole D2 = CasterDps;
    public const PartyRole D3 = PhysRangedDps;

    public static readonly PartyRole[] All = [Mt, St, H1, H2, H3, D1, D2, D3];
    public static readonly PartyRole[] Healers = [H1, H2, H3];
    public static readonly PartyRole[] Dps = [D1, D2, D3];
    public static readonly PartyRole[] Tanks = [Mt, St];
    public static readonly PartyRole[] ThunderDumpOrder = [Mt, St, H1, H2, H3, D1, D2, D3];
    public static readonly PartyRole[] HealerTowerOrder = [H1, H2, H3];

    public static Vector2 Marker(WaymarkSlot slot)
    {
        var at = System.Linq.Enumerable.First(UcobConstants.JpWaymarks, w => w.Slot == slot).Offset;
        return new Vector2(at.X, at.Z);
    }

    public static Vector2 Polar(float degreesFromNorth, float radius)
    {
        var radians = degreesFromNorth * MathF.PI / 180f;
        return new Vector2(MathF.Sin(radians), -MathF.Cos(radians)) * radius;
    }

    public static Vector2 Flat(Vector3 at) => new(at.X, at.Z);

    public static Vector2?[] Spots(Func<PartyRole, Vector2> spot)
    {
        var coords = new Vector2?[8];
        foreach (var role in Enum.GetValues<PartyRole>()) coords[(int)role] = spot(role);
        return coords;
    }

    public static Vector2?[] Cluster(Vector2 centre, IEnumerable<PartyRole> roles)
    {
        var spots = new Vector2?[8];
        var i = 0;
        foreach (var role in roles)
        {
            spots[(int)role] = centre + new Vector2(0.5f * (i % 3 - 1), 0.5f * (i / 3 - 1));
            i++;
        }
        return spots;
    }
}
