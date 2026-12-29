# Vehicle Framework BZ source parity — 29 October 2026

## Scope and outcome

The authoritative SN tree is `E:\Dev\Subnautica-Modding\SN1 And BZ\SubnauticaThunderKitMods\GameFiles~\ExternalMods\VehicleFramework`. Its active project source is `VehicleFramework/VehicleFramework`. The BZ active source is `E:\Dev\Subnautica-Modding\SN1 And BZ\BelowZeroThunderKitMods\Assets\Mods\VehicleFramework_BZ\Scripts`; its nested `VehicleFramework/VehicleFramework` folder is empty. All files in both mod trees were inventoried, including assets and archived SN BACKUP/MigrationBackup sources. Archived snapshots are reference material, not the active master. No SN file was edited. Full-tree before/after SHA-256 comparison: **unchanged**.

Active C# comparison: **134 identical**, **38 changed**, **4 SN-only**, **4 BZ-only**. Identity ignores UTF-8 BOM and line-ending differences; the existing BZ BOM/newline conventions are retained.

The referenced earlier ChatGPT conversation could not be retrieved. Local source, existing BZ port notes, exported assets and actual compiler-reference assemblies supplied the evidence.

## Changes applied to BZ in this pass

- Restored `Admin/VehicleRegistrar.cs` and `Admin/CraftTreeHandler.cs` to the master. Removed generic queue failure/completion handling and the unnecessary Seamoth icon substitution. Existing craft-tree identifiers and tab behavior remain.
- Restored the original hover text, hatch hint, battery aggregation and health/energy formatting in `DockedVehicleHandTargetPatcher`, retaining only the BZ Dockable lookup. Removed the unrelated custom depth-warning branch.
- Restored the original hull-name display in the undock console command. Upgrade diagnostics preserve `subName.name` for framework vehicles, with `vehicleName` for native BZ vehicles whose base class has no subName.
- Assigned `mv.dockable` alongside the required Dockable component configuration. BZ `Vehicle.OnPilotModeBegin` reads this field to call `Dockable.OnPlayerEntered` and release the bay.
- Removed redundant battery initialization and a dead Prawn-light local, plus the now-unused Prawn guard in temperature damage setup. Restored upstream proxy declarations/Create and canopy iteration where possible.
- Added nearby explanations for each remaining changed source block and the BZ-only adapter classes. Preserved the pre-existing HUDBuilder edits, public/protected contracts and serialized fields.

## Every retained source deviation

The following explanations are drawn from the comments beside the relevant code. The companion diff contains every changed line; the JSON inventory includes all identical and unmatched files.

### Admin/ConsoleCommands.cs

- the installed BZ assembly only exposes component-based registration; the exported DevConsole source is newer.
- BZ bays expose a Dockable instead of the SN dockedVehicle field.

### Admin/UpgradeRegistrar.cs

- BZ has no supported Seamoth module donor; clone the native Seatruck module shell.

### Admin/VanillaUpgradeMaker.cs

- BZ module shells come from the native Seatruck perimeter-defense upgrade.
- BZ has no Cyclops upgrade category; keep the entry point without registering an unusable variant.

### Extensions/ExtensionMethods.cs

- BZ Vehicle lacks GetName; preserve custom hull names while supporting native vehicle names.
- BZ docking state belongs to Dockable/IDockingBay; the SN bay fields and Cyclops collision path are unavailable.

### LightControllers/HeadLightsController.cs

- BZ Nautilus lacks custom GameInput buttons; poll the configured key through the shared input guard.

### MiscComponents/VFArm.cs

- BZ adds SetArmEffects to IExosuitArm; its native arms also leave this hook empty.

### ModVehicle/ModVehicle.cs

- BZ removed SN inherited fields and virtual Undock; retain vehicle-facing contracts and bypass the native cockpit cinematic.
- BZ Vehicle lacks SubConstructionComplete; maintain the construction completion callback and fall state locally.
- BZ shortcuts use KeyCode rather than registered GameInput buttons, so display their configured names.
- BZ SetCurrentSub has no second argument.
- BZ replaces precursorOutOfWater with forceWalkMotorMode.
- BZ VehicleDockingBay exposes docked_param instead of the SN vehicle/docked parameter fields.
- BZ construction completion is tracked by the framework because Vehicle no longer supplies the SN construction lifecycle.

