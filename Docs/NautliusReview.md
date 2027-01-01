# Nautilus `ThunderkitUtilities` Review: Below Zero

Audit date: 31 December 2026. Scope: `Assets\Mods` in `BelowZeroThunderKitMods`. This is an audit only, and no mod files were changed.

## Summary

- **Five shipping mods are affected**, through nine prefabs that hold 13 working components.
- **No C# code is affected.** Nothing in `Assets\Mods` references the `Nautilus.Utility.ThunderkitUtilities` namespace.
- A further 15 references are stale. They point at Nautilus GUIDs that no longer exist in the project, so they already do nothing. They are clean-up rather than remediation.
- Only `ApplySNFont`, `ApplySNShaders` and `ApplySNMaterial` are used. `ApplyMaterialModification` and `ApplySNLayer` are not used anywhere.

| Mod | Working components | Stale references | Impact if Nautilus removes the components |
|---|---|---|---|
| `MoreAquariums_BZ` | 8 (4 prefabs) | 8 attached, 3 orphaned | Rocks, sand and observatory materials lose their game shader or material |
| `AutoLockerLabels_BZ` | 2 (2 prefabs) | 0 | Text stays in its authored font |
| `SeaTruckRecall_BZ` | 1 (1 prefab) | 0 | Text stays in its authored font |
| `StartupCommands_BZ` | 1 (1 prefab) | 0 | Text stays in its authored font |
| `VehicleEnhancements_BZ` | 1 (1 prefab) | 0 | Text stays in its authored font |
| `SubnauticaPets_BZ` | 0 | 4 orphaned | None |

No references were found in `AquaEclipseNow_BZ`, `BoosterTankSpeedModifier_BZ`, `DaftAppleModTools_BZ`, `HoloDisplays_BZ`, `PrawnRepairAndCharge_BZ`, `SeaGlideSpeedMod_BZ`, `SeaTruckFishScoop_BZ`, `SeaTruckSpeedModifier_BZ`, `SubnauticaCheater_BZ`, `SubnauticaPetsTests_BZ`, `TameCreatures_BZ` or `VehicleFramework_BZ`.

## What is deprecated

The local Nautilus source (`1.0.0-pre.57`) marks every type in the namespace like this:

```csharp
[AddComponentMenu("")]
[Obsolete("ThunderkitUtilities will be removed in a future Nautilus update", true)]
```

- The `true` argument makes any C# reference a compile **error**, not a warning.
- `[AddComponentMenu("")]` hides the components from the Add Component menu.
- Components already on prefabs still run until the types are removed. After that they become missing scripts, and their effect is lost.
- This also applies to releases already published, because their asset bundles rely on the player's installed Nautilus to supply these components.
- `SetModes` is a source file, not a component. It holds the `GeneralSetMode` and `MaterialSetMode` enums, which the other components use as field types.

The `Nautilus.dll` in `Assets\ThirdPartyAssets\Nautilus` is also `1.0.0-pre.57` and already contains this obsolete message, so the project is building against the deprecated versions now.

### How prefabs refer to these components

Prefabs store the GUID of `Nautilus.dll` plus a fileID derived from the class name, so a search for the class names does not find them.

| Component | fileID | Working | Stale |
|---|---|---|---|
| `ApplySNFont` | `1413667307` | 5 | 2 |
| `ApplySNShaders` | `1730975643` | 7 | 11 |
| `ApplySNMaterial` | `287337470` | 1 | 2 |
| `ApplySNLayer` | `-775140904` | 0 | 0 |
| `ApplyMaterialModification` | `-405614582` | 0 | 0 |

| GUID | Status |
|---|---|
| `e28e9c1a8dd4b6e4b8e394caa04f171a` | Current `Nautilus.dll` |
| `b35933d85230a204b91c2454a36698f8` | Stale here. This is the `Nautilus.dll` GUID in `SubnauticaThunderKitMods` |
| `9ad05b5b6a42de043bc6b2e5a11e3506` | Stale, no matching DLL in the project |

References with the first stale GUID were probably carried over when assets were copied from the Subnautica project. The second is presumed to be an earlier import of `Nautilus.dll`, because its fileIDs match these class names exactly.

## Working components

Every prefab in this section is included in its mod's asset bundle and loaded by its code. Line numbers are those of the `m_Script` line.

### MoreAquariums_BZ

Prefabs are in `MoreAquariums_BZ\Prefabs\Aquariums`.

