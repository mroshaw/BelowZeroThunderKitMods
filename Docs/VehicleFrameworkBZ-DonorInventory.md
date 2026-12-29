# Vehicle Framework BZ: prefab and component donor inventory

Date: 27 October 2026. Status: static source/prefab inspection complete for the dependencies below; runtime loading, appearance, audio, and gameplay remain unverified.

Companion documents: [port design](VehicleFrameworkBZ-PortDesign.md), [serialized evidence](VehicleFrameworkBZ-DonorEvidence.json).

## 1. Result

Use **Prawn/Exosuit as the primary component reference** for a conventional framework `Vehicle`, **Seatruck for selected BZ presentation assets**, and **explicit framework setup where neither supplies a suitable equivalent**. Keep `ModVehicle : Vehicle`.

The Seatruck is a good donor for light sounds, glass, a water-clipping material, and upgrade-item/console meshes. It is not a transparent replacement for the Seamoth's power graph, player-control model, HUD bindings, or upgrade compatibility. The Prawn has the closer energy, docking, storage, construction, and light-component organization.

Two important qualifications:

- The Seatruck's batteries are serialized as `BatterySource`, which **inherits `EnergyMixin`**. It does have EnergyMixin-compatible child components; it does not have the root `EnergyMixin` expected by the framework's current Seamoth lookup. Its native topology feeds a relay.
- Prawn defaults are not suitable submarine physics defaults. Its underwater gravity is 7, whereas Seatruck and Seamoth use 0. Keep the framework's deliberate buoyancy/movement values rather than copying a whole donor's settings.

## 2. Scope, method, and confidence

Inspected the actual SN Seamoth baseline and these BZ prefabs, resolving component script GUIDs through exported `.cs.meta` files and following local `fileID` references:

| Evidence key | Game | Prefab, beneath `GameFiles~/ExportedProject/Assets/` | Purpose |
|---|---|---|---|
| `SN_SeaMoth` | Original Subnautica | `AddressableResources/WorldEntities/Tools/SeaMoth.prefab` | Original donor graph and component/asset contracts. |
| `BZ_Exosuit` | Below Zero | `AddressableResources/WorldEntities/Tools/Exosuit.prefab` | Prawn donor candidate. |
| `BZ_SeaTruck` | Below Zero | `AddressableResources/WorldEntities/Tools/SeaTruck.prefab` | Seatruck cab donor candidate. |
| `BZ_SeaMoth` | Below Zero | `AddressableResources/WorldEntities/Tools/SeaMoth.prefab` | Retained legacy content comparison; not the supported BZ baseline. |

Also inspected BZ UI prefabs, module prefabs, materials/shaders, and relevant decompiled component implementations. SN paths resolve under the sibling `SubnauticaThunderKitMods` project; BZ paths resolve under `BelowZeroThunderKitMods`. Game exports were read only.

The JSON evidence includes SHA-256 hashes of the four inspected prefab files, a complete non-Transform component index for each, curated serialized-field excerpts, resolved asset paths/event names, and explicit negative findings. Each component record has a root-inclusive transform path, YAML block start line and local file ID. The selection criteria distinguish the complete index from the curated excerpts; absence from a curated excerpt alone is not evidence of absence. A listed block start line identifies the component, not necessarily the individual field within it.

**Confidence terminology:**

- **Confirmed candidate:** the required component/asset and serialized reference exist in the inspected export; the intended use is supported by source.
- **Adaptation:** related data exist, but topology, ownership, hierarchy, or behaviour must change.
- **Gap:** neither inspected BZ vehicle supplies the required component/setup; author it or investigate a separate donor.

All three still require an in-game test. Export GUIDs/file IDs are evidence locators, not stable runtime identifiers; do not paste SN GUIDs into BZ assets or assume an exported path is a runtime Addressables key. An FMOD path containing `seamoth` can still be used by the stock BZ Prawn; actual BZ references are stronger evidence than naming alone.

## 3. Dependency inventory

Code paths in this section are relative to `Assets/Mods/VehicleFramework_BZ/Scripts/`.

