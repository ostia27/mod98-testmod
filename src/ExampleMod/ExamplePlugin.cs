using BepInEx;
using BepInEx.Configuration;
using BepInEx.NET.Common;
using DesktopSurvivors98.Shared.Items;
using Mod98;

namespace ExampleMod;

[BepInPlugin(Guid, "Example Mod", "1.0.0")]
[BepInDependency("mod98", "~0.10.0")]
public sealed class ExamplePlugin : BasePlugin
{
    public const string Guid = "example.mod98";

    public override void Load()
    {
        ConfigEntry<float> damageMultiplier = Config.Bind(
            "Balance",
            "DamageMultiplier",
            1.0f,
            "Multiplier applied to all player damage via BeforeEnemyDamaged.");

        ConfigEntry<float> dropChance = Config.Bind(
            "Drops",
            "ExampleDropChance",
            0.05f,
            "Chance (0..1) for enemies to drop an Example Shard.");

        ExampleWeapon.AssignedId = (ItemIDs)Api.ReserveItemId();
        ExamplePassive.AssignedId = (ItemIDs)Api.ReserveItemId();

        Api.RegisterWeapon<ExampleWeapon>();
        Api.RegisterPassive<ExamplePassive>();
        Api.RegisterEvolution<ExampleWeapon, ExamplePassive>();
        Api.RegisterItemDrop<ExampleDrop>();

        if (dropChance.Value > 0f)
            Api.RegisterEnemyDrop<ExampleDrop>(dropChance.Value);

        Api.Events.RunStarted += (zone, mode) =>
            Log.LogInfo($"Run started in {zone} ({mode})");

        Api.Events.RoomCleared += room =>
            Log.LogInfo($"Cleared room: {room.roomType}");

        if (damageMultiplier.Value != 1.0f)
            Api.Events.BeforeEnemyDamaged += ctx => ctx.Damage *= damageMultiplier.Value;

        Log.LogInfo("Example Mod 1.0.0 loaded");
    }
}
