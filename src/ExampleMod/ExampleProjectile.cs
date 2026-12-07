using System;
using System.Collections.Generic;
using DesktopSurvivors.Behaviors;
using DesktopSurvivors.Behaviors.Enemies;
using DesktopSurvivors.Behaviors.Graphics;
using DesktopSurvivors.Behaviors.Projectile;
using DesktopSurvivors.Core;
using DesktopSurvivors.Managers;
using Microsoft.Xna.Framework;

namespace ExampleMod;

public sealed class ExampleProjectile : Projectile
{
    private const int SpriteCell = 36;
    private const float TurnRate = 0.1f;

    protected override GameBehavior CreateProjectileSprite()
    {
        var sprite = new AnimatedSprite(GameObject, SpriteID.Spr_Weapon_Cursor)
        {
            RenderLayer = ProjectileRenderLayer,
            Origin = new Vector2(SpriteCell / 2f, SpriteCell / 2f),
        };

        sprite.AddFrame(0, 0, SpriteCell, SpriteCell);
        return sprite;
    }

    protected override void UpdateProjectile()
    {
        List<Enemy> closest = EnemyManager.Instance.GetClosestEnemies(GameObject.Position, 1);
        if (closest is { Count: > 0 } && closest[0] is not null)
        {
            Vector2 desired = closest[0].GameObject.Position - GameObject.Position;
            if (desired.LengthSquared() > 0.01f)
            {
                desired.Normalize();
                direction = Vector2.Lerp(direction, desired, TurnRate);
                if (direction.LengthSquared() > 0.01f)
                {
                    direction.Normalize();
                    GameObject.Rotation = MathF.Atan2(direction.Y, direction.X) + MathF.PI / 2f;
                }
            }
        }

        GameObject.Position += direction * owner.WeaponStats.GetSpeed() * TimeManager.ScaledDeltaTime;
    }
}
