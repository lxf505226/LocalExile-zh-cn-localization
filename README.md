# LocalExile Simplified Chinese Localization

Community source repository for the optional `zh-cn-localization` client pack for LocalExile and the Path of Exile 3.29.3d client. This is not an official LocalExile repository.

The pack is referenced from the upstream design question [LocalExile-ClientExtender#112](https://github.com/LocalExile/LocalExile-ClientExtender/issues/112), which asks how early-boot locale payloads should be declared and deployed.

## Translation source

- 翻译词缀来源：台湾流亡黯道官网。

## Repository layout

- `mods/zh-cn-localization/mod.json` - mod manifest.
- `mods/zh-cn-localization/Client/` - LECE client source project.
- `mods/zh-cn-localization/client-assets/data/languages.dat` - unlocks the dedicated `zh-CN` language slot.
- `mods/zh-cn-localization/client-assets/data/Simplified Chinese/` - 173 prebuilt translation tables.
- `mods/zh-cn-localization/client-assets/Metadata/UI/UISettings.Simplified Chinese.xml` - Simplified Chinese font settings.
- `mods/zh-cn-localization/client-assets/root/AtlasCardIds.txt` - divination card ids used for the Atlas card-name overlay.

## Early-startup requirement

The native shim can serve startup overlay files before the game sets its language, but the managed `IClientMod.Load()` runs later. When the client uses a cold `.merged-cache`, keep the language payload in a startup-visible overlay location such as `Client/Mods/zh-cn-localization/files/` (the layout used by Waypoint's installer). Copying the payload only to the mod folder root is not sufficient for the first launch.

The upstream question asks whether a first-class manifest declaration for early-boot payload files would be useful for locale packs like this one.

## Not included

- **Fonts:** the optional Microsoft YaHei font referenced by the font settings is a commercial font and is not included in this repository. Only the stock font configuration is provided. Users who have the right to use that font must place it in their own local installation.
- **Binaries and packages:** compiled DLL/PDB files and release ZIP files are not stored here. Build the client project locally with the matching LECE SDK.

Use this pack only with a Path of Exile client that you are licensed to use. Path of Exile is a trademark of Grinding Gear Games.
