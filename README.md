# mod98-testmod

Barebones example mod for [Mod98](https://github.com/ostia27/mod98) in pure C#, no custom sprites or audio needed.

It adds a homing weapon (`ExampleWeapon` / `ExampleProjectile`), a passive + evolution (`ExamplePassive`), a custom drop (`ExampleDrop`), and basic config/event hooks in `ExamplePlugin`.

Make sure you have [Mod98](https://github.com/ostia27/mod98/releases) installed, then build:

```bash
dotnet build src/ExampleMod/ExampleMod.csproj -c Release
```

Copy `src/ExampleMod/bin/Release/net6.0/ExampleMod.dll` to `BepInEx/plugins/`. Pass `-p:GameDir=...` (or set `DS98_GAME_DIR`) if your Steam install is somewhere else.
