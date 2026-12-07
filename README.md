# mod98-testmod

Minimal starter example mod for [Desktop Survivors 98](https://store.steampowered.com/app/3339780/Desktop_Survivors_98/) using [Mod98](https://github.com/ostia27/mod98). Pure C#, no external PNG or WAV assets.

## What it shows

- `ExamplePlugin`: plugin entry point, `Config.Bind`, registering content, and subscribing to `Api.Events` (`RunStarted`, `RoomCleared`, `BeforeEnemyDamaged`).
- `ExampleWeapon` / `ExampleProjectile`: custom homing weapon and projectile using built-in sprites (`SpriteID.Spr_Weapon_Cursor`) and `Api.ReserveItemId()`.
- `ExamplePassive`: custom stat passive (`PassiveItem`) paired with `ExampleWeapon` for an evolution via `Api.RegisterEvolution`.
- `ExampleDrop`: custom pickup (`ModItemDrop`) with vanilla sprite fallback and an enemy loot drop via `Api.RegisterEnemyDrop`.

For custom PNG icons, sprite sheets, sounds, and cursors, see the [Mod98 docs](https://ostia27.github.io/mod98-docs/).

## Build and install

Requires [Desktop Survivors 98](https://store.steampowered.com/app/3339780/Desktop_Survivors_98/) with [Mod98 0.10.0](https://github.com/ostia27/mod98/releases/tag/v0.10.0).

```bash
dotnet build src/ExampleMod/ExampleMod.csproj -c Release
```

`GameDir` defaults to `C:\Program Files (x86)\Steam\steamapps\common\Desktop Survivors 98`; override it with `-p:GameDir=...` or `DS98_GAME_DIR`.

Copy `src/ExampleMod/bin/Release/net6.0/ExampleMod.dll` into `<game>/BepInEx/plugins/`.
