# Below Zero cockpit pose and canopy glass

## Submarine piloting

BZ's `MainCameraControl.OnLateUpdate` places `cameraUPTransform` at the player's `animatedCameraOffset`. The existing `Submarine.BeginPiloting` entered locked piloting without starting its existing `SitDownInChair` coroutine. BZ's legacy Cyclops/Seamoth animator states contain no motion clips; those parameters cannot supply the missing seated pose.

`Submarine.BeginPiloting` now requests the existing chair pose, and `StopPiloting` requests its matching stand-up transition. BZ retains real clips for both transitions and the seated idle. No seat transforms, player pivots, camera hierarchy, vehicle-facing members or serialized fields were changed.

An Editor validation rebuilt the 112-transform BZ player animator hierarchy from the exported `Main.unity` scene and sampled BZ's actual `chair_sitting.anim`. The animated camera anchor, relative to the animator root, changed from `(0, 1.7566, -0.0987)` to `(0, 0.1000, -0.1500)`. This explains the apparent upward displacement without requiring a hard-coded player offset. This sampling test does not replace testing the complete piloting lifecycle in game.

## Canopy material

The original framework applied Seamoth interior glass to the vehicle's declared canopy renderers. The port's Seatruck interior material used a much clearer tint (alpha approximately 0.106 versus 0.466), different Fresnel settings, and weighted transparency (`WBOIT`).

The port now clones the BZ Seatruck material, retaining the native BZ shader, and restores the original framework donor's tint, Fresnel, specular intensity, shininess, conventional `MARMO_ALPHA` variant, render queue 3000, mode and blend factors for all passes. The game-owned donor material is not modified. The cached clone is shared by the framework canopy renderers.

The original framework deliberately disables declared canopy objects while the player is inside, then enables them on exit. That behavior remains unchanged.

## Validation

- Release compiler: zero errors.
- Unity Editor material validation: clone ownership, unchanged donor, native shader retained, original tint/render queue and all blend factors verified.
- Actual BZ chair animation sampled against the exported player skeleton as described above.
- Unchanged Odyssey binary: all referenced framework members and 45 overrides resolve.
- Serialization audit: 225 public/serialized field candidates checked, no contract changes.

Temporary harness and reports are retained under `Temp/CockpitValidationSource` and `Temp/VehicleCockpitValidation.txt`. The test assets were removed from `Assets` after validation.

After building and deploying, check glass from outside above and below water, then pilot, stop, re-enter and leave the Odyssey. Confirm seated camera placement and standing movement recover correctly. Actual water/transparency rendering and full live animation transitions remain in-game checks.
