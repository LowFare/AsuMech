using System;
using System.Numerics;
using AsuMech.Core.Game.Ai;
using AsuMech.Core.Game.Party;
using AsuMech.Core.SimObjects;
using static AsuMech.Core.Game.Party.PartyRole;

namespace AsuMech.Scenarios.Ucob.P5Exaflares;

public sealed class UcobP5ExaflaresJpAi : IScenarioAi<UcobP5ExaflaresState>
{
    public string Name => UcobJp.StratName;
    public string Group => UcobJp.Group;

    private const float BossHitbox = 4.2f;
    private AiManager ai = null!;

    public void Run(UcobP5ExaflaresState state, SimWorld world)
    {
        ai = new AiManager(world);
        ai.Move(0f, Opening);
        new UcobExaflareDodge(state.Pattern, world, Move, Hold).Schedule();
    }

    private static IAiMove Opening()
    {
        var spots = new Vector2?[8];
        spots[(int)MainTank] = OnBoss(-8f);
        spots[(int)OffTank] = OnBoss(8f);
        float[] rest = [150f, 162f, 174f, 186f, 198f, 210f];
        PartyRole[] roles = [MeleeDpsA, CasterDps, PhysRangedDps, RegenHealer, ShieldHealer, MeleeDpsB];
        for (var i = 0; i < roles.Length; i++) spots[(int)roles[i]] = OnBoss(rest[i]);
        return AiMove.Create(spots).NaturalOrder();
    }

    private static Vector2 OnBoss(float bearing)
    {
        var radians = bearing * MathF.PI / 180f;
        return new Vector2(MathF.Sin(radians), -MathF.Cos(radians)) * BossHitbox;
    }

    private void Move(SimCharacter bot, Vector3 to, float at) => ai.MoveNow(bot, to, UcobExaflareDodge.DodgeSpeed, at);
    private void Hold(SimCharacter bot, Vector3 to, float at) => ai.MoveNow(bot, to, UcobExaflareDodge.DodgeSpeed, at);
}
