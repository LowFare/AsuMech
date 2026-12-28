using System.Numerics;
using static AsuMech.Core.Game.Party.PartyRole;

namespace AsuMech.Scenarios.Ucob.P5GoldenBahamut;

public sealed class UcobP5GoldenBahamutJpAi : UcobP5GoldenBahamutAi, IUcobStrat
{
    public override string Name => UcobJp.StratName;
    public override string? Group => UcobJp.Group;
    public UcobMarkers Markers => UcobMarkers.Jp;

    protected override Vector2 AkhMornTankSpot(int akhMorn) => new(0f, -3f);
    protected override Vector2 AkhMornPartySpot(int akhMorn) => new(0f, 4f);
}