### Power, construction, storage, and physical behaviour

| ID | Framework consumer and original requirement | BZ Exosuit finding | BZ Seatruck finding | Selection and required change |
|---|---|---|---|---|
| D01 | `VehicleBuilder.Prefabricate`; `SeamothHelper.EnsureSeamoth` supplies all registration donors | Native `Vehicle` with the closest general component graph | Separate `SeaTruckMotor`/`SeaTruckSegment` graph | **Adaptation:** remove unconditional Seamoth readiness; resolve required donor capabilities explicitly. |
| D02 | `VehicleBuilder.SetupEnergyInterface`: battery compatibility/defaults, sounds and models from root `EnergyMixin` | Root `EnergyMixin` plus another on `BatterySlot2`; root `EnergyInterface` aggregates both | `BatterySource` on `BatteryInputLeft` and `BatteryInputRight`, feeding root relay; no root mixin | **Confirmed candidate: Exosuit.** Copy configuration and rebuild all instance-owned references. Keep the framework's existing `EnergyInterface.sources` aggregation. |
| D03 | `BatteryProxy.GetSeamothBitsASAP`: visible normal/ion cell models | Explicit normal/ion models linked from each mixin | Explicit normal/ion models linked from child `BatterySource` | **Confirmed candidates: both.** Prefer Exosuit with D02; Seatruck is a valid visual alternative. Clone models into the custom battery proxy; do not retain donor transforms. |
| D04 | `SetupEnergyInterface`: `SeaMoth.chargingSound.asset` | `Exosuit/chargeSound` has a looping emitter | Native charging route is relay/segment based; no matching Seamoth field | **Adaptation:** Exosuit emitter is an audio candidate only. Its event is `event:/tools/gravsphere/loop`; verify intended sound and invocation rather than assigning it by name. |
| D05 | Docking/recharge patches need a BZ representation of a framework vehicle | Root `Dockable.vehicle` and `Dockable.energyInterface` point to Exosuit and its aggregator | Root `Dockable.truckSegment`, `truckMotor`, and `powerRelay` select Seatruck mode | **Confirmed reference: Exosuit wiring.** Configure `Dockable` with custom vehicle, rigidbody and the existing framework `EnergyInterface`. No new energy adapter is justified solely by this inventory. |
| D06 | `BuildBotManager.SetupVFXConstructing`: construction materials, sounds, splash and setup | Root `VFXConstructing`, zero local offset, BZ constructor assets | Root VFX has cab-specific offset `(0,-1.76,1.4)` and three objects to disable | **Confirmed candidate: Exosuit VFX configuration.** Rebuild renderers, construction paths/bounds and object references for the custom model. Do not copy Seatruck's offsets or disabled-object list. |
| D07 | `VehicleBuilder.SetupObjects` and `InnateStorageContainer.Create`: `SeamothStorageInput.openSound/closeSound` | Generic `StorageContainer` with explicit Prawn storage-open/close events | Cab has no equivalent generic storage container identified; storage modules are separate prefabs | **Confirmed candidate: Exosuit audio.** Keep VF's own container, IDs and dimensions; copy audio references only. |
| D08 | `SetupWorldForces`: copies a donor component then overrides gravity/water depth | Underwater gravity 7, underwater drag 2; drag handling disabled | Underwater gravity 0, underwater drag 1.5; drag handling disabled | **Explicit framework configuration.** Both prove BZ `WorldForces` structure; retain custom gravity 0 underwater and intended engine/Rigidbody drag. Rebind `useRigidbody`. |
| D09 | `SetupEngine`: `SeaMoth.splashSound` | `Exosuit.splashSound` references `event:/sub/common/splash_in_and_out` | Segment splash/construction effects have different owners | **Confirmed candidate: Exosuit splash asset**, with behaviour tested for a swimming submersible. |
| D10 | `SetupCrushDamage`: crush emitter plus custom depth/damage/period | Root `CrushDamage` and `crushDamageSound` child | Root `CrushDamage` and `crushDamageSound` child | **Confirmed candidates: both.** Share the BZ crush audio asset, but keep VF health/depth/damage settings and rebind `vehicle`/`liveMixin`. |
| D11 | `SetupCollisionSound`: four `CollisionSound` sound fields from Seamoth | No `CollisionSound` component in inspected prefab | No `CollisionSound` component in inspected cab prefab | **Gap for the four-sound component contract.** Inspect BZ component availability and author mapping from validated BZ impact events; a generic `SoundOnDamage` is not an equivalent collision-speed system. |
| D12 | `SetupSoundOnDamage`: generic damage audio | Root `SoundOnDamage` references a BZ impact asset | No root `SoundOnDamage` donor identified; Seatruck has its own impact event | **Confirmed candidate: Exosuit.** Retain custom damage filtering; use its BZ asset rather than copying old SN references. |
| D13 | `SetupDamageComponents`: copies `TemperatureDamage.lavaDatabase`, then assigns VF values | BZ `TemperatureDamage` exists; **no `lavaDatabase` field** in the BZ implementation; Prawn uses 50°C, 0.2 damage/s, lava-only | No `TemperatureDamage` component in inspected cab | **Adaptation:** configure BZ `TemperatureDamage` directly; remove the SN-only data dependency. VF currently specifies 70°C, 2 damage/s, non-lava-only; retain or intentionally revise those gameplay values, not Prawn's defaults. |