### NautilusConfig.cs

- BZ Nautilus has no SN GameInputHandler; expose the same shortcuts through its keybind settings.

### NautilusInputConfig.cs

- BZ Nautilus lacks the SN input-registration API; shortcuts use Unity KeyCode bindings.
- BZ Nautilus lacks custom GameInput buttons; respect BZ input suppression when polling the configured keys.

### Patches/DockedVehicleHandTargetPatcher.cs

- bays expose a Dockable instead of GetDockedVehicle; retain the original framework hover text.

### Patches/ExosuitPatcher.cs

- BZ quickslot input is exposed by Player rather than the SN uGUI_QuickSlots button array.

### Patches/FabricatorPatcher.cs

- BZ replaces RequiresPower with the TechnologyRequiresPower game option.

### Patches/KnownTechPatcher.cs

- BZ PDAEncyclopedia.Add requires the separate notification argument.

### Patches/PlayerControllerPatcher.cs

- BZ drives seated camera poses through its controller; preserve its native enabled/knockback guard during resizing.

### Patches/PowerRelayPatcher.cs

- BZ replaces RequiresPower with the TechnologyRequiresPower game option.

### Patches/SpawnConsoleCommandPatcher.cs

- BZ resolves TaskResult through UWE rather than the SN namespace imports.

### Patches/SubRootPatcher.cs

- BZ SubRoot has no GetTemperature method to patch; the other framework overrides remain.

### Patches/TeleportConsoleCommandPatcher.cs

- BZ has no EscapePod randomstart command, so the SN EscapePod patch is omitted.

### Patches/VehicleDockingBayPatch.cs

- BZ bays use Dockable/IDockingBay, including their own interpolation and cockpit cinematics.
- BZ admission, docking pose and player exit require Dockable hooks; reject the unsupported Seatruck Dock expansion.
- Track BZ bays for Dockable undocking and retain the original framework moonpool size limits.

### Patches/VehiclePatcher.cs

- BZ Vehicle.Undock is nonvirtual and enters the native cockpit; dispatch framework vehicles to their virtual compatibility path.
- BZ reattachment is handled by Dockable; Vehicle has no SN ReAttach callback.
- BZ Dockable.UpdateEnergyRecharge handles charging through its assigned EnergyInterface; the SN Vehicle hook is absent.

### PluginInfo.cs

- ThunderKit does not run the SN csproj build-counter generator; retain a stable plugin version.

### Properties/AssemblyInfo.cs

- ThunderKit does not apply the SN SDK project assembly defaults; explicitly preserve the consumer assembly identity.

### UpgradeTypes/ModVehicleArm.cs

- BZ Vehicle lacks the inherited SN subName field; retain subName.name for framework vehicles and use vehicleName for native BZ vehicles.

### UpgradeTypes/ModVehicleUpgrade.cs

- BZ Vehicle lacks the inherited SN subName field; retain subName.name for framework vehicles and use vehicleName for native BZ vehicles.

### UpgradeTypes/SelectableChargeableUpgrade.cs

- BZ Vehicle lacks the inherited SN subName field; retain subName.name for framework vehicles and use vehicleName for native BZ vehicles.

### UpgradeTypes/SelectableUpgrade.cs

- BZ Vehicle lacks the inherited SN subName field; retain subName.name for framework vehicles and use vehicleName for native BZ vehicles.

### UpgradeTypes/ToggleableUpgrade.cs

- BZ Vehicle lacks the inherited SN subName field; retain subName.name for framework vehicles and use vehicleName for native BZ vehicles.

### VehicleBuilding/BuildBotManager.cs

- BZ construction materials are loaded with the Prawn donor, not through the SN Resources path.
- BZ has no supported Seamoth donor; copy construction effects from the native Prawn.
- Cache the BZ donor ghost material so color changes and reset affect the actual construction material.
- BZ VFXConstructing adds local pose offsets; keep effects aligned with the authored custom hull.
- Reset the cached BZ donor material only after asynchronous donor loading has completed.

### VehicleBuilding/HUDBuilder.cs

