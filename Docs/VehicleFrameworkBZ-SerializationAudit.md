# Serialization and contract audit

The port must preserve existing framework field layouts, serialized names, public signatures and UnityEvent objects. Avoid cleanup refactors during the BZ conversion. Where a game API differs, keep the author-facing framework contract and adapt the BZ call underneath it where practical.

## Confirmed spawn failure

The game log's first construction error is `ModVehicle.SetName -> Odyssey.Awake`, followed by `HullName -> Submarine.SubConstructionBeginning`. Odyssey's unchanged Awake calls SetName **before** base.Awake. An initial port change replaced the inherited SN `subName` field with a non-serialized property, losing its prepared-prefab reference during cloning. That prevented Odyssey's Awake from reaching base initialization.

Restored the original **public SubName subName** field contract, provided on ModVehicle because BZ's Vehicle no longer declares it. The original direct field accesses in paint/name code are restored. No replacement property or lazy cache is used. The inherited SN **public VFXConstructing vfxConstructing** and **protected bool constructionFallOverride** contracts are also restored with their original visibility.

## Other corrections

- The new BZ collision-group adapter's `GameObject[] models` now has SerializeField, so cloning retains and remaps its model references. The existing author-facing CollisionModel array contract remains unchanged; BZ's native single-object field still requires the adapter.
- BatteryProxy and UpgradeProxy retain their original public Awake and GetSeamothBitsASAP methods and existing public fields. Their coroutine owner is again SessionManager. A one-frame deferral allows Create to finish assigning references after AddComponent invokes Awake. The legacy method name is retained even though its implementation uses BZ donors.
- Restored public docking-patch class visibility, the original public docking-bay list and unchanged public helper signatures where the BZ API allows it. SN-only patch targets and changed native parameter types remain game-port adaptations.
- ModVehicle exposes a virtual Undock(Player, float) compatibility method because BZ's Vehicle method is non-virtual. Drone's original public override is restored, and the native BZ hook dispatches through the framework virtual method. Custom overrides are no longer bypassed.
- ColorPicker keeps the existing cloned UnityEvent instances and serialized targets. Vanilla persistent callbacks are disabled through SetPersistentListenerState rather than replacing the events. The original intent of clearing the vanilla callbacks and adding framework listeners is retained.

Existing upstream auto-properties and other unrelated source patterns were left unchanged.

The remaining MainPatcher input-field changes are internal, non-serialized state adapting Nautilus's SN-only custom GameInput registration to BZ key bindings. They are not prefab fields. BZ donor substitutions, changed native docking parameter types, and removal of patches for absent SN methods remain necessary game-port changes.

## Verification

- Normalized diff audit against `Temp/VehicleFrameworkBZ.PortBefore.json`, excluding the intentional namespace restoration from the comparison.
- Compared **225** non-static public or explicitly serialized field candidates declared in the installed original framework with the rebuilt BZ framework: no missing or changed field names, types, visibility or serialization eligibility. Compiler-generated state machines and enums are excluded. This declaration comparison is separate from the manually inspected inherited SN game fields above.
- Unity clone regression: public name and construction references bind to the clone's own components; naming works before base Awake; the source template is unchanged.
- Collision adapter regression: cloned array references remap to cloned objects, and dock/undock toggles affect only clone objects.
- UnityEvent regression: persistent callback targets remain in the same event while disabled, and replacement runtime listeners work.
- Virtual-dispatch regression: the BZ native undock hook invokes a custom ModVehicle override; Drone retains that override contract.
- Public proxy method availability checked through reflection.
- Framework compilation: zero errors. Odyssey's unchanged binary references and virtual overrides are checked again against the rebuilt output.

Audit scripts, test source and results are retained under Temp. The game installation and saves are unchanged. Rebuild/deploy the framework and retry a fresh Odyssey construction; the observed cylinder appearance still needs in-game confirmation after the initialization failure is removed.