### Lighting, materials, and water

| ID | Framework consumer and original requirement | BZ Exosuit finding | BZ Seatruck finding | Selection and required change |
|---|---|---|---|---|
| D14 | `SetupLights`: `LightShadowQuality` from `lights_parent/light_left` | Same relative path; `Light` plus quality component | `floodlight/light_left`, `light_center`, `light_right`, each with Light/quality component | **Confirmed candidates: both.** Exosuit has the closer hierarchy. Copy quality pairs, explicitly set `LightShadowQuality.light` to the custom light, and keep author-supplied angle/range/intensity. |
| D15 | `SetupLightSounds`: find `seamoth_light_on/off` emitters | No matching Seamoth emitter contract established | Root `SeaTruckLights.onSound/offSound` explicitly reference BZ Seatruck events | **Confirmed candidate: Seatruck audio fields.** Borrow the two `FMODAsset` references; retain VF controllers instead of copying `SeaTruckLights` with motor/relay dependencies. |
| D16 | `ModVehicle.Awake` calls `SetupVolumetricLights`: cone mesh/material and `VFXVolumetricLight` from Seamoth lights | No `VFXVolumetricLight` in inspected Prawn prefab | No `VFXVolumetricLight` in inspected cab; `dimFloodlightsOnEnter` is empty | **Gap in both vehicle prefabs.** BZ contains the VFX class and standalone volumetric assets. Author/configure the effect explicitly or defer it deliberately; it is currently an active Awake dependency, not unused code. |
| D17 | `SetupWaterClipping`: donor clip material and layer; custom proxies use Box shape | No `WaterClipProxy` in inspected Prawn prefab; glass water-fix mesh is a different mechanism | `SeaTruck/WaterClipProxy`, layer 28, `WaterClip` material, native DistanceField shape | **Confirmed candidate: Seatruck material/layer.** Keep custom Box volumes; do not copy the cab's distance-field asset. Let BZ `WaterClipProxy` initialize its shape-specific material state. |
| D18 | `ApplyGlassMaterial`: interior Seamoth glass applied to `CanopyWindows` | Interior/exterior Prawn glass materials and a water-fix mesh | Separate interior/exterior cab glass materials and water-fix mesh | **Confirmed candidate: Seatruck interior material**, with Prawn as alternative. Keep inside/outside surfaces distinct where required and validate transparency/lighting. This is a material adaptation, not a guarantee every custom mesh will render correctly. |

### UI, item templates, and compatibility

