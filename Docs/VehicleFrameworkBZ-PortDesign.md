# Vehicle Framework: Below Zero port design

Status: proposed design; implementation and runtime validation remain outstanding.

Date: 27 October 2026.

## 1. Purpose and intended result

Port [Vehicle Framework](https://github.com/NeisesMike/VehicleFramework) through [VehicleFrameworkBZ](https://github.com/mroshaw/VehicleFrameworkBZ), using the existing Below Zero Unity/ThunderKit project. Preserve as much of the upstream source, component model, and vehicle-authoring API as practical. Retain C# 11 rather than converting the framework to C# 7.3.

The first deliverable is a framework that can register, construct, pilot, power, damage, upgrade, save, and reload one representative custom submersible in Below Zero. A clean compilation is necessary but does not establish a working port. Submarines with walkable interiors, drones, docking, and optional integrations follow explicit validation gates.

This document distinguishes **observed** implementation details from **proposed** changes and **unverified** replacements. Candidate BZ assets and APIs must be inspected before implementation; names appearing in an assembly or `TechType` enum do not prove the corresponding prefab is available in a running BZ installation.

## 2. Scope and compatibility policy

### Goals

- Preserve `ModVehicle`, the supported vehicle subclasses, registration entry points, and the existing component/listener model wherever BZ permits.
- Preserve the original `VehicleFramework` root namespace and subnamespaces, `VehicleFramework.dll` assembly name and assembly version `1.0.0.0`, so existing custom vehicle binaries can be tested unchanged. Preserve stable prefab class IDs, equipment slot names and save keys unless a documented incompatibility requires a change. Keep BZ-specific project folders and manifest naming separate from this runtime identity.
- Implement a BZ-specific fork with small, reviewable changes that can be compared with upstream.
- Resolve dependencies against the BZ game, BZ-compatible Nautilus, and the project's publicized assemblies.
- Borrow assets from the installed BZ game or author framework assets in the Unity project. A player should not need an original Subnautica installation.
- Preserve normal Prawn Suit, Seatruck, PDA, construction, and save behaviour outside framework vehicles.

### Initial exclusions

- Importing the Seamoth or Cyclops into BZ as playable vanilla vehicles.
- Guaranteeing that every existing SN vehicle plugin behaves correctly in BZ, including plugins that directly call SN-only game APIs.
- Loading original Subnautica saves in BZ.
- Turning a framework vehicle into a Seatruck segment, towing Seatruck modules, or integrating every BZ docking structure in the first milestone.
- Rewriting the framework into a generic multi-game engine, service container, or provider hierarchy.
- Certifying VR and optional third-party integrations before the basic vehicle lifecycle works.

Binary compatibility with existing vehicle plugins is an explicit goal where BZ permits it. Preserve framework API signatures and the original runtime identity, then audit each vehicle's references and test it in BZ. Plugins that depend on incompatible game APIs or world assumptions may still need vehicle-specific changes. See [the Odyssey compatibility audit](VehicleFrameworkBZ-BinaryCompatibility.md).

## 3. Current baseline and repository state

| Area | Observed baseline | Design consequence |
|---|---|---|
| Editor | Unity 2019.4.36f1 | Keep the game-matching editor and bundle toolchain. |
| Build | ThunderKit 9.4.2; `StageAssemblies` uses Unity `AssemblyBuilder` | Validate the exported assembly separately from Editor compilation. |
| Mod compiler | Per-assembly Roslyn Toolset 4.4.0, language `Latest`, nullable enabled | C# 11 is a deliberate exception for this port; retain ordinary repository conventions for new code. |
| Compatibility generator | PolySharp 1.16.0, filtered to `Assets/Mods/VehicleFramework_BZ/` | Keep the normalized version without NuGet `+build-metadata`; prove generator execution during packaging too. |
| References | BepInEx, Harmony, publicized BZ game DLLs, Nautilus, Newtonsoft.Json, TextMeshPro | Verify actual installed API signatures and avoid importing a second runtime copy of game libraries. |
| Runtime source | `Assets/Mods/VehicleFramework_BZ/Scripts/` | Use the active source as the investigation baseline. |
| Temporary hidden checkout | `Assets/Mods/VehicleFramework_BZ~/` contains `.git`, assets, localization, manifest, and another script tree | Reconcile this split before implementation. Do not overwrite either copy without comparison. |
| Submodule registration | `.gitmodules` expects `Assets/Mods/VehicleFramework_BZ` | Restore one authoritative checkout at that path; a renamed submodule is temporary workspace state. |

The first post-toolchain compile reports 17 diagnostics, covering missing SN types/methods, changed inheritance/interface contracts, and missing build-version generation. More errors may appear after these are resolved. This is a snapshot, not a complete incompatibility inventory.

No game-export files under `GameFiles~` should be modified. No gameplay code was changed to create this document.

## 4. Existing architecture

### 4.1 Plugin initialization and registration

Observed startup in `MainPatcher`:

1. `Awake` registers localization, the plugin instance/logger, framework config, and Nautilus options.
2. `PrePatch` registers extended enums, default assets/sprites, the framework fabricator, craft-tree tabs, depth modules, and asynchronous voice/engine-sound loading.
3. `Start` installs Harmony patches and runs compatibility checks.
4. Save/load and scene callbacks update world readiness and reset parts of the module UI state.

Vehicle registration starts through `VehicleRegistrar.RegisterVehicle` or `RegisterVehicleLater`. It validates the author-supplied prefab, waits for audio initialization, serializes registration through a queue, allocates ping identity, and calls `VehicleBuilder.Prefabricate`. `VehicleNautilusInterface` creates the `CustomPrefab`, recipe, constructor entry, unlock/PDA entries, and framework registry entry.

```mermaid
flowchart TD
    Plugin[MainPatcher startup] --> Shared[Enums, assets, audio, crafting, patches]
    Author[Vehicle mod prefab and ModVehicle subclass] --> Registrar[VehicleRegistrar validation and queue]
    Shared --> Registrar
    Registrar --> Builder[VehicleBuilder instrumentation]
    Builder --> Nautilus[VehicleNautilusInterface registration]
    Nautilus --> Registry[VehicleManager registered types]
    Registry --> Spawn[Construction or save deserialization]
    Spawn --> Instance[ModVehicle instance and composed components]
    Instance --> Runtime[Piloting, physics, power, UI, upgrades]
    Instance --> Save[Game serialization and VFSaveData]
    Runtime --> Patches[Scoped game integration patches]
```

### 4.2 Vehicle model and runtime components

`ModVehicle` derives from the game's `Vehicle`; it does not derive from `SeaMoth`. It also implements `ICraftTarget` and `IProtoTreeEventListener`. The framework adds type-specific behaviour through `Submersible`, `Submarine`, and `Drone`, plus engines, child interaction components, light controllers, storage, power, and status/listener interfaces. `Skimmer` exists, but the registrar's active validation switch does not accept it; do not advertise it as supported based on the class name alone. Walker registration branches are also commented out in the inspected registrar.

`VehicleBuilder.Instrument` assembles the runtime prefab. Its ordering matters: identifiers/storage roots and interaction objects precede energy setup; health precedes crush damage; physics precedes submarine `SubRoot` configuration; shaders are applied last. Treat those dependencies as lifecycle contracts, not arbitrary setup calls.

`VehicleManager` distinguishes registered vehicle definitions from live instances. Preserve that distinction across save loads and main-menu returns; clearing world instances must not accidentally erase definitions registered by dependent mods.

### 4.3 Subsystems and responsibilities

| Subsystem | Current owners | Port responsibility |
|---|---|---|
| Authoring/registration | `ModVehicle`, `VehicleTypes`, `VehicleRegistrar`, `VehicleEntry` | Keep public contracts; validate BZ-required references and supported types. |
| Prefab assembly | `VehicleBuilder`, `BuildBotManager`, `VanillaVehicleHelpers` | Replace SN donor dependencies and inspect copied component references. |
| Crafting/upgrades | `VehicleNautilusInterface`, `UpgradeRegistrar`, `VanillaUpgradeMaker`, `DepthModules` | Use BZ templates, valid ingredients/unlocks, and BZ craft-tree locations. |
| Movement/player state | `ModVehicle`, `Engines`, `VehicleTypes`, player/vehicle patches | Adapt input, construction, entry/exit, oxygen, docking, and player ownership. |
| Presentation | `HUDBuilder`, `ModuleBuilder`, `uGUI_VehicleHUD`, light/control-panel components | Replace hardcoded SN hierarchy assumptions; retain UI behaviour. |
| Persistence | `SaveLoad`, listener interfaces, save/menu patches | Verify BZ paths, IDs, save ordering, reconstruction, and missing-data behaviour. |
| Optional features | `AutoPilot`, drone station, compatibility patches | Enable only when required core capabilities are available and tested. |

## 5. Seamoth dependency strategy

### Decision: preserve the framework vehicle model

Keep `ModVehicle : Vehicle`. Do not replace `SeaMoth` references mechanically with `SeaTruckMotor`, and do not make the Seatruck the universal base prefab. Similar player-facing functions can have different component graphs and lifecycle contracts.

The Seamoth currently serves three distinct roles:

1. **A donor of components/assets** used to instrument arbitrary custom models.
2. **A presentation template**, notably the HUD and module inventory.
3. **A vanilla compatibility target** for upgrades, docking animation, and world restrictions.

Handle those roles separately. The port should not instantiate an SN Seamoth merely to satisfy framework startup.

**Verified BZ nuance:** the BZ export contains `SeaMoth.cs`, the `Seamoth` TechType, and `AddressableResources/WorldEntities/Tools/SeaMoth.prefab`. The class is explicitly marked `[Obsolete("This is an SN1 Vehicle, not used in BZ", false)]`. This is evidence of retained legacy code/content, not proof that the complete prefab loading, audio, construction, and progression paths are supported. Keep it as a reference or explicitly tested donor candidate, not a required baseline. The port does not need to recreate the whole Seamoth to retain its useful framework abstractions.

### Donor inventory and proposed replacements

The follow-up [prefab/component inventory](VehicleFrameworkBZ-DonorInventory.md) compares the actual SN Seamoth, BZ Prawn, BZ Seatruck, and retained BZ Seamoth exports. It provides concrete donor paths, serialized evidence, and a D01–D27 implementation checklist. Its main selection is Prawn energy/storage/construction and Vehicle/Dockable wiring, Seatruck light audio/glass/water-clipping assets, and explicit framework setup for unresolved effects. Both runtime availability and behaviour remain validation gates.

| Observed dependency | Existing use | Proposed BZ approach | Proof required |
|---|---|---|---|
| `SeamothHelper.EnsureSeamoth` | Registration waits for a persistent inactive Seamoth instance | Load only BZ donors required by the selected vehicle capabilities | BZ-only startup completes; unavailable donors terminate with a clear error rather than waiting forever. |
| `SetupEnergyInterface` | Battery compatibility/models, energy sounds, charging sound | Inspect Prawn and Seatruck energy components; explicitly wire the framework battery slots | Battery insertion/removal, drain, depletion, save/load, and dock charging work. |
| Storage open/close sounds | `SeamothStorageInput` under `Storage/Storage1` | Borrow a verified BZ storage sound source; keep framework storage interaction | Storage opens/closes without a missing path or donor-owned object reference. |
| Lights/volumetrics | Seamoth light hierarchy and emitter names | Prefer framework prefab light configuration; borrow verified BZ materials/effects where needed | Toggle, visual appearance, power use, and scene cleanup are correct. |
| Splash/collision/damage/crush sounds | Seamoth components and FMOD assets | Use verified BZ events/components, or optional cosmetic fallback where justified | No invalid FMOD events; gameplay damage remains functional. |
| `WorldForces` | Copies Seamoth configuration, then overrides gravity | Configure the existing component explicitly from framework vehicle properties and verified BZ defaults | Underwater, surface, airborne, collision, and docking behaviour match intended physics. |
| Water clipping | Seamoth `WaterClipProxy` material and layer | Inspect a BZ water-clipping donor; keep per-vehicle clip volumes serialized | Interior/water-surface rendering works without hiding unrelated geometry. |
| Construction VFX | `BuildBotManager.SetupVFXConstructing` borrows the Seamoth effect | Inspect a BZ constructor-built vehicle's construction components and paths | Real Mobile Vehicle Bay construction completes once and initializes the vehicle correctly. |
| Damage/environment setup | Seamoth `TemperatureDamage` data and related components | Inspect BZ damage systems and applicable hazards | Damage/repair/depth work without an SN-only environment assumption. |
| Glass material | `VehicleBuilder.ApplyGlassMaterial` borrows donor material | Prefer an authored framework material or verified BZ vehicle material | Transparency, shaders, lighting, and interior views render correctly. |
| HUD | `ScreenCanvas/HUD/Content/Seamoth` clone | Create a framework HUD prefab or adapt verified BZ UI elements | Health/power/depth/temperature, PDA state, scaling, and enter/exit visibility work. |
| Upgrade item templates | Clones `TechType.SeamothElectricalDefense` | Use a verified BZ module prefab as a template and overwrite framework metadata/behaviour | Modules craft, fit correct slots, activate, and persist. |

The Prawn and Seatruck are **candidate donors**, not confirmed drop-in replacements for every row. Inspect prefab component fields, child transforms, FMOD events, materials, and identifiers individually.

### Minimal implementation boundary

Start by changing the existing helper/setup methods. If several builders need the same BZ reference, introduce one small internal helper with named responsibilities, such as `BelowZeroVehicleAssets`, rather than a generic platform interface. Cache donor results once, use Unity null checks, and keep registration-time discovery out of `Update` and `FixedUpdate`.

Copy configuration deliberately. Never retain a donor's storage root, battery instance, transform, live physics component, or mutable vehicle state on a framework instance. Shared immutable asset references can be reused; instance-owned references must point into the new prefab. Prefer serialized framework prefabs when they remove brittle runtime hierarchy searches.

Registration failure is part of this boundary: release the queue/semaphore when a required donor or instrumentation step fails, remove incomplete registry entries, and let later valid registrations proceed. Validate that a bad vehicle definition cannot strand audio readiness or the entire registration queue.

## 6. Game integration and patch policy

For every Harmony patch, record: purpose, original target, verified BZ target/signature, affected state, framework-instance guard, failure policy, and validation scenario. Classify it as **required**, **optional**, **SN-only**, or **unverified**.

- Required player/vehicle/save hooks must be checked before advertising readiness. `MainPatcher` currently logs patch exceptions and continues; a failed essential hook must produce an explicit unavailable state or block registration of affected vehicles.
- Shared hooks should preserve original behaviour for non-framework instances. Preserve intentional global behaviour only where its purpose is established.
- An SN-only patch can be excluded from the BZ build when its original behaviour has no BZ applicability. Record that decision rather than leaving a dummy target or empty implementation.
- Do not use reflection or broad exception handling to conceal missing core BZ APIs. Use publicized members directly once their semantics are verified.
- Optional external-mod integrations remain isolated and disabled when the matching BZ dependency is absent.

### Initial incompatibility register

| Diagnostic/assumption | Behaviour at risk | Required design action |
|---|---|---|
| `Drone.Undock(Player, float)` overrides a non-virtual BZ member | Drone detach and player control | Adapt the `Dockable.OnUndockingComplete` boundary, which directly calls `Vehicle.Undock`. Trace drone control restoration before choosing the hook. A `new` method cannot intercept calls through `Vehicle`. |
| Missing `SubConstructionComplete` override | Construction completion and initialization | BZ `VFXConstructing.WakeUpSubmarine` still broadcasts this message. Retain a public non-override receiver, as BZ SeaMoth/Exosuit/SeaTruckSegment do, and test exactly-once completion. |
| Missing `IExosuitArm.SetArmEffects` implementation | Interface conformance | BZ vanilla arm implementations leave this method empty. Add an explicit no-op unless a framework arm establishes an additional effect requirement. |
| Missing `BlockSeamoth` | SN alien moon-gate vehicle restrictions | Retire the SN world patch after classifying its original locations. BZ's generic `PrecursorMoonPoolTrigger` handles vehicle force-walk/water-plane behaviour; it is not a renamed BlockSeamoth. |
| Missing `PrecursorDoorMotorModeSetter` | Alien door/player detection | Retire the old patch; inspect/test `PrecursorMoonPoolTrigger` behaviour for a framework `Vehicle` rather than transplanting the SN target. |
| Missing `EscapePod` | Teleport destination handling | Separate BZ-supported teleport paths from SN-only destinations and preserve safe player exit behaviour. |
| Missing `Vehicle.ReAttach` | Restoring a saved docked vehicle | BZ uses `Dockable.OnProtoDeserialize` and `Redock`. Configure that lifecycle and retire the old Vehicle patch; verify pilot and parent state after load. |
| Missing `VehicleDockingBay.DockVehicle` | Dock completion callback | BZ exposes `Dock(Dockable)` and `SetVehicleDocked(Dockable)`. Adapt the full transition and admission rules, avoiding duplicate completion. |
| Missing `Vehicle.UpdateEnergyRecharge` | Dock charging | BZ `VehicleDockingBay.LateUpdate` calls `Dockable.Recharge`; configure its energy/relay references and retire the Vehicle recharge patch. |
| Missing `SubRoot.GetTemperature` | Interior/environment temperature | BZ has `SubRoot.GetInsideTemperature` and `Vehicle.GetTemperature`. Audit why the original patch suppressed temperature behaviour; neither name is an approved automatic substitution. |
| Missing `BuildInfo.BuildVersion` and plugin attribute constant error | Version identity/startup | Replace the external-build assumption with the project's established version-generation workflow and a compile-time constant. |

The BZ signatures/lifecycle findings above are verified in the local decompiled source. The proposed framework changes still need call-site review and runtime validation; a matching method name alone is not a complete port.

### Verified BZ docking lifecycle

```mermaid
flowchart LR
    Trigger[VehicleDockingBay.OnTriggerEnter] --> Gate[IDockingBay.AllowedToDock]
    Gate --> Interpolate[UpdateDocking]
    Interpolate --> Dock[Dock with Dockable]
    Dock --> State[Dockable.SetDocked]
    State --> Charge[LateUpdate calls Dockable.Recharge]
    State --> Undock[OnUndockingComplete]
    Undock --> Vehicle[Vehicle.Undock]
    Load[Dockable.OnProtoDeserialize] --> Redock[Redock]
    Redock --> Dock
```

`Dockable` owns persisted dock state, current docking bay, rigidbody/parent transitions, and references to energy/power and `Vehicle` or Seatruck components. Add/configure it as a composed framework component rather than duplicating those state transitions in the old SN extension methods.

The BZ Moonpool's explicit `IDockingBay.AllowedToDock(Dockable)` implementation accepts a fixed set of vanilla TechTypes: Seamoth, Exosuit, and Seatruck. Therefore attaching `Dockable` is necessary but not sufficient: a custom TechType still needs a narrow admission adaptation. The existing framework `OnTriggerEnter` prefix only decides whether the original runs; it does not override this later allow-list. Retain all other safety checks and preserve vanilla admission behaviour.

BZ `SeaTruckDockingBay` is a separate path with Exosuit-only admission. Do not reuse its name as a general replacement for `VehicleDockingBay` or confuse it with the habitat Seatruck Dock. The old framework docking transpiler and manual undocking code in `Extensions/ExtensionMethods.cs` must be audited against these different transitions.

## 7. Feature-specific design

### Construction, upgrades, and progression

Retain Nautilus `CustomPrefab` registration and the Mobile Vehicle Bay construction path as the initial vehicle acquisition route. Audit all recipes, unlock prerequisites, scanner entries, encyclopedia paths, enum extensions, and craft-tree tabs against BZ data. Preserve stable string identifiers rather than relying on numeric `TechType` values across games.

The current recipe loader also writes a default JSON file under the plugin's `recipes` directory when its lookup is missing or empty, even when custom recipes are disabled. Registration must not depend on the installation directory being writable. Treat packaged recipes as read-only input; place generated/editable overrides in a verified writable BepInEx configuration location, or make optional default-file generation non-fatal while retaining the in-memory recipe. Define precedence explicitly: framework default, optional packaged recipe, then an enabled user override. Validate missing directories, invalid override JSON, and a read-only plugin installation.

Separate framework-module registration from vanilla compatibility variants. Preserve applicable Prawn support. Exclude SN-only Seamoth/Cyclops variants from BZ registration; define Seatruck compatibility as a separate feature rather than assigning it Seamoth IDs or slot semantics. Prevent unused SN templates from loading even when their corresponding compatibility variant is disabled.

### Docking

First support eligible small framework vehicles in a verified BZ Moonpool path. Validate size/geometry, dock transform, arm animation, pilot exit position, charging, undocking, and loading while docked. Large submarines must fail eligibility checks cleanly. Treat Seatruck Dock and Seatruck-attached docking as separate integrations requiring their own component investigation and tests.

Admission is only the first adaptation. BZ `VehicleDockingBay.UpdateDocking` branches on vanilla TechTypes again for end pose, player cinematics, and the `exosuit_docked`/`seamoth_docked` animator states. Define the framework vehicle's docking pose/animation classification explicitly and apply it at the relevant transition. Preserve its custom TechType rather than disguising it as a Seamoth. Audit the existing framework arm-animation patch and IL transpiler against this BZ sequence; accepting a custom vehicle while leaving vanilla-only completion branches unchanged is not a working Moonpool port.

### Player control and interiors

Entry/exit must consistently update current vehicle/submarine, movement mode, camera/input ownership, oxygen, collision, and HUD visibility. Verify death, destruction, PDA opening, teleport, freecam, and save/load transitions. Walkable interiors require a separate pass for `SubRoot`, interior detection, building permission, power consumers, and swimming/surface transitions; they are not established by piloting a small submersible.

`SubRootPatcher` currently suppresses many base `SubRoot` behaviours for framework vehicles. Audit each suppression against the BZ behaviour it replaces, especially initialization, updates, power, and player interior state. Preserve the framework's interior model only after proving those replacements; do not copy the entire suppression set into BZ on the assumption that all surviving method signatures have the same semantics.

### Persistence and identity

The framework combines game serialization/identifiers with listener data in `VFSaveData`. `MVSaveLoad` saves through `IProtoTreeEventListener` and collects `ISaveLoadListener` payloads by `SaveDataKey`. Its current load path starts asynchronous listener restoration and calls `OnGameLoaded` before those coroutines complete; the per-listener readiness waits are not joined and can wait indefinitely. Preserve prefab IDs, sibling identifiers, the `data` file prefix, slot keys, listener `SaveDataKey` values, and class IDs across BZ builds. Use disposable BZ save slots during development.

Define one load-completion barrier for each framework instance: identifiers/core components exist, required listeners finish restoration, BZ docking/parent state is reconciled, then framework loaded callbacks and player-control restoration can run. Join the required listeners, distinguish optional listeners, and report bounded failure instead of waiting forever or announcing success early. BZ proto serialization and `Dockable` should own world identity/physical dock restoration; framework JSON owns its additional module/storage/custom data. Establish and test which layer finally restores player/pilot/interior state so the two paths cannot race or overwrite each other. Reconcile these responsibilities with BZ's actual load ordering before implementation.

`JsonInterface` resolves paths through `PlatformServicesNull.DefaultSavePath` and the active slot, while `SaveLoadManagerPatcher` separately constructs `SNAppData/SavedGames`. That discrepancy must be resolved against BZ's actual save service, including save-card reads without an active world. Keep missing optional metadata recoverable; never silently regenerate or overwrite existing inventory data because an ID or slot was not ready.

Test multiple vehicles, duplicate child names, battery/module/container contents, health, name/colours, dock state, destroyed vehicles, and repeated load/quit cycles. If a schema change becomes necessary, document/version it before publishing saves that depend on it.

### Presentation and assets

HUD building currently clones an SN hierarchy; module UI also uses hardcoded PDA paths. Prefer one authored framework HUD prefab with explicit references, keeping existing view/controller behaviour where practical. Cache scene-specific references only after the correct BZ UI exists; destroy/reset them on scene changes. Do not introduce a UI framework replacement.

Separate required assets from optional cosmetics. A missing required construction/power/UI asset should stop the affected registration with an actionable message. Optional audio or decoration may use a documented fallback. Audio initialization must complete or fail visibly so the registrar does not wait indefinitely for voice/sound coroutines.

## 8. Build and packaging design

Keep compiler selection on the mod assembly and PolySharp scoped to the mod; avoid changing every project's language requirements. Pin the custom compiler package and generator versions, including the Unity package Git revision. Treat compiler/generator helper DLLs as Editor tooling, not runtime mod dependencies.

Inventory newer language features separately from newer framework APIs. PolySharp provides compiler-support types; it does not upgrade Unity 2019's runtime or implement every newer `System.*` API. Check the exported assembly's runtime references and execute a clean BZ load with only the declared dependencies. Compiler success alone cannot approve runtime-dependent language features or a library built for a newer runtime.

ThunderKit's `AssemblyBuilder` path must receive the same language settings and generator arguments as Editor compilation. Inspect its actual compiler response/logs and validate the exported DLL. If it bypasses the compiler override, implement a narrow build integration or a maintained external build step; do not edit generated `.csproj` files as the solution.

Define one explicit runtime layout matching the loaders:

```text
BepInEx/plugins/VehicleFrameworkBZ/
    VehicleFramework.dll
    Localization/
        English.json
        ...
    Sprites/
        ...
    modvehiclepingsprite
    <other required bundles>
    AutoPilotVoices/
        <voice folders>
    EngineSounds/
        <sound folders>
    recipes/
        <optional generated overrides>
```

Bundle names, audio directories, and sprite filenames are runtime contracts. `SpriteHelper` expects `Sprites` beside the framework DLL; `AssetBundleInterface` resolves bundle paths relative to the calling assembly, which may belong to a dependent vehicle mod. Preserve that distinction. Inventory and supply every required asset; a repository `Images` directory or `AutoPilotVoice0` directory is not proof that the runtime paths are packaged correctly.

Audit the existing ThunderKit manifest, assembly merge settings, dependency declarations, metadata, and release descriptor after restoring the hidden checkout. Earlier inspection showed Vehicle Enhancements names/assets in the copied manifest; replace those with a deliberate framework manifest before Phase 2's first package validation. Confirm assembly staging and the release descriptor's install mapping agree with the loader paths. Choose/document the BZ plugin GUID and assembly identity, update dependent-plugin declarations consistently, and generate version constants before compilation. Do not assume changing the DLL filename preserves bundle script references.

## 9. Implementation sequence and acceptance gates

| Phase | Work | Exit gate |
|---|---|---|
| 0. Reproducible baseline | Reconcile active/hidden trees and submodule path; pin source/dependencies; inventory required assets; establish version generation | One authoritative source tree, known versions, recoverable diff, and a documented clean-machine setup. |
| 1. API and patch inventory | Complete SN/BZ comparison; classify all patches and donor uses; remove only proven SN-only build dependencies; adapt required signatures | Editor compilation succeeds without placeholder gameplay implementations; patch inventory records outstanding runtime capabilities. |
| 2. Minimal registration and packaging | Resolve BZ donors, power/storage/physics/construction dependencies; correct manifest/dependency/install mappings; register a deliberately simple fixture; export via ThunderKit | Exported DLL uses the intended compiler/generator and compatible runtime references; clean BZ starts and registers the fixture, including with a read-only plugin directory, without missing required assets or failed essential patches. |
| 3. Basic submersible lifecycle | Build, enter, pilot, exit, deplete/recharge power, take damage, repair, and show essential HUD | Full gameplay loop works; ordinary BZ vehicles remain unaffected. |
| 4. Persistence and upgrades | Module slots/crafting/depth/storage; stable IDs; joined listener restoration and a defined load-completion barrier | State round-trips for multiple vehicles and repeated quit/load cycles; callbacks/player restoration wait for required data; listener failure terminates visibly without data loss or duplicate initialization. |
| 5. Moonpool | Eligibility, custom pose/animation/cinematic classification, docking/undocking, charging, exit, and docked-save reconstruction | Eligible vehicles complete the correct docking sequence; ineligible ones are rejected; vanilla docking still works. |
| 6. Extended vehicle types | Walkable submarine interiors, drone station/remote control, advanced arms and remaining core components | Each advertised type completes its own construction/control/save/destroy matrix. |
| 7. Compatibility and release | Third-party BZ integrations, optional features, diagnostics, documentation, clean install | No unaccounted required patches, complete assets, a tested dependent vehicle example, and reproducible release packaging. |

A disabled capability must be explicit in validation and release notes. Do not publish an API as functional merely because its original classes remain in the assembly.

## 10. Validation approach

Use a small fixture vehicle with a simple collider, one pilot seat, one power source, one storage container, an upgrade slot, and essential lights/HUD. Add a walkable-interior fixture and drone fixture when their phases begin. Keep development fixtures out of the release unless intentionally supplied as examples.

Verification has four layers:

1. **Static/API:** inspect BZ source/signatures and prefab fields; verify all essential Harmony targets and actual patch installation.
2. **Editor/build:** compile and inspect generator output; inventory runtime-dependent language/API usage; build bundles and runtime DLL through ThunderKit; check runtime contents, framework/API availability, and dependency identities.
3. **Gameplay:** execute the phase scenarios in a BZ-only installation, using normal construction as well as diagnostic spawning.
4. **Regression/persistence:** repeat the scenarios with stock Prawn/Seatruck, multiple saves, multiple vehicles, and two consecutive return-to-menu/load cycles.

Add focused automated tests for pure calculations, serialization round-trips, slot-key handling, and configuration validation when these are changed. Use Play Mode/in-game checks for player state, prefab references, physics, patch timing, UI, and construction. Do not introduce abstraction layers solely to manufacture unit-test seams.

Record outcomes per feature as **unverified**, **working**, **limited**, or **unsupported**. A successful build is not a substitute for game validation, and the first compiler pass does not reveal every later incompatibility.

## 11. Risks and decisions still requiring evidence

| Risk/question | Planned resolution |
|---|---|
| BZ retains unused legacy SeaMoth code/content | Verify prefab loading and required references in the running BZ game; never infer supported runtime behaviour from retained content alone. |
| Reflection-based component copying retains donor state | Audit each copied component and rebind instance references explicitly. |
| Required patches fail while startup continues | Validate essential targets and gate affected registration/features; log optional failures separately. |
| Editor and ThunderKit use different compiler/generator paths | Inspect/export-test both paths before declaring tooling complete. |
| Bundle script identity changes with assembly naming | Choose identity early; rebuild/reference-check vehicle bundles and dependent plugins. |
| Missing asset sources or copied manifest content | Inventory loaders versus packaged files and author/rebuild the required framework assets. |
| Save-card and active-world paths disagree | Use verified BZ save services and test both menu and in-world access. |
| Listener loads outlive `OnGameLoaded`, or never become ready | Introduce a defined per-instance completion barrier, ownership rules, and bounded failure; test delayed/missing listeners and multiple vehicles. |
| Recipe defaults are written into an unwritable plugin directory | Use writable configuration overrides or non-fatal optional generation; preserve a usable in-memory recipe. |
| Existing global/static state survives incorrectly | Exercise registration, quit/load, destruction, and UI rebuild paths repeatedly. |
| Upstream API churn increases merge cost | Record the upstream baseline commit and keep BZ changes localized by responsibility. |

Outstanding product decisions: which concrete vehicle will be the first acceptance example; which extended types are required for the initial release; whether Seatruck-specific integration belongs in that release; and whether external compatibility targets have BZ builds worth supporting. These do not block the core investigation or the first submersible milestone.

## 12. Source map

Paths below are relative to the BZ project. The active source tree is the observed baseline; reconcile it with the hidden submodule before implementation.

- `Assets/Mods/VehicleFramework_BZ/Scripts/MainPatcher.cs`: initialization, patch installation, and save/scene callbacks.
- `Scripts/Admin/VehicleRegistrar.cs`, `VehicleManager.cs`, `EnumHelper.cs`: author validation, queues, registries, extended identifiers.
- `Scripts/VehicleBuilding/VehicleBuilder.cs`, `BuildBotManager.cs`, `VehicleNautilusInterface.cs`: donor setup, runtime instrumentation, construction, Nautilus registration.
- `Scripts/Assets/VanillaVehicleHelpers.cs`, `SpriteHelper.cs`, `AssetBundleManager.cs`: donor acquisition and runtime asset paths.
- `Scripts/ModVehicle/`, `VehicleTypes/`, `Engines/`, `Interfaces/`: base vehicle behaviour, specializations, physics, and listener contracts.
- `Scripts/VehicleBuilding/HUDBuilder.cs`, `ModuleBuilder.cs`: HUD/PDA hierarchy coupling.
- `Scripts/Admin/UpgradeRegistrar.cs`, `VanillaUpgradeMaker.cs`, `Scripts/DepthModules/`: framework and vanilla upgrade integration.
- `Scripts/SaveLoad/`, `Scripts/Patches/SaveLoadManagerPatcher.cs`, `MainMenuLoadPanelPatcher.cs`: instance persistence and menu metadata.
- `Scripts/Patches/VehiclePatcher.cs`, `VehicleDockingBayPatch.cs`, `PlayerPatcher.cs`, `SubRootPatcher.cs`: core game integration.
- `Scripts/Extensions/ExtensionMethods.cs`: manual undocking and dock-field manipulation requiring a BZ lifecycle audit.
- `Scripts/Patches/BlockSeamothPatcher.cs`, `PrecursorDoorMotorModeSetterPatcher.cs`, `TeleportConsoleCommandPatcher.cs`: original-world assumptions requiring classification.
- `ProjectSettings/ProjectVersion.txt`, `CSharpCompilerSettings.asset`, `Packages/manifest.json`, `packages-lock.json`, and the mod `.asmdef`/metadata: toolchain and dependency configuration.
- `Library/PackageCache/com.passivepicasso.thunderkit@a9b134ef92/Editor/Core/Pipelines/Jobs/StageAssemblies.cs`: inspected ThunderKit assembly build path; this is a generated package cache, not a source-edit target.

`Scripts/...` entries above are relative to `Assets/Mods/VehicleFramework_BZ/`. The referenced BZ decompiled game files are under `GameFiles~/ExportedProject/Assets/Scripts/Assembly-CSharp/`: `Vehicle.cs`, `Dockable.cs`, `VehicleDockingBay.cs`, `SeaTruckDockingBay.cs`, `SeaTruckMotor.cs`, `SeaMoth.cs`, `Exosuit.cs`, `IExosuitArm.cs`, `ExosuitClawArm.cs`, `VFXConstructing.cs`, `PrecursorMoonPoolTrigger.cs`, and `SubRoot.cs`. The retained Seamoth prefab is at `GameFiles~/ExportedProject/Assets/AddressableResources/WorldEntities/Tools/SeaMoth.prefab`.

Use `Packages/SubnauticaZero/Assembly-CSharp_publicized.dll` to verify the referenced BZ assembly matches that export. The sibling SN project's corresponding `GameFiles~/ExportedProject/Assets/Scripts/Assembly-CSharp/` is the original-game comparison source. Existing `SeaTruckRecall_BZ/Scripts/Patches/VehicleDockingBayPatches.cs` and `MoonpoolExpansionManagerPatches.cs` provide local BZ integration examples, not proof that their behaviour can be transplanted unchanged. Record finalized replacement APIs and runtime results as the port progresses.
