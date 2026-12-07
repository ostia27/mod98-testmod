using Mod98;

namespace ExampleMod;

public sealed class ExampleDrop : ModItemDrop
{
    public override string ItemTitle => "Example Shard";

    public override string ItemDescription => "Heals 10 HP and grants 10 currency.";

    public override string Texture => "";

    protected override void OnAcquire()
    {
        Api.Heal(10f);
        Api.AddCurrency(10);
    }
}
