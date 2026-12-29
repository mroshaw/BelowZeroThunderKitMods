# Runtime asset staging and bundle inspection

Updated: 27 October 2026.

## Staging configuration

The framework manifest has a Files datum referencing `AutoPilotVoices`, `EngineSounds`, `Sprites`, `dronestation` and `modvehiclepingsprite`. These folders and files were copied from the installed Subnautica Vehicle Framework into the BZ mod's project folder. ThunderKit's standard StageManifestFiles job stages them beside the framework DLL, retaining their names and nested structure. A subsequent DeleteFiles job removes Unity `.meta` files. The existing recursive deployment copy includes the resulting folders and the two extensionless bundle files.

`recipes` is deliberately excluded: VehicleNautilusInterface creates recipe JSON files from registered vehicles when required. Both original asset bundles are included for unchanged reuse, as requested after inspection.

An isolated Unity pipeline exercised the configured staging, metadata cleanup and deployment copy jobs with Temp destinations. All 120 runtime files matched both the installed originals and project sources by SHA-256 after staging and copying, with no `.meta` files or recipes. Evidence is in `Temp/VehicleRuntimeStagingWithBundles/verification.json`. The game installation was not changed.

## Read-only inspection of the original bundles

Source: `E:/Games/Steam/steamapps/common/Subnautica/BepInEx/plugins/VehicleFramework`.

Both files are UnityFS bundles with Unity **2019.4.36f1** headers, matching this project. Both load in the BZ Unity Editor. Inspection loaded the original bundle assets without instantiating their prefabs, then unloaded them. Raw evidence is saved in `Temp/VehicleFrameworkBZ-BundleInspection.txt`.

| Bundle | Contents | Observed compatibility |
| --- | --- | --- |
| `dronestation` (2,540,822 bytes) | `DroneStation` prefab, `Fragment` prefab, `DSSpriteAtlas` | Both prefabs contain only built-in Unity components; no MonoBehaviours or missing scripts were observed. |
| `modvehiclepingsprite` (4,707 bytes) | `ModVehicleSpriteAtlas` | Sprite atlas only; no game or framework behaviours. |

### Drone station

The bundle exposes these assets:

- `assets/dronewitharms/dronestation.prefab`
- `assets/dronewitharms/fragment.prefab`
- `assets/dronewitharms/dsspriteatlas.spriteatlas`

Both prefabs have a root Transform and a `model` child with a MeshFilter and MeshRenderer. The station model also has a BoxCollider. Both meshes resolve to `Terminal_Monitor`, with 6,394 vertices. Their `Monitor` materials and referenced textures load successfully; the materials use Unity's **Standard** shader. Base-color and normal textures are 2048×2048.

The atlas contains `DSCrafterSprite` (256×256) and `DSUnlockSprite` (512×256). These names and the `model` child match the lookups in BuildableDroneStation.

The framework adds its DroneStation behaviour, basic game components and Constructable at runtime, and replaces station shaders through Utils.ApplyMarmoset. Therefore the renamed framework namespace does not require rewriting a serialized DroneStation script reference in this bundle: no such component is attached to the inspected prefab.

### Ping sprite

The only exposed asset is `assets/modvehiclespriteatlas.spriteatlas`. Its atlas is `ModVehicleSpriteAtlas`, containing `ModVehiclePingSprite` (78×70). These are the exact names requested by StaticAssets for the default vehicle ping and save-file sprite.

## Recommendation

Both bundles are candidates for unchanged reuse. No game-specific scripts, missing components, unresolved meshes, missing materials or missing assigned textures were observed on the inspected prefabs. Matching Unity versions and successful asset loading support this conclusion; they do not establish in-game rendering or behaviour.

The bundles are now included for reuse. Validate the ping in the BZ HUD/save interface and the station's material conversion, placement, construction and interaction in game. The station's SN fragment spawn coordinates and Cyclops-related runtime logic are separate code-porting work; rebuilding these simple mesh/sprite bundles would not fix those behaviours.

Original SHA-256 checksums:

```text
dronestation         f031df3a3eacb2197ad00db4d7273dadac587147623b575fb62530f486e6d730
modvehiclepingsprite 5229c7478d90ebb3b448f53e5de6bc834b9976ff398c23d48892dc316316f7ba
```
