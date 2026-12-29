# Binary compatibility with existing vehicles

The BZ fork preserves the original framework identity so existing vehicle plugins can be tested without recompiling them:

- Assembly file/name: `VehicleFramework.dll` / `VehicleFramework`.
- Assembly version: `1.0.0.0`.
- Root namespace: `VehicleFramework`, including its original subnamespaces.
- BepInEx GUID remains `com.mikjaw.subnautica.vehicleframework.mod` and plugin version remains separate from the assembly version.

The Unity folder, asmdef asset filename and ThunderKit manifest remain `VehicleFramework_BZ`. Their GUIDs are unchanged, so manifest staging and merge references continue to resolve. ThunderKit reads the assembly name from the asmdef and now produces `VehicleFramework.dll` inside the existing `VehicleFramework_BZ` deployment folder, alongside its runtime assets.

Use the normal full Build and Deploy pipeline when replacing the previous port build. Its deployment directory replacement removes the earlier `VehicleFramework_BZ.dll`; both builds should not be installed together. No installed vehicle DLL is rewritten by this change.

## Odyssey audit

The installed, unchanged `OdysseyVehicle.dll` was checked against the restored BZ framework, the installed BZ game assemblies and BZ Nautilus. All references resolved:

| Reference group | Checked |
| --- | ---: |
| Framework types | 23 |
| Framework members | 59 |
| Game types, including firstpass | 9 |
| Game members, including firstpass | 10 |
| Nautilus types | 1 |
| Nautilus members | 2 |
| Virtual overrides with matching inherited slots | 45 |

Standalone compilation and Unity Editor compilation pass. An isolated ThunderKit pipeline compiled the restored assembly, staged it and merged the shared tools dependency into `VehicleFramework.dll`. The member/override audit also passes against that final merged output, whose identity remains `VehicleFramework, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null`.

Unity's Editor CLR also successfully loaded all 13 types from the unchanged installed Odyssey DLL against the restored framework. This reflection check does not instantiate the plugin or prove vehicle registration and gameplay.

Local audit tooling and evidence are in `Temp/AuditOdysseyCompatibility.ps1` and `Temp/VehicleFrameworkBinaryCompatibility`. Compilation/staging/merge tests write only to Temp; game deployment was not performed.

## Practical limits

Preserving identity and matching APIs addresses the observed missing-assembly failure. It does not establish that every existing vehicle works in BZ. Plugins can make direct calls to SN-only game APIs or assume SN world locations, effects, prefab hierarchies and gameplay behaviour. Audit those plugins individually and adapt the framework where practical; some vehicle-specific behaviour may still require porting.

The game log now confirms registration of unchanged Odyssey, including its TechType, ping and constructor blueprint. The following late-load task exposed a BZ scanner analytics null dereference; see [the fix and regression test](VehicleFrameworkBZ-ScannerAnalytics.md). After rebuilding, confirm the late-load task completes, per-vehicle configuration and the constructor entry appear, then test spawning/construction/piloting before docking and saving.
