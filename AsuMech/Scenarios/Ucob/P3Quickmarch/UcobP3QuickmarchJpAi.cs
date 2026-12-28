using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using AsuMech.Core.Game.Ai;
using AsuMech.Core.Game.Party;
using AsuMech.Core.SimObjects;
using static AsuMech.Core.Game.Party.PartyRole;
using Scenario = AsuMech.Scenarios.Ucob.P3Quickmarch.UcobP3QuickmarchScenario;
using State = AsuMech.Scenarios.Ucob.P3Quickmarch.UcobP3QuickmarchState;

namespace AsuMech.Scenarios.Ucob.P3Quickmarch;

public sealed class UcobP3QuickmarchJpAi : IScenarioAi<UcobP3QuickmarchState>, IUcobStrat
{
    public string Name => UcobJp.StratName;
    public string Group => UcobJp.Group;
    public UcobMarkers Markers => UcobMarkers.Jp;

    private static readonly PartyRole[] Roles = Enum.GetValues<PartyRole>();

    // Cross spread, north to south, dragons as 12 o'clock.
    private static readonly Dictionary<PartyRole, Vector2> CrossSpots = new()
    {
        [RegenHealer] = new(-16.5f, -10f), [MainTank] = new(-18.5f, -3.5f),
        [OffTank] = new(-18.5f, 3.5f), [ShieldHealer] = new(-16.5f, 10f),
        [MeleeDpsA] = new(16.5f, -10f), [CasterDps] = new(18.5f, -3.5f),
        [PhysRangedDps] = new(18.5f, 3.5f), [MeleeDpsB] = new(16.5f, 10f),
    };

    private static readonly Dictionary<PartyRole, Vector2> TwisterDodge = new()
    {
        [RegenHealer] = new(-16.5f, -14f), [MainTank] = new(-14.5f, -3.5f),
        [OffTank] = new(-14.5f, 3.5f), [ShieldHealer] = new(-16.5f, 14f),
        [MeleeDpsA] = new(16.5f, -14f), [CasterDps] = new(14.5f, -3.5f),
        [PhysRangedDps] = new(14.5f, 3.5f), [MeleeDpsB] = new(16.5f, 14f),
    };

    private const float MoveToCross = 10.8f;
    private const float StepOffTheTwisters = 16.5f;
    private const float RunInsideThePuddles = 19.85f;
    private const float TakeEarthShakersAndStack = 22.1f;
    private const float GatherBehindForFlareBreath = 29.6f;

    private State state = null!;

    public void Run(UcobP3QuickmarchState stateParam, SimWorld world)
    {
        state = stateParam;
        var ai = new AiManager(world);
        ai.Move(0.3f, () => Absolute(r => r == MainTank ? new Vector2(0f, -3f) : new Vector2(0f, 2.5f)), jitter: 0f);
        ai.Move(MoveToCross, () => FromTheDives(r => CrossSpots[r]), jitter: 0f, sprint: true);
        ai.Move(StepOffTheTwisters, () => FromTheDives(r => TwisterDodge[r]), jitter: 0f, sprint: true);
        ai.Move(RunInsideThePuddles, () => FromTheDives(r => Vector2.Normalize(CrossSpots[r]) * 5f), jitter: 0f, sprint: true);
        ai.Move(TakeEarthShakersAndStack, () => FromTheDives(EarthShakerOrStack), jitter: 0f, sprint: true);
        ai.Move(GatherBehindForFlareBreath, () => FromTheDives(FlareBreathSpot), jitter: 0f, sprint: true);
    }

    private Vector2 EarthShakerOrStack(PartyRole role) => role switch
    {
        MainTank => new(-7f, 0f),
        OffTank => new(0f, 7f),
        RegenHealer => UcobJp.Polar(-20f, 15f),
        ShieldHealer => UcobJp.Polar(-90f, 15f),
        _ when role == MeleeDpsB && role == state.EarthShakerDps => UcobJp.Polar(160f, 15f),
        _ when role == state.EarthShakerDps => UcobJp.Polar(90f, 14f),
        _ => UcobJp.Polar(90f, 8f),
    };

    private static Vector2 FlareBreathSpot(PartyRole role) => role switch
    {
        MainTank => new(0f, 4.5f),
        OffTank => new(2.5f, -3f),
        _ => new(0f, -5f),
    };

    private static IAiMove Absolute(Func<PartyRole, Vector2> spot)
    {
        var coords = new Vector2?[Roles.Length];
        foreach (var role in Roles) coords[(int)role] = spot(role);
        return AiMove.Create(coords).NaturalOrder();
    }

    private IAiMove FromTheDives(Func<PartyRole, Vector2> spot)
    {
        var coords = new Vector2?[Roles.Length];
        foreach (var role in Roles) coords[(int)role] = TurnToTheDives(spot(role));
        return AiMove.Create(coords).NaturalOrder();
    }

    private Vector2 TurnToTheDives(Vector2 clockwiseAndNorth)
    {
        var theta = state.DiveFrom.RadiansFromNorth;
        var towardTheDives = new Vector2(MathF.Sin(theta), -MathF.Cos(theta));
        var clockwise = new Vector2(MathF.Cos(theta), MathF.Sin(theta));
        return clockwise * clockwiseAndNorth.X + towardTheDives * clockwiseAndNorth.Y;
    }
}
