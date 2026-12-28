using System;
using System.Numerics;
using AsuMech.Core.Game;
using AsuMech.Core.Game.Party;

namespace AsuMech.Scenarios.Uwu;

// JP 新みんとっと markers: A north, B east, C south, D west on the inner ring, 1 at the centre,
// 2 on the north rim, 3 on the north-east rim. Radii follow the existing Standard layout.
internal static class UwuJp
{
    public const string Name = "JP · 新みんとっと";
    public const string Group = "JP";
    public const string NaGroup = "NA";

    public const float Inner = 6.7f;
    public const float Rim = 19f;
    public const float Arena = 17.5f;

    public static readonly Vector2 Centre = Vector2.Zero;
    public static readonly Vector2 A = new(0f, -Inner);
    public static readonly Vector2 B = new(Inner, 0f);
    public static readonly Vector2 C = new(0f, Inner);
    public static readonly Vector2 D = new(-Inner, 0f);
    public static readonly Vector2 Two = new(0f, -Rim);
    public static readonly Vector2 Three = new(Rim * 0.7071f, -Rim * 0.7071f);
    public static readonly Vector2 NorthRim = new(0f, -Arena);
    public static readonly Vector2 EastRim = new(Arena, 0f);
    public static readonly Vector2 SouthRim = new(0f, Arena);
    public static readonly Vector2 WestRim = new(-Arena, 0f);
    public static readonly Vector2 NorthEastRim = new(Arena * 0.7071f, -Arena * 0.7071f);
    public static readonly Vector2 SouthEastRim = new(Arena * 0.7071f, Arena * 0.7071f);
    public static readonly Vector2 SouthWestRim = new(-Arena * 0.7071f, Arena * 0.7071f);
    public static readonly Vector2 NorthWestRim = new(-Arena * 0.7071f, -Arena * 0.7071f);

    public static WaymarkLayout Waymarks => new("JP · 新みんとっと",
    [
        new(WaymarkSlot.A, new Vector3(0f, 0f, -Inner)),
        new(WaymarkSlot.B, new Vector3(Inner, 0f, 0f)),
        new(WaymarkSlot.C, new Vector3(0f, 0f, Inner)),
        new(WaymarkSlot.D, new Vector3(-Inner, 0f, 0f)),
        new(WaymarkSlot.One, Vector3.Zero),
        new(WaymarkSlot.Two, new Vector3(0f, 0f, -Rim)),
        new(WaymarkSlot.Three, new Vector3(Rim * 0.7071f, 0f, -Rim * 0.7071f)),
        new(WaymarkSlot.Four, new Vector3(-13f, 0f, -13f)),
    ]);

    public static Vector2 AtBearing(float degrees, float radius)
    {
        var rad = degrees * MathF.PI / 180f;
        return new Vector2(radius * MathF.Sin(rad), -radius * MathF.Cos(rad));
    }

    public static Vector2 Flat(Vector3 p) => new(p.X, p.Z);

    public static Vector2 Spread(int slot, float spread)
    {
        var angle = slot * MathF.PI / 4f;
        return new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * spread;
    }

    public static Vector2?[] Around(Vector2 centre, float spread = 0.6f)
    {
        var spots = new Vector2?[8];
        for (var slot = 0; slot < 8; slot++) spots[slot] = centre + Spread(slot, spread);
        return spots;
    }

    public static Vector2?[] Everyone(Vector2 spot) => Around(spot);

    public static bool IsSuicideWeightRole(PartyRole role) =>
        role is PartyRole.OffTank or PartyRole.MeleeDpsA or PartyRole.MeleeDpsB or PartyRole.PhysRangedDps;
}