- BZ has no native Seamoth HUD. Clone the Exosuit telemetry layout and suppress its Prawn-only thrust indicators.

### VehicleBuilding/VehicleBuilder.cs

- Load BZ Prawn/Seatruck donors instead of the unsupported SN Seamoth.
- BZ Prawn storage supplies native open/close sounds in place of SeamothStorageInput.
- BZ Prawn supplies battery settings; charging belongs to Dockable rather than a Seamoth sound emitter.
- Keep BZ donor collections and models game-owned; BatteryProxy creates vehicle-owned visuals asynchronously.
- Keep BZ donor collections and models game-owned; initialize controlled objects before native battery callbacks.
- BZ headlight sounds are supplied by SeaTruckLights instead of Seamoth emitters.
- BZ Prawn supplies light quality; bind the copied quality component to the custom light.
- BZ donors do not contain the SN volumetric cone mesh; retain any authored effects.
- BZ LiveMixinData has no invincibleInCreative member; native BZ damage rules handle game modes.
- use Prawn physics/splash assets; restore the SN Seamoth drag settings below.
- Prawn uses handleDrag=false/underwaterDrag=2; the SN Seamoth donor uses true/1.
- BZ Prawn supplies the native crush-damage sound.
- BZ Seatruck supplies the water-clip material/layer; keep the framework box shape.
- BZ has no live Seamoth collision-sound component; reuse available native FMOD events.
- BZ Prawn supplies the native damage sound.
- TemperatureDamage has no lavaDatabase field; no donor lookup is needed.
- BZ Vehicle/Dockable require initialized docking arrays and explicit vehicle, rigidbody and energy links.
- BZ Vehicle accepts one collision-model object; the serialized group preserves the framework array contract and clone remapping.
- use framework-owned Seatruck glass because the SN Seamoth material is unavailable.

### VehicleChildComponents/BatteryProxy.cs

- BZ replaces the Seamoth donor with Prawn; defer Awake initialization and create owned models in SN proxy units.

### VehicleChildComponents/ColorPicker.cs

- The Unity engine assemblies used by BZ are not publicized; disable persistent callbacks through the supported event API.
- Keep the cloned serialized UnityEvent object and its remapped targets while disabling donor callbacks.

### VehicleChildComponents/InnateStorageContainer.cs

- BZ Prawn storage supplies native sounds; the SN Seamoth storage component is unavailable.

### VehicleChildComponents/UpgradeProxy.cs

- BZ Seatruck keys use a skinned donor renderer; copy its rest mesh into owned proxy visuals after references are assigned.

### VehicleRootComponents/MVCameraController.cs

- BZ Nautilus lacks custom GameInput buttons; poll the configured camera keys through the shared input guard.

### VehicleRootComponents/MagnetBoots.cs

- BZ Nautilus lacks custom GameInput buttons; poll the configured key through the shared input guard.

### VehicleTypes/Drone.cs

- BZ SetCurrentSub has no second argument.

### VehicleTypes/Submarine.cs

- BZ drives the seated camera from the animated player pose; trigger the existing chair animation.
- Restore the BZ standing pose when leaving the chair.
- BZ Player has no playerMotorModeChanged event; retain the native controller and motor-mode updates.
- BZ places the fabricator SkyApplier below the prefab root.

## Added BZ source

- `Assets/BelowZeroVehicleAssets.cs`: asynchronous Prawn/Seatruck prefab donors replace the unavailable live Seamoth. Supplies batteries, storage, construction, light quality/sounds, water clipping, upgrade rest mesh, glass and impact events. Donors remain game-owned; glass is a framework-owned clone matching the SN tint/blending.
- `Patches/DockablePatcher.cs`: forwards BZ undocking completion into the existing framework lifecycle.
- `Patches/CraftingAnalyticsPatches.cs`: BZ analytics dereferences missing scanner metadata; the scoped fallback preserves SN partial-blueprint behavior for framework vehicles.
- `VehicleChildComponents/VehicleCollisionGroup.cs`: adapts BZ Vehicle’s single collision-model object to the existing serialized framework array, retaining clone remapping and model activation.

## Source absent from BZ