| Prefab | Line | Component | GameObject | Settings |
|---|---|---|---|---|
| `CornerAquariumPrefab.prefab` | 1673 | `ApplySNShaders` | `Rocks` | Applies to itself |
| `DoubleAquariumPrefab.prefab` | 52 | `ApplySNShaders` | `Rocks` | Applies to itself |
| `SphericalAquariumPrefab.prefab` | 15744 | `ApplySNShaders` | `Rocks` | Applies to itself |
| `ObservatoryAquariumPrefab.prefab` | 2043 | `ApplySNShaders` | `NewModel/Rocks` | Applies to itself |
| `ObservatoryAquariumPrefab.prefab` | 1915 | `ApplySNShaders` | `BaseRoomObservatory` | Applies to itself |
| `ObservatoryAquariumPrefab.prefab` | 9615 | `ApplySNShaders` | `BaseRoomObservatoryInterior` | Applies to itself |
| `ObservatoryAquariumPrefab.prefab` | 4770 | `ApplySNShaders` | `Sand` | Applies to itself |
| `ObservatoryAquariumPrefab.prefab` | 2289 | `ApplySNMaterial` | `GlassPanel` | `ShinyGlass`, single object, material index 0, run at start |

The last four GameObjects belong to the nested model `ObservatoryAquariumModel2.fbx`.

Related code:

- **Corner, Double and Spherical rocks.** `AquariumConfigurator.ConfigureRocks` instantiates `Rocks` without applying shaders, so the component is the only thing converting them. `SmallRock.mat` uses the Unity Standard shader.
- **Spherical model.** `RoomAquariumConfigurator.cs:219` calls `MaterialUtils.ApplySNShaders` on the replacement model. `Rocks` is a separate object, so that call does not cover it.
- **Observatory.** `BaseAquariumConfigurator.ConfigureModel` swaps in native materials where the names match, but does not call `MaterialUtils.ApplySNShaders`. Its `RemoveDeferredMaterialApplicators` method removes only the mod's own `ApplyAquariumMaterial`, so the Nautilus components still run.

`DeskAquariumPrefab.prefab` is not affected.

### UI mods using ApplySNFont

All five use `AllChildObjectsIncludeInactive` (`fontSetMode: 2`), which sets the game's `Aller_Rg` font on every `TextMeshProUGUI` beneath the component. None of these mods sets a font in code.

| Mod | Prefab | Line | GameObject | Text objects covered | Loaded by |
|---|---|---|---|---|---|
| `AutoLockerLabels_BZ` | `Prefabs\CategoryConfigUi.prefab` | 1241 | `CategoryConfigUi/CategoryConfigPanel` | 27 | `Scripts\ModConfigFile.cs:27` |
| `AutoLockerLabels_BZ` | `Prefabs\FreestandingLockerLabel.prefab` | 501 | `FreestandingLockerLabel` | 1 | `Scripts\Patches\StorageContainerPatches.cs:28` |
| `SeaTruckRecall_BZ` | `Prefabs\RecallConsoleUI.prefab` | 490 | `RecallConsoleUI` | 11 | `Scripts\Patches\MoonpoolExpansionManagerPatches.cs:212` |
| `StartupCommands_BZ` | `Prefabs\CommandConfigUi.prefab` | 586 | `CommandConfigUi/Canvas/StartupConfigPanel` | 5 | `Scripts\ModConfigFile.cs:48` |
| `VehicleEnhancements_BZ` | `Prefabs\EnhancedIndicators.prefab` | 1281 | `EnhancedIndicators` | 9 | `Scripts\Patches\UGuiPatches.cs:96` |

The counts cover text objects saved directly in each prefab. Text inside nested prefabs is also affected at runtime but is not counted.

## Stale references

These use one of the two stale GUIDs, so Unity cannot load them and they have no effect today.

**Still attached to a GameObject** (shown as missing scripts in the editor):

