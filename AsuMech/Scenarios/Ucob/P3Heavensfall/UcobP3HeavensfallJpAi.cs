using AsuMech.Core.Game.Party;
using static AsuMech.Core.Game.Party.PartyRole;

namespace AsuMech.Scenarios.Ucob.P3Heavensfall;

public sealed class UcobP3HeavensfallJpAi : UcobP3HeavensfallAi, IUcobStrat
{
    public override string Name => UcobJp.StratName;
    public override string? Group => UcobJp.Group;
    public UcobMarkers Markers => UcobMarkers.Jp;

    private static readonly PartyRole[] ClockwiseFromNael = [RegenHealer, MeleeDpsB, MeleeDpsA, CasterDps];
    private static readonly PartyRole[] CounterClockwiseFromNael = [ShieldHealer, MainTank, OffTank, PhysRangedDps];

    protected override PartyRole[] ClockwiseTowersFromNael => ClockwiseFromNael;
    protected override PartyRole[] CounterClockwiseTowersFromNael => CounterClockwiseFromNael;

    // Two opposite Nael, two facing her, two west and two east of the spawn line.
    protected override float DiveSpreadBearing(PartyRole role) => role switch
    {
        RegenHealer => state.NaelBearing + 180f - 12f,
        ShieldHealer => state.NaelBearing + 180f + 12f,
        MainTank => state.NaelBearing - 12f,
        OffTank => state.NaelBearing + 12f,
        MeleeDpsA => MiddleBossBearing - 90f,
        CasterDps => MiddleBossBearing - 70f,
        PhysRangedDps => MiddleBossBearing + 70f,
        _ => MiddleBossBearing + 90f,
    };
}
