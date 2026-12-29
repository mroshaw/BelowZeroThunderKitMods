# Player collision during pilot entry

The Odyssey could receive engine thrust but jerk against invisible collision geometry. Disabling its Rigidbody's `detectCollisions` allowed movement, confirming collision interference rather than a thrust or waterline failure.

The framework's `PlayerControllerPatcher.HandleUnderWaterStatePrefix` contained a concrete lifecycle bug:

1. `Submarine.BeginPiloting` calls `ModVehicle.BeginPiloting` before setting `isPilotSeated`.
2. Native `Vehicle.EnterVehicle` calls `Player.EnterLockedMode`, which disables `PlayerController` and both player motors/colliders.
3. `Vehicle.EnterVehicle` then calls `PlayerController.ForceControllerSize`.
4. The framework prefix still sees an unseated submarine pilot and unconditionally enables the ground motor and its CharacterController.

That can leave Robin's CharacterController colliding with the cockpit during piloting. Turning off the vehicle's collision detection masks the problem and is not the permanent fix.

The prefix now enables the active motor only when `PlayerController.enabled && !PlayerController.knockback`, matching BZ's native `HandleControllerState`. Disabled pilot controllers remain disabled during resizing; enabled interior walking keeps ground collision. No collision meshes, public/protected contracts or serialized fields changed.

## Validation

- Standalone ThunderKit-configured Roslyn compilation: zero errors.
- Independent source review confirmed the entry/resize sequence and matching native guard.
- A temporary regression harness covers disabled pilot entry, enabled interior walking, knockback and the native outside-vehicle path using real BZ motors. It could not run: the headless Unity Editor reported that no valid license was activated. No runtime test pass is claimed.
- Compiler output, harness source and licensing log are under `Temp/ControllerCollisionValidation`. Temporary test assets were removed from `Assets` after the attempt.

After rebuilding/deploying, restore the Odyssey Rigidbody's `detectCollisions` to `true`. Enter, move, steer, stop piloting and walk inside; then exit and re-enter. The pending Unity Explorer test should target the player's CharacterController specifically, since its ground collider is separate from the swimming Rigidbody/capsule.