| File in `MoreAquariums_BZ` | Line | Component | GameObject |
|---|---|---|---|
| `Prefabs\Aquariums\ObservatoryAquariumPrefab2.prefab` | 1125 | `ApplySNShaders` | `BaseRoomObservatory` |
| `Prefabs\Aquariums\ObservatoryAquariumPrefab2.prefab` | 1217 | `ApplySNMaterial` (`Glass`) | Name not recoverable |
| `Prefabs\Aquariums\ObservatoryAquariumPrefab2.prefab` | 1506 | `ApplySNShaders` | `Rocks` |
| `Prefabs\Aquariums\ObservatoryAquariumPrefab2.prefab` | 3958 | `ApplySNMaterial` (`InteriorWindowGlass`) | `GlassPanel` |
| `Prefabs\Aquariums\ObservatoryAquariumPrefab2.prefab` | 6774 | `ApplySNShaders` | `Sand` |
| `Scenes\SetUpScene.unity` | 74548 | `ApplySNShaders` | `DoubleAquariumPrefabTEST/Rocks` |
| `Scenes\SetUpScene.unity` | 75253 | `ApplySNShaders` | `CornerAquariumPrefabTEST/Rocks` |
| `Scenes\SetUpScene.unity` | 81410 | `ApplySNShaders` | `CustomFishTest/Rocks` |

`ObservatoryAquariumPrefab2.prefab` is not in the asset bundle, and its source model is no longer in the project.

**Orphaned** (the entry remains in the file but is attached to no GameObject):

| Mod | Prefab | Line | Component | In asset bundle |
|---|---|---|---|---|
| `MoreAquariums_BZ` | `Prefabs\Aquariums\In Progress\CurvedAquariumPrefab.prefab` | 3545 | `ApplySNShaders` | No |
| `MoreAquariums_BZ` | `Prefabs\Aquariums\In Progress\LShapedAquariumPrefab.prefab` | 3543 | `ApplySNShaders` | No |
| `MoreAquariums_BZ` | `Prefabs\Aquariums\In Progress\UShapedAquariumPrefab.prefab` | 3543 | `ApplySNShaders` | No |
| `SubnauticaPets_BZ` | `Prefabs\BaseParts\PetConsole\PetConsole.prefab` | 3480 | `ApplySNShaders` | No |
| `SubnauticaPets_BZ` | `Prefabs\BaseParts\PetConsole\PetConsole.prefab` | 3492 | `ApplySNFont` | No |
| `SubnauticaPets_BZ` | `Prefabs\BaseParts\PetFabricator\PetFabricatorFragmentSPAWNTEST.prefab` | 205 | `ApplySNShaders` | Yes |
| `SubnauticaPets_BZ` | `Prefabs\UI\AboutCanvas.prefab` | 2207 | `ApplySNFont` | Yes |

## Scenes that contain affected prefabs

These setup scenes contain instances of the affected prefabs, so they will pick up any prefab fix unless an instance overrides it:

- `MoreAquariums_BZ\Scenes\SetUpScene.unity` (Corner, Double, Spherical, Observatory)
- `SubnauticaPets_BZ\Scenes\Game Model Scene.unity` (Corner, Double, Spherical)
- `AutoLockerLabels_BZ\Scenes\SetupScene.unity`
- `SeaTruckRecall_BZ\Scenes\PathFindingScene.unity` and `NavTestScene.unity`
- `StartupCommands_BZ\Scenes\UiSetupScene.unity`
- `VehicleEnhancements_BZ\Scenes\VehicleEnhancementsSetupScene.unity`

## Similar names that are not affected

- **`MaterialUtils.ApplySNShaders(...)`** is a method on `Nautilus.Utility.MaterialUtils`, which is not deprecated. It is called in:
  - `HoloDisplays_BZ\Scripts\HoloDisplays\HoloDisplayPrefab.cs:51`
  - `MoreAquariums_BZ\Scripts\MoreAquariums\RoomAquariumConfigurator.cs:219`
  - `SubnauticaPets_BZ\Scripts\Core\BaseParts\PetConsoleFragmentPrefab.cs:42`
  - `SubnauticaPets_BZ\Scripts\Core\Pets\PetDnaPrefabs.cs:98` and `:135`
  - `SubnauticaPets_BZ\Scripts\Core\Pets\PetPrefabConfigUtils.cs:239`
- **`ApplyAquariumMaterial`** in `MoreAquariums_BZ` is the mod's own component, with its own `MaterialSetMode` and `MaterialType` enums.

## How this was checked

- All prefabs, scenes and C# files under the local `Assets\Mods` were searched for the class names, the component fileIDs and the current Nautilus GUID. This included files that Git ignores, and `VehicleFramework_BZ`.
- `.asset`, `.mat`, `.controller` and `.playable` files were also searched. Three could not be read by that search. `BelowZeroStrategicNavigationGraph.asset` was checked separately in the repository copy, and `TestTerrain.asset` is binary terrain data. The third is over 10 MB, was not identified, and remains unchecked.
- The findings come from reading files. Nothing was tested in the Unity editor or in game.