| ID | Framework consumer and original requirement | BZ evidence | Selection and required change |
|---|---|---|---|
| D19 | `HUDBuilder.BuildNormalHUD`/`BuildStorageHUD`: clone `HUD/Content/Seamoth` and bind Background/Health/Power/Temperature | `uGUI/uGUI.prefab` contains an Exosuit group with those children, including `TemperatureValue/TemperatureSuffix`; legacy Seamoth and native Seatruck groups also exist | **Confirmed candidate: Exosuit HUD group.** Update hierarchy/type assumptions and initialize VF's own HUD controller; test visibility, values, icons and layout. Do not copy vanilla controller state unchanged. |
| D20 | `HUDBuilder.BuildDroneHUD`: scanner camera HUD | BZ uGUI contains `CameraScannerRoom` | **Confirmed candidate: existing scanner-camera group.** Verify remote-control transitions and runtime instance timing. |
| D21 | `HUDBuilder.BuildVRHUD`: `VRVehicleCanvas` | No corresponding canvas/reference found in inspected BZ export | **Unresolved.** Runtime/VR support investigation required; desktop HUD proof does not establish VR support. |
| D22 | `ModuleBuilder`: PDA root and Exosuit module/arm slot templates | `GameObject/uGUI_PDAScreen.prefab` contains `Content/InventoryTab/Equipment`, `ExosuitModule1..4`, `ExosuitArmLeft/Right`, and Background/Hint/IconRect children | **Confirmed existing BZ template approach.** Retain VF slot generation and names; verify first PDA open and the runtime clone name rather than treating the asset hierarchy as proof of readiness. |
| D23 | `UpgradeRegistrar`/`VanillaUpgradeMaker`: `CloneTemplate(...SeamothElectricalDefense)` | `SeaTruckUpgradePerimeterDefense.prefab` has the generic physical upgrade shell and `engine_console_key_01` child | **Confirmed candidate: Seatruck module shell.** Replace inherited TechTag/identity/metadata through Nautilus; ensure only intended VF behaviour and recipes remain. A prefab shell does not grant Seatruck equipment compatibility. |
| D24 | `UpgradeProxy.GetSeamothBitsASAP`: installed-module key mesh at SN hardcoded path | Seatruck cab contains `engine_console_key_02_geo`; its native console maps four module slots to key meshes | **Confirmed candidate: Seatruck key mesh.** Use the resolved console mesh reference, not the SN transform path; clone/reparent/activate it for VF slots. |
| D25 | Stateful upgrade console: custom `Equipment` and slot configuration | Both BZ Prawn and Seatruck have `VehicleUpgradeConsoleInput`; Seatruck console uses four `SeaTruckModule` slots | **Retain VF console/equipment.** Borrow sound/visual configuration selectively; VF supports up to 18 custom module slots. |
| D26 | `CraftTreeHandler`: Seamoth tab icon | Existing code already falls back to `StaticAssets.ModVehicleIcon` | **Use framework icon.** No vehicle donor needed; ensure its sprite is packaged. |
| D27 | Vanilla upgrade compatibility and torpedo filters | Framework compatibility enums/registration cover ModVehicle, Seamoth, Exosuit, Cyclops; `EquipmentPatcher` accepts generic VehicleModule in Seamoth, Exosuit, or VF module slots, not Seatruck slots | **Separate BZ integration task.** Exclude or retain legacy API surfaces deliberately; add native Seatruck module compatibility only with an explicit design and tests. Audit the legacy Seamoth torpedo-module branch independently. |

## 4. Concrete prefab evidence and extraction contracts

### Energy and docking

The BZ Prawn root `EnergyMixin` starts at prefab block line **3010**, fileID **114589652054545887**. Its storage root resolves to `BatterySlot1`; its models are:

- `Exosuit/geoChildren/upgrade_geoHldr/engine_power_cell_L`, GameObject **1060945828524476**.
- `Exosuit/geoChildren/upgrade_geoHldr/engine_power_cell_ion_L`, GameObject **1220653531496868**.

