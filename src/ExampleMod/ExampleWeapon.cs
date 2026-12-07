using System;
using System.Collections.Generic;
using DesktopSurvivors.Behaviors.Enemies;
using DesktopSurvivors.Behaviors.Weapons;
using DesktopSurvivors.Managers;
using DesktopSurvivors98.Shared.Items;
using Microsoft.Xna.Framework;
using Mod98;

namespace ExampleMod;

public sealed class ExampleWeapon : Weapon
{
    private const float Spread = MathF.PI / 16f;

    internal static ItemIDs AssignedId;

    public ExampleWeapon() : base(new WeaponStats
    {
        BaseMaxLevel = 5,
        BaseDamage = 5f,
        Speed = 560f,
        Cooldown = 1.8f,
        Area = 1f,
        Amount = 2f,
        Pierce = 1,
        Knockback = 30f,
        CritChance = 0.05f,
        CritMulti = 2f,
    })
    {
    }

    public override ItemIDs ItemID => AssignedId;

    public override int SpriteIndex => 0;

    public override string Title => "Example Bolt";

    public override string BaseDescription => "Fires homing bolts at the nearest enemy.";

    public override string EvolvedTitle => "Example Barrage";

    public override string EvolvedDescription => "Fires a wide volley of homing bolts.";

    public override float Rarity => 1f;

    public override EvolutionRequirement[] EvolutionRequirements => new[]
    {
        Api.RequirePassive<ExamplePassive>(),
    };

    public override bool Obtained() => true;

    public override void LevelUp()
    {
        base.LevelUp();
        WeaponStats.BaseDamage += 1.5f;
        if (Level % 2 == 0)
            WeaponStats.Amount += 1f;
    }

    public override void Evolve()
    {
        base.Evolve();
        WeaponStats.BaseDamage += 4f;
        WeaponStats.Amount += 2f;
        WeaponStats.Pierce += 2;
    }

    public override void UseWeapon()
    {
        List<Enemy> closest = EnemyManager.Instance.GetClosestEnemies(GameObject.Position, 1);
        if (closest is null || closest.Count == 0 || closest[0] is null)
            return;

        Vector2 toTarget = closest[0].GameObject.Position - GameObject.Position;
        float center = MathF.Atan2(toTarget.Y, toTarget.X);
        int count = Math.Max(1, (int)MathF.Round(WeaponStats.GetAmount()));

        for (int i = 0; i < count; i++)
        {
            ExampleProjectile projectile = GetOrCreateProjectile<ExampleProjectile>();
            float angle = center + Spread * (i - (count - 1) / 2f);
            projectile.owner = this;
            projectile.SetDirection(new Vector2(MathF.Cos(angle), MathF.Sin(angle)), rotate: true);
        }
    }
}
