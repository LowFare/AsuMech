namespace AsuMech.Scenarios.Ucob.P4Adds;

public sealed class UcobP4AddsJpAi : UcobP4AddsTuuflessAi
{
    public override string Name => UcobJp.StratName;
    public override string Group => UcobJp.Group;
    public override UcobMarkers Markers => UcobMarkers.Jp;
}
