using DesktopSurvivors.Items.Passives;
using DesktopSurvivors.Managers;
using DesktopSurvivors98.Shared.Items;

namespace ExampleMod;

public sealed class ExamplePassive : PassiveItem
{
    private float fallbackStat;

    internal static ItemIDs AssignedId;

    public override ItemIDs ItemID => AssignedId;

    public override int SpriteIndex => 0;

    public override string Title => "Example Core";

    public override string Description => "Increases attack power by 10% per level.";

    public override int BaseMaxLevel => 3;

    public override float Rarity => 1f;

    protected override float IncreaseAmount => 0.1f;

    protected override bool IsPercentIncrease => true;

    public override bool Obtained() => true;

    protected override ref float GetTargetStat()
    {
        var player = GameManager.Player;
        if (player is null)
            return ref fallbackStat;

        return ref player.PlayerStats.power;
    }
}
