# Oversized power-cell model during Odyssey construction

## Evidence

The supplied screenshot shows a power cell covering the vehicle. The unchanged Odyssey plugin's Batteries getter targets `Proxies/Battery_1_Proxy` through `Battery_4_Proxy` and `Proxies/BackupBattery_1_Proxy`. Read-only inspection of the installed Odyssey bundle shows that these transforms have unit local scale and **100× inherited scale**.

The original SN Seamoth's normal cell mesh has local bounds of about 0.00304×0.00304×0.00671 units. The original framework copies it at unit scale, relying on vehicle authors' proxy scaling. Its ion cell mesh uses a different unit convention, handled by the original framework's 0.01 multiplier.

The BZ Prawn donor's normal cell mesh has bounds of about 0.307×0.304×0.659 metres, with unit transform scales through its hierarchy. Copying that model at unit scale under Odyssey's 100× proxy produces a cell about **65.9 metres long**. The ion donor has the same unit convention and would be about 67.2 metres long.

## Correction

BatteryProxy normalizes the copied BZ Prawn models to 0.01 local scale, matching the existing framework proxy convention. It does not modify the vehicle's authored transforms, mutate the donor mesh, rename proxy fields or change the public coroutine/API.

An Editor regression invokes the existing GetSeamothBitsASAP coroutine with normal/ion donor meshes matching the measured bounds. Under a 100× proxy, the generated model bounds are 0.659/0.672 metres. Cell TechTypes, initial visibility, donor transforms and author transforms are unchanged.

Read-only evidence and test results are in `Temp/OdysseyVisualInspection.txt`, `Temp/PrawnBatteryTransforms.json`, `Temp/InspectOriginalCellMesh.py` and `Temp/BatteryProxyScaleValidation.txt`.

## Separate fabricator error

The same game log contains a NullReferenceException in Submarine.SpawnFabricator. The exported BZ Fabricator prefab has its SkyApplier on the `submarine_fabricator_01` child, rather than the root. The private coroutine now searches the child hierarchy, including inactive children, before enabling that component. The public interface and serialized fields are unchanged.

The framework compiles with zero errors. Rebuild/deploy the framework and construct a fresh Odyssey to verify the in-game result; the game installation and saves were not changed during these checks.