- `Assets/VanillaVehicleHelpers.cs`: its live Seamoth loader is replaced by the BZ donor adapter. The public SN `SeamothHelper` API remains absent in the pre-existing port; consumers that directly use it need a separate compatibility decision.
- `Patches/BlockSeamothPatcher.cs`: SN-only BlockSeamoth target is unavailable in the referenced BZ API.
- `Patches/CyclopsPatcher.cs`: the SN Cyclops docking/storage path is not used in BZ. Existing unrelated Cyclops compatibility hooks that still compile remain identical to the master.
- `Patches/PrecursorDoorMotorModeSetterPatcher.cs`: the SN-only target is unavailable in BZ.
- Within retained files, patches for SN `SubRoot.GetTemperature`, `Vehicle.ReAttach`, `Vehicle.UpdateEnergyRecharge` and EscapePod `randomstart` are omitted because the corresponding BZ hooks are absent or owned by Dockable. The SN Cyclops collision coroutine is omitted from the Dockable undock adapter.

## Build and asset integration differences

- BZ uses a Unity asmdef named `VehicleFramework`, retaining version `1.0.0.0`, the original namespaces and BepInEx GUID. Its manifest/folder is `VehicleFramework_BZ`. Addressables/ResourceManager references support the BZ prefab API.
- The original SDK csproj/build counter is not executed by ThunderKit. `PluginInfo` retains the fixed `2.0.7.0` version and AssemblyInfo explicitly supplies the original assembly version. These are local build-integration differences, not gameplay changes.
- Existing Roslyn 4.4/PolySharp configuration is required to compile the imported master’s modern syntax/BCL use under this Unity setup. No language modernization or unrelated public API cleanup was performed. This upstream syntax exceeds the repository’s general C# 7.3 style guidance.
- Localization, sound/image assets, bundles, manifests, compiler settings and Unity metadata were inventoried but not rewritten. Archival source trees and empty nested solution scaffolding are not compiled as active framework code.

## Compilation and unresolved issues

- Final standalone release compilation against the installed BZ references: **PASS, zero errors, 29 warnings**. Roslyn 4.4.0 uses the existing ThunderKit response file, release optimization, PolySharp and the framework analyzer configuration. Output is isolated under `obj/VehicleFrameworkParity/AfterBuild/VehicleFramework.dll`; no game deployment was performed.
- Compiler evidence: `obj/VehicleFrameworkParity/release.rsp` and `release-build.log`. Pre-edit baseline compilation also passed. Restoring SN console registration was rejected by the actual compiler (22 CS1503 errors), so the required BZ component overload was retained.
- The exported BZ `DevConsole.cs` contains a callback overload absent from the actual referenced `Assembly-CSharp_publicized.dll`. The compiler-reference assembly is authoritative for this build; exported source is not consistently synchronized with it.
- At the user’s request, validation stops at compilation. A temporary Editor validation harness was removed without executing it. Earlier incidental binary audit output predates the final build and is not claimed as final validation.
- The 29 compiler warnings include existing nullable-reference, hidden-member and obsolete SN-type references. Those upstream/unrelated patterns were left for a separate decision.
- Required BZ substitutes still have functional limits: no Seatruck Dock expansion integration, no automatically generated SN volumetric headlight cone, and no controller bindings equivalent to the replaced custom SN GameInput buttons. Donor models, rendering, docking, piloting, save/load, drones and navigation have not been gameplay-tested in this pass.
- Queue failure handling now exactly follows the master: failed registration can retain the semaphore or leave callers waiting. The removed reliability changes were not specific to BZ.
- Compilation does not establish compatibility for plugins using the omitted SN-only public helpers or patch methods, direct SN game APIs, or SN world/assets. No additional public contract was removed in this pass.
- The parent BZ workspace already contains unrelated local edits and a submodule integration change. Those remain untouched. The pre-existing HUDBuilder changes were preserved.

## Evidence files

- `VehicleFrameworkBZ-SourceComparison.diff`: final full active-source diff.
- `VehicleFrameworkBZ-SourceInventory.json`: complete file hashes, unmatched source files and identical/changed active-source lists.
- `obj/VehicleFrameworkParity/Before`: pre-edit BZ source snapshot.
- `obj/VehicleFrameworkParity/master-hashes.json`: untouched-master baseline.