The second mixin is at `Exosuit/BatterySlot2`, block line **3518**, fileID **114181586030114204**. `EnergyInterface` at line **2995**, fileID **114708180620337799**, lists both sources. The root `Dockable` at line **3274**, fileID **114901155395665742**, references that aggregator.

The Seatruck battery source components are at:

- `SeaTruck/BatteryInputLeft`, block line **3553**, fileID **114321827775029018**.
- `SeaTruck/BatteryInputRight`, block line **3665**, fileID **114842968619709538**.

Both use script GUID **858b2d2fa40210d511fe5845badcd1c4**, resolved to `BatterySource.cs`; that class derives from `EnergyMixin` and implements `IPowerInterface`. Its `UpdateConnection` registers with a nearby relay. The four power/battery sound fields on each source are null in this export. The Seatruck root `PowerRelay` is at line **2882**, fileID **114592664909728774**, and has no serialized `internalPowerSource`; the batteries establish inbound connections at runtime.

BZ `Dockable.Recharge` dispatches to its `EnergyInterface` or `PowerRelay`, not directly to an EnergyMixin. **VF already creates an EnergyInterface and populates its sources in `SetupEnergyInterface`.** Connect that existing interface to a custom vehicle's Dockable; do not introduce an adapter or adopt Seatruck's relay network unless a separate requirement establishes the need.

This only establishes component wiring: BZ Moonpool admission still filters vanilla TechTypes and its completion path classifies pose/animation/cinematics by vehicle type. Custom admission and completion need the separate adaptations described in the port design; attaching a Prawn-shaped Dockable graph does not grant full docking support.

Numeric tech values in the inspected battery arrays are **43** (PowerCell) and **4209** (PrecursorIonPowerCell). Use semantic BZ TechType names during implementation, not these numbers as a cross-game serialization contract.

The current `BatteryProxy` also applies name-based ion-cell scaling (`0.01`). Reassess that conversion for the selected BZ mesh and parent transforms; carrying it forward automatically can produce an incorrectly sized donor model.

### Storage and construction

Prawn storage is at `Exosuit/geoChildren/upgrade_geoHldr/Storage`, `StorageContainer` fileID **114463579974499585**. Its serialized dimensions are **6 x 2**, and it points to its own storage identifier/prefab root. Those are donor-specific; a VF container retains its own dimensions and identifiers.

The useful storage sound references resolve to:

| Field | BZ asset GUID | Event path |
|---|---|---|
| `openSound` | `e550f68207a76254b90a5ef3cba6cfa1` | `event:/bz/vehicles/prawnsuit/storage_open` |
| `closeSound` | `3ea290c9d0d1eba4bba66d5a79a8275b` | `event:/bz/vehicles/prawnsuit/storage_close` |

Prawn construction VFX is at block line **2839**, fileID **114168105826085154**; Seatruck VFX is at line **3122**, fileID **114271925019662038**. Both point to the BZ constructor spawn event, GUID **8d25209d570805d47b00bc75cb9039d7**, `event:/tools/constructor/spawn`. The component is only the configuration reference: framework construction paths, renderer lists, bounds, message delivery and activation order must be rebuilt/tested for the new model.

### Light and sound evidence

| Prefab location | Components | Serialized spot-light values |
|---|---|---|
| SN `SeaMoth/lights_parent/light_left` | Light, LightShadowQuality, VFXVolumetricLight; volumetric child mesh | Range 100, angle 50, intensity 1.5. |
| BZ `Exosuit/lights_parent/light_left` | Light at block 5809; quality component at 5870 | Range 40, angle 99, intensity 0.75. |
| BZ `SeaTruck/floodlight/light_left` | Light at 6923; quality component at 6984 | Range 100, angle 50, intensity 1.5. |
| BZ `SeaTruck/floodlight/light_center` | Light at 7017; quality component at 7078 | Range 100, angle 50, intensity 1.5. |

The matching ranges/angles do not establish matching behaviour: shadow settings differ, and neither BZ vehicle has the Seamoth's volumetric component. VF already sets author-provided light parameters, so donor brightness need not become the new default.

