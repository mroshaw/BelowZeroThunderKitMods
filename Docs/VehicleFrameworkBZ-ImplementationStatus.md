# Below Zero port: initial implementation pass

Updated: 27 October 2026.

This records the first code adaptation pass. Compilation succeeds against the installed Below Zero references; this is not yet a validated playable release.

## Implemented

- Retained `ModVehicle : Vehicle`. Restored the original `VehicleFramework` namespaces and `VehicleFramework.dll` assembly identity/version to support unchanged custom vehicle binaries. The Odyssey reference/override audit passes; see [binary compatibility](VehicleFrameworkBZ-BinaryCompatibility.md).
- Replaced live Seamoth donor loading with cached asynchronous Prawn and Seatruck prefab requests. Donors remain game-owned assets; battery models and upgrade visuals are created beneath the custom vehicle.
- Prawn supplies battery configuration, storage sounds, construction effects, light quality, splash and damage effects. Seatruck supplies headlight sounds, glass, the upgrade key mesh, and the water clipping material/layer. Custom clipping remains box-shaped.
- Added a BZ `Dockable` to framework vehicles and connected its vehicle, rigidbody and energy interface. Adapted standard moonpool admission, interpolation, player exit, charging access and undocking to BZ APIs. Custom vehicles skip native cockpit cinematics and use the framework entry/exit methods. Native BZ vehicles retain their original paths.
- Adapted BZ's single collision-model object to the framework's existing array contract.
- Updated BZ API differences in input, player state, quickslots, PDA registration, construction completion, temperature damage and arm effects. Removed patches targeting absent SN-only APIs.
- Upgrade prefab shells use the Seatruck perimeter defense module. Registration suppresses unsupported vanilla Seamoth/Cyclops upgrade variants; Prawn and framework variants remain.
- Exosuit HUD templates replace Seamoth HUD templates. Custom keyboard/mouse bindings are configured through Nautilus keybind settings.
- Added Addressables/ResourceManager assembly references and a PolySharp analyzer configuration compatible with the selected Roslyn compiler.
- Registration now releases its queue guard on failure and counts only vehicles actually added to the registry. Construction ghost material initialization comes from the loaded donor rather than an unchecked Resources lookup.
- Added a framework-scoped crafting analytics fallback for vehicle blueprint scanner entries without scanner metadata. This fixes the BZ late-load null dereference while preserving partial blueprint entries; the native crash and fix were verified through PDAScanner.Add in an Editor regression test. See [scanner analytics](VehicleFrameworkBZ-ScannerAnalytics.md).
- Audited the port for serialization/API changes and restored the original name/construction fields, proxy method contracts and virtual undock path. Fixed collision-model clone serialization and retained cloned UnityEvent objects. See [the serialization audit](VehicleFrameworkBZ-SerializationAudit.md).
- Corrected BZ Prawn battery visual units to the existing author-proxy convention, fixing the approximately 66-metre cell shown during Odyssey construction. A proxy-coroutine regression checks normal/ion model sizes without altering author transforms. Fabricator sky lookup now accommodates the BZ child hierarchy. See [power-cell scale evidence](VehicleFrameworkBZ-PowerCellScale.md).

The exact donor paths and source evidence are recorded in [the donor inventory](VehicleFrameworkBZ-DonorInventory.md) and its companion JSON. The Prawn storage path is `exosuit_01/root/geoChildren/upgrade_geoHldr/Storage`. The normal moonpool player exit is `BaseMoonpool/Launchbay_cinematic/DockBottom/playerSpawn` in BZ's `Prefabs/Base/GeneratorPieces/BaseMoonpool.prefab`.

## Validation

The active framework sources compile with Roslyn 4.4.0 against the project's installed BZ references, using the PolySharp analyzer and the mod's analyzer configuration: **zero errors**. Existing warnings remain. The reproducible local check is `Temp/CompileVehicleFramework.py`, with output in `Temp/VehicleFramework_BZ.PortValidation.log`; Temp files are local tooling, not shipped mod assets.

Editor compilation and an isolated ThunderKit release assembly staging check now pass. The staging job was adapted to invoke the asmdef's selected compiler and PolySharp settings, because its separate Unity 2019 `AssemblyBuilder` path bypassed the Editor compiler hook. Both the shared tools assembly and framework DLL compiled and staged successfully. See [the compiler build notes](VehicleFrameworkBZ-CompilerBuild.md). Full packaging and runtime validation remain outstanding.

## Remaining work and runtime checks

- Validate one custom vehicle from registration through spawning, saving/reloading, construction, power, damage, movement, HUD and upgrades in Below Zero.
- Test piloted docking, unpiloted docking, loading a docked vehicle, boarding/undocking, forced undocking, charging, repair and player position/control in a standard moonpool. Confirm native Prawn and Seatruck behaviour remains intact.
- Seatruck Dock expansion and native Seatruck module integration are not implemented. Framework admission to the expansion is deliberately rejected.
- Neither selected donor contains the original Seamoth volumetric headlight effect. Authored `VFXVolumetricLight` components are retained; automatic cone-effect creation needs a separate BZ asset implementation.
- Validate replacement battery/upgrade visual transforms and Exosuit-derived HUD layouts on an actual vehicle. Controller equivalents for the custom keyboard/mouse shortcuts remain to be added.
- Audit the remaining higher-level SN assumptions, including remote drones, navigation/autopilot, special biomes and station assets. Compilation alone cannot validate these behaviours.
- The workspace still has an active `VehicleFramework_BZ/Scripts` tree and a separate hidden `VehicleFramework_BZ~` checkout containing the other assets and Git metadata. This pass does not reconcile those directories. Assets, localization, packaging and the submodule checkout must be reconciled before release.

See [the port design](VehicleFrameworkBZ-PortDesign.md) for the intended architecture and follow-on stages.
