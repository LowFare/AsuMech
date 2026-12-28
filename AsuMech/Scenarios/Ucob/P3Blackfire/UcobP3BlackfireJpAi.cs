namespace AsuMech.Scenarios.Ucob.P3Blackfire;

public sealed class UcobP3BlackfireJpAi() : UcobP3BlackfireAi(tuufless: true)
{
    public override string Name => UcobJp.StratName;
    public override string Group => UcobJp.Group;
    public override UcobMarkers Markers => UcobMarkers.Jp;
}
