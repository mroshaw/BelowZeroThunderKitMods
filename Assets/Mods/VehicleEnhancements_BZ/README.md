# Vehicle Enhancements BZ

**Super-cool enhancements for your Seatruck, Prawn Suit and Snowfox.**

![Vehicle Enhancements BZ](./media/SeaTruckUi.png)

This mod adds some super-cool enhancements to the standard base game vehicles in Below Zero. The list of enhancements is growing, and will continue to grow with your feedback and suggestions!

> **IMPORTANT!** This mod was previously published as 'Seatruck Enhancements BZ'. If you have the old mod installed, you must remove it before installing this new one! You'll get a warning displayed when you launch the game if this is the case, but the enhanced features won't be available until you remove the old mod.

## Features

The mod currently adds these features, with many more to come in future updates.

### Available in all vehicles

- A **speedometer** in the in-game HUD, showing forward speed in metres per second.
- A **Vertical Speed Indicator (VSI)**, showing the rate of ascent or descent in metres per second.
- A **Horizontal Situation Indicator (HSI)**, showing the pitch and roll of the vehicle in degrees.
- A configurable **reversing sound**, so that ocean inhabitants can get out of the way as you're backing up.
- A **time-of-day indicator** showing the passage of day into night, alongside a **digital clock** showing the current game time.
- A **weather indicator** showing the current surface weather conditions. Useful if you're diving down into the depths and want to know what the weather's like on the surface!

### Available in the Seatruck only

- A **reversing camera**, so that you can back up the Seatruck safely.
- An ability to **build anything anywhere** within the Seatruck!

### Vehicle Framework BZ support

With **Vehicle Framework BZ 2.0.7 or later** installed, custom vehicles also receive the speedometer/VSI, HSI, time/weather display, reversing voice and beeps. Indicators appear in the framework's normal and storage HUDs while you control the vehicle, and hide when you stop piloting or walk inside it.

Each registered custom vehicle type gets its own options section and saved settings. **Apply layout to all custom** copies instrument locations, position offsets and scales to the other custom vehicle profiles; their feature toggles and sounds stay independent. Newly registered types appear when you reopen mod options.

Vehicle Framework BZ is optional. Custom vehicle enhancements currently support monitor play only, matching Enhanced Vehicles SN. The reversing camera and build-inside features remain Seatruck features.

## Want more features?

Let me know by creating a post, and I'll do my best to add them!

## How to use it

The mod works entirely based on the settings in mod options. There are no "in-game" controls or changes to worry about.

**A note on "Build inside":** if you build objects that consume power, such as a battery charger, inside the Seatruck, that object *will* consume power from the Seatruck. If you subsequently toggle off the "Build inside" option, objects that you've built will remain where they are, but will no longer consume power from the Seatruck.

## Options

Open Options > Mods and expand **Vehicle Enhancements BZ**. Settings are grouped beneath standard **Seatruck**, **Prawn Suit**, **Snowfox**, and **General** subheadings. Only the main mod heading collapses. Existing saved settings are retained.

Every instrument and the Seatruck reversing camera has a **Location** selector: Left, Center or Right. Horizontal and vertical adjustments offset the control from its selected location; positive values move right and up. UI Scale sets its size and inherits the game's HUD scaling. Defaults and slider resets reproduce the previous BZ layouts, including vehicle-specific speedometer offsets. Changing the camera location, position or scale triggers its temporary preview while the menu is open.

- **Speedometer:** toggle on to enable the speedometer and VSI enhancement.
- **HSI:** toggle on to enable the Horizontal Situation Indicator, showing the pitch and roll of the vehicle.
- **Time and weather:** toggle on to enable the time of day and weather indicators on the left side of the HUD.
- **Reversing voice:** select a spoken voice audio clip to play when the vehicle is reversing. Select "None" to disable reversing voice audio.
- **Reversing beeps:** toggle on to enable a "beep beep beep" audio when the vehicle is reversing. Can be used in addition to the reversing voice option.
- **Reversing camera (Seatruck only):** toggle on to enable the reversing camera on the Seatruck.
- Options to **tweak the position and UI scale** of the new indicators, which works alongside the "UI Scaling" accessibility options in the game allowing you to fine tune the HUD for each vehicle.

There are also some global settings that affect all vehicles:

- **Reversing audio volume:** use to increase or decrease the volume of the reversing audio.
- **Detailed logging:** only enable this if you have an issue and want to provide useful logging when reporting a bug.

## Installation and Dependencies

> **IMPORTANT!** This mod needs the latest versions of [Tobey's BepInEx Pack](https://www.nexusmods.com/subnauticabelowzero/mods/344) and [Nautilus BZ](https://www.nexusmods.com/subnauticabelowzero/mods/373) (version 1.0.0-pre.50 or later), and only works with the 2025 patch and later game versions.

- **With Vortex:** use the latest version of Vortex and the [Subnautica Below Zero Support extension](https://www.nexusmods.com/site/mods/203), then let Vortex do its thing.
- **With the OpenMods Manager:** install the mod from the manager.
- **Manual installation:** unzip the mod into `<gamefolder>\BepInEx`.

## Playing Subnautica?

Vehicle Enhancements is also available for [Subnautica](https://www.nexusmods.com/subnautica/mods/4194)!

## Source Code

All of my mods are open source, and you can find the full source code in my [Below Zero Mods GitHub Repository](https://github.com/mroshaw/BelowZeroThunderKitMods).

## Attribution

- Speedometer graphics by Olusola Olaoye as part of [In Game UI](https://assetstore.unity.com/packages/2d/gui/icons/in-game-ui-251863).
- Thanks to Kallie for the amazing [SnPdaVoice](https://github.com/32Kallies/SnPdaVoice) tool, used to generate the voice audio.
- Beep audio provided by [backing up beep](https://pixabay.com/sound-effects/city-backing-up-beepwav-14889/), by freesound_community.
- Dials and HSI overlays by Oyedoyin from their [Silantro Helicopter Simulator Toolkit](https://assetstore.unity.com/packages/tools/physics/silantro-helicopter-simulator-toolkit-142612) Unity asset.

## Want to make your own mods for Subnautica?

If you'd like to try making your own mods for the Subnautica games, why not start with my [Beginner's Guide to Modding Subnautica](https://mroshaw.github.io/Subnautica/)? The guide covers all of the basics and includes a step-by-step walkthrough of your first mod!