The Prawn and Seatruck `LightShadowQuality` components use quality pairs **0 -> no shadows** and **2 -> hard shadows**. `VehicleBuilder.CopyComponent` copies public fields by reflection, including the donor `light` reference. Rebind that reference to the newly configured Light; copying just the component without rebinding can make quality updates affect the donor.

The root `SeaTruckLights` component is at block **2900** and supplies:

| Field | BZ asset GUID | Event path |
|---|---|---|
| `onSound` | `cc6486d1c4e600549ae2fe414d653cbd` | `event:/bz/vehicles/seatruck/light_on` |
| `offSound` | `eeb7af0158875f44c8b22f9c6cfc004e` | `event:/bz/vehicles/seatruck/light_off` |

Copy these two asset references, not the controller: `SeaTruckLights.Update` expects a motor, relay and floodlight object and owns its own input/power logic.

### Volumetric lighting gap

The original dependency is `SeaMoth/lights_parent/light_left/x_FakeVolumletricLight`, plus its parent `VFXVolumetricLight`. BZ retains that setup on the obsolete Seamoth, but neither normal donor vehicle contains it. Separate BZ assets do exist:

- `Models/vfx/x_FakeVolumletricLight.prefab`, referencing its own square mesh/material.
- `Models/Volumetrics/Cone_24_50.asset`.
- `Models/vfx/Materials/x_AtmoLight_Cone.mat` and `x_AtmoLight_Sphere.mat`.
- `Shaders/Particles/WBOIT-FakeVolumetricLight.shader`, shader name `UWE/Particles/WBOIT-FakeVolumetricLight`.
- `Scripts/Assembly-CSharp/VFXVolumetricLight.cs`.

This supports an authored BZ effect assembled with explicit references; it does not establish a runtime prefab retrieval key or prove the standalone square effect is visually equivalent to the Seamoth cone. Treat runtime acquisition and visual tuning as a remaining task. At minimum, wire `lightSource`, `volumGO`, `volumRenderer`, `volumMeshFilter`, cone/sphere materials, angle and range to the custom instance.

### Water clipping and glass

The Seatruck WaterClipProxy is at block **26374**, fileID **114161523128174384**, on `SeaTruck/WaterClipProxy`, **layer 28**. Its native `shape: 0` means **DistanceField**, not Box. Its `distanceFieldRef` is cab-specific and should not be copied onto arbitrary custom geometry.

VF currently builds **Box** proxies (`Shape.Box == 1`). BZ's `WaterClipProxy` supports both; its initialization creates an instance material and sets `SHAPE_BOX` or `SHAPE_DISTANCE_FIELD`. Use the donor material/layer while retaining custom proxy transforms/scale and the correct shape. The material is `waterscape/Clip/WaterClip.mat`, GUID **deb0c00dc9faf394f9a0a945623ca90b**. Do not mutate the shared donor material to fix keywords globally.

Glass candidates are:

| Donor renderer path | Block | Material |
|---|---:|---|
| `SeaTruck/model/seatruck_anim/Seatruck_cabin_interior_glass_geo` | 5818 | `Models/chassis/Seatruck/Materials/Seatruck_Cabin_Glass_interior.mat`, GUID `63abc49e95c182444bd50529f7cc4d6d` |
| `SeaTruck/model/seatruck_anim/Seatruck_cabin_exterior_glass_geo` | 5621 | Exterior glass material GUID `812845c6edfdede47971358107e084c3`; renderer also contains another material slot |
| `Exosuit/exosuit_01/root/fp_Exosuit_cabin_01_glass` | 4449 | `Material/exosuit_cabin_01_glass.mat`, GUID `86b85ba9c8fabcb47994662d708c6200` |
| `Exosuit/exosuit_01/root/Exosuit_cabin_01_glass` | 4510 | `Material/exosuit_01_glass.mat`, GUID `989c4ae3bb7baed4685458750227c95e` |

