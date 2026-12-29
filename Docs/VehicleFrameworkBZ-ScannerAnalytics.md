# Late-load scanner analytics crash

The game log confirms that the unchanged Odyssey plugin now registers its TechType, ping and constructor blueprint successfully. A subsequent framework late-load task fails with:

```text
CraftingAnalytics.OnLockedChange
PDAScanner.NotifyAdd
PDAScanner.Add
VehicleFramework.MainPatcher.SetWorldLoaded
```

## Cause

The framework adds a zero-progress partial scanner entry for each registered vehicle blueprint. A vehicle blueprint need not itself have scanner EntryData; fragment scanning metadata and blueprint unlock registration are separate.

The original SN CraftingAnalytics.OnLockedChange supports that arrangement by using the entry's own TechType when scanner metadata is absent. BZ instead dereferences `PDAScanner.GetEntryData(entry.techType).blueprint` unconditionally. Odyssey's scanner metadata is absent, so the notification throws after PDAScanner has added the partial entry.

## Fix

CraftingAnalyticsPatches restores the SN fallback for registered framework vehicle types with no scanner metadata. Active analytics queues the vehicle's TechType once and skips the unsafe BZ handler. Inactive analytics does not queue anything. Entries with valid scanner metadata and unregistered types retain the native BZ path.

The framework's existing partial-entry and blueprint visibility behaviour is preserved. This does not force-unlock vehicles, create synthetic scanner definitions or require changing Odyssey.

## Verification

- Framework compilation: zero errors.
- Unity Editor regression test reproduced the native NullReferenceException through the actual PDAScanner.Add notification.
- Applying the Harmony patch made that same call succeed, retaining the partial scanner entry and queuing the vehicle analytics update.
- Duplicate notifications, inactive analytics, valid scanner metadata and unregistered types were checked.
- The test restored scanner static state, removed its registry entry and unpatched its temporary Harmony instance on completion. Game files and saves were not changed.

Evidence and the temporary harness source are retained under `Temp/VehicleFrameworkBinaryCompatibility`. Rebuild/deploy the framework and restart BZ to verify the late-load task in game.
