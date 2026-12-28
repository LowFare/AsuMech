using AsuMech.Core.Game.Party;

namespace AsuMech.Scenarios.Ucob.P3GrandOctet;

public sealed class UcobP3GrandOctetJpAi() : UcobP3GrandOctetAi(tankLimitBreak: true), IUcobStrat
{
    public override string Name => UcobJp.StratName;
    public override string? Group => UcobJp.Group;
    public UcobMarkers Markers => UcobMarkers.Jp;

    protected override PartyRole LimitBreakTank => state.TwintaniaTarget == PartyRole.MainTank ? PartyRole.OffTank : PartyRole.MainTank;
}
