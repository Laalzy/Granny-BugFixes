# GrannyBugFixes

Decompiled source code of the `GrannyBugFixes` BepInEx plugin for the official Steam version of Granny.

> [!NOTE]
> Original mod made by **Buttery Stancakes**. I did not create this mod, just decompiled the dll for reference and archiving.

## What was changed

- Removed the compatibility check for `butterystancakes.granny.grannyportal` in [`Patches.cs`](Patches.cs) so Granny's glossy reflections always stay enabled.

## What the plugin does

- Forces Granny and Mom Spider animations to always animate (`AnimationCullingType.AlwaysAnimate`).
- Enables glossy reflections on Granny's material (when difficulty isn't set to Practice/`4`).
- Applies anisotropic filtering based on the selected in-game quality level.

## Requirements

- **BepInEx 6 (IL2CPP)** for Granny

## Files

- [`Plugin.cs`](Plugin.cs) — BepInEx entry point and Harmony initialization.
- [`Patches.cs`](Patches.cs) — Harmony postfixes for animations, materials, and graphics settings.
- [`MyPluginInfo.cs`](MyPluginInfo.cs) — Plugin metadata.
