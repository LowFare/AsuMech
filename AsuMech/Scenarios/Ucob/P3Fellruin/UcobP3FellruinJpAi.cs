namespace AsuMech.Scenarios.Ucob.P3Fellruin;

public sealed class UcobP3FellruinJpAi() : UcobP3FellruinAi(tuufless: true)
{
    public override string Name => UcobJp.StratName;
    public override string Group => UcobJp.Group;
    public override UcobMarkers Markers => UcobMarkers.Jp;
}
