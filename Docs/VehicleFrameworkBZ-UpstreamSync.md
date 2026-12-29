# Vehicle Framework BZ upstream sync

Updated: 29 October 2026.

Applied upstream range: `2952738` → `f4d5c58` (Vehicle Framework 2.0.9), from the local SN checkout at `SubnauticaThunderKitMods/GameFiles~/ExternalMods/VehicleFramework`.

## Incorporated changes

- Added the default-enabled compatibility-check option and upstream guard around compatibility warnings. The final upstream revision still includes the autosave warning; an earlier commit temporarily disabled it.
- Removed the half-second arm IK delay on leaving submarine and submersible pilot seats, matching the upstream PDA-handling fix.
- Updated the BZ stable plugin version to `2.0.9.0`, retaining the runtime assembly identity and BZ build conventions.
- Updated all 36 existing localization files to the upstream content, including unified keys and translations. Existing Unity metadata is preserved.

Upstream moved localization into its project and added an MSBuild deployment copy. BZ already stages its mod-root `Localization` folder through ThunderKit, so no folder move or build-project change is needed. The upstream SN repository README does not replace BZ's README.

The previous BZ steering fix, chair animations, game API adaptations, serialized assets and other source files are unchanged by this sync.

## Validation

- Full Editor and runtime compilation: zero errors.
- Compatibility checks: enabled warnings, disabled checks without registry access, and exception reporting pass in an isolated harness using the production checker.
- All localization files match upstream semantically, have 112 matching keys and no duplicate keys. No BZ source references a removed localization key.
- Existing framework declarations and serialization attributes are unchanged, apart from the new upstream option on the internal config class. Assembly identity is preserved.
- Unchanged Odyssey binary resolves 23 framework types, 59 members and 45 inherited virtual overrides.
- Before/after hashes limit mod changes to five C# files and 36 localization files; other source, assets and Unity metadata are unchanged. Concurrent BZ README edits were preserved.

Evidence and snapshots are in `Temp/VehicleFramework209Validation`. Build outputs are in `Temp/VehicleSteeringValidation/{Editor,Runtime}`. Game deployment and in-game PDA/seat-exit checks were not performed.