These use BZ `Marmoset/Shader/Uber/MarmosetUBER.shader` (GUID **931cc98f4f13ceb4fa1f866142a43219**). Both vehicles also have `GlassExteriorWaterFix`, using a separate material/shader. That mesh is not a substitute for a WaterClipProxy volume. Reuse appropriate material assets, not glass mesh geometry unless the new model actually needs that geometry.

### Damage, physics, and environmental differences

| Field/contract | SN Seamoth | BZ Prawn | BZ Seatruck | Port implication |
|---|---|---|---|---|
| `WorldForces.underwaterGravity` | 0 | 7 | 0 | Prawn sinks by design; preserve submersible-specific values. |
| `WorldForces.underwaterDrag` | 1 | 2 | 1.5 | Choose with VF engine/Rigidbody configuration, not by donor identity. |
| WorldForces drag handling | Enabled | Disabled | Disabled | Prevent double-applying drag when adapting BZ forces. |
| Stock health | 200 | 600 | 500 | These are reference values; retain VF author-provided health. |
| `TemperatureDamage` | 70°C, 0.2 damage/s, non-lava-only; has `lavaDatabase` | 50°C, 0.2 damage/s, lava-only; no BZ `lavaDatabase` field | No component in inspected cab | Configure intended VF hazard behaviour explicitly. |
| `CollisionSound` | Present, four sound fields | Not in inspected prefab | Not in inspected prefab | Separate missing donor contract from generic damage audio. |
| Crush emitter | Seamoth-specific donor hierarchy | `Exosuit/crushDamageSound` | `SeaTruck/crushDamageSound` | Both BZ donors reference GUID `286367a61ea6ed14c9810bd7236dd063`, `event:/sub/seamoth/crush_damage`. |

Prawn `SoundOnDamage` at block **3177**, fileID **114271925019662038**, references GUID **1789b3a3c6b3c6e4ca76fb8862556828**, `event:/sub/seamoth/impact_solid_soft`. This is a serialized reference from a native BZ vehicle despite the event's legacy name. Seatruck also has its own impact event, `event:/bz/vehicles/seatruck/impact`, but that alone does not supply VF's four-speed collision sound policy.

## 5. UI and upgrade extraction notes

The BZ `uGUI/uGUI.prefab` contains both `Seamoth` and `Exosuit` HUD groups; the latter provides the required health/power/temperature child layout without a legacy-vehicle dependency. The expected path is relative to the instantiated uGUI root, not a globally available GameObject before UI startup.

BZ `GameObject/uGUI_PDAScreen.prefab` confirms the existing Exosuit-based slot templates. Retain VF's slot keys and independent Equipment instance. A Seatruck's four slots cannot replace VF's configurable layout of up to 18 module slots and arm slots.

For installed-module visuals, resolve `VehicleUpgradeConsoleInput.slots` instead of assuming the SN mesh hierarchy. The Seatruck component starts at approximately block **7350** and links `SeaTruckModule1..4` to the corresponding key meshes. One confirmed mesh renderer is `SeaTruck/model/seatruck_anim/engine_console_key_02_geo`, `SkinnedMeshRenderer` fileID **137350408777337066**, block **5082**. Preserve or deliberately convert its mesh/bone dependencies if using it as a standalone visual. The Prawn console is another reference. Never retain the donor's Equipment, storage root, vehicle, or slot state when copying visual configuration.

The upgrade-item donor `SeaTruckUpgradePerimeterDefense.prefab` is a physical prefab shell. Its name does not authorize perimeter-defense behaviour on a VF vehicle or native Seatruck compatibility for every VF module. Test the resulting item's prefab identity, pickup, crafting, slot acceptance and callbacks separately.

## 6. Retained Seamoth content and limits of the comparison

BZ includes legacy `SeaMoth.cs` and a Seamoth prefab; the class is marked `Obsolete("This is an SN1 Vehicle, not used in BZ", false)`. The inspection also found that the legacy BZ prefab is not identical to SN: for example, the SN DistanceFieldProxy/WaterClipProxy donor was not found in the BZ Seamoth component inventory. Presence of some familiar child meshes does not prove all original framework lookups work.

Use this legacy prefab as comparison evidence or an explicitly temporary, tested fallback. Do not make the BZ framework's required initialization depend on it. This inventory covers direct Seamoth donor consumers and adjacent UI/item boundaries; it does not certify every existing Harmony patch, creature interaction, submarine interior, drone, torpedo or third-party feature.

## 7. Recommended implementation and validation order

1. **Donor resolver smoke test:** load the stock BZ Exosuit and Seatruck through supported game/Nautilus prefab APIs. Inventory the required component references at runtime and leave vanilla instances unchanged. Do not paste AssetRipper file IDs into runtime lookup code.
2. **Functional setup:** adapt energy/battery visuals, construction VFX, storage audio and generic physics/health/damage wiring. Preserve the existing EnergyInterface aggregation and add correctly configured Dockable state.
3. **Presentation:** use Exosuit light quality settings, Seatruck light sounds/glass/water clip material, and a controlled BZ HUD clone. Author or explicitly defer volumetric lighting rather than leaving the existing Awake path dependent on Seamoth.
4. **Item/console integration:** replace the upgrade shell/key mesh, retain VF equipment ownership, and validate module install/remove/save. Keep native Seatruck compatibility separate.
5. **Donor lifetime and ownership:** retain one correctly owned donor request/handle per required prefab for as long as borrowed shared FMODAsset/material/mesh references are used. Confirm the selected game/Nautilus API's actual ownership semantics; caching a raw Unity object reference does not establish Addressables ownership. If a handle must be released earlier, explicitly establish independent ownership of every needed asset under that API before release. Verify no instance component points at the donor's Rigidbody, Light, renderer, storage root, EnergyInterface, Equipment or transform. Release instance-owned materials/models when their owners are destroyed, and release donor handles only after dependents are gone. Verify a second world neither invalidates borrowed assets nor multiplies persistent donors.
6. **Gameplay gates:** normal construction; power depletion/replacement/charging; light toggle and quality changes; above/below-water clipping; glass from both sides; damage and repair; PDA first-open; save/load and docked reload. Test normal Prawn/Seatruck behaviour afterwards.

For each row D01–D27, record the runtime result and selected owner before marking it implemented. Static donor availability is an implementation starting point, not a completed compatibility claim.

## 8. Source map

Under each game's `GameFiles~/ExportedProject/Assets/`:

- `AddressableResources/WorldEntities/Tools/SeaMoth.prefab` (both games), `Exosuit.prefab`, `SeaTruck.prefab` (BZ).
- `Scripts/Assembly-CSharp/BatterySource.cs`, `EnergyMixin.cs`, `EnergyInterface.cs`, `Dockable.cs`, `PowerRelay.cs`, `WorldForces.cs`, `VFXConstructing.cs`, `TemperatureDamage.cs`, `WaterClipProxy.cs`, `SeaTruckLights.cs`, `LightShadowQuality.cs`, `VFXVolumetricLight.cs`.
- `uGUI/uGUI.prefab`, `GameObject/uGUI_PDAScreen.prefab`.
- `AddressableResources/WorldEntities/Tools/SeaTruckUpgradePerimeterDefense.prefab`, `SeamothElectricalDefense.prefab`.
- Material/shader/prefab paths listed in the evidence sections above.

Framework code beneath `Assets/Mods/VehicleFramework_BZ/Scripts/`:

- `VehicleBuilding/VehicleBuilder.cs`, `BuildBotManager.cs`, `HUDBuilder.cs`, `ModuleBuilder.cs`.
- `VehicleChildComponents/BatteryProxy.cs`, `UpgradeProxy.cs`, `InnateStorageContainer.cs`.
- `Assets/VanillaVehicleHelpers.cs`; `ModVehicle/ModVehicle.cs`.
- `Admin/UpgradeRegistrar.cs`, `VanillaUpgradeMaker.cs`, `CraftTreeHandler.cs`; `Patches/EquipmentPatcher.cs`.

No runtime source, game export, prefab, or manifest was changed to produce this inventory.
