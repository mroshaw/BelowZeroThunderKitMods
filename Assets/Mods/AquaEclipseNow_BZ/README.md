# Aqua Eclipse Now BZ

**Why wait for the next solar eclipse? Skip straight to it!**

![Aqua Eclipse Now BZ](./media/EclipseNow.png)

This mod adds new console commands to accelerate time to the next solar eclipse event, or to let you know when it's due.

> **WARNING!** Using the **eclipse now** command skips actual game time. In doing so, you may miss or trigger in-game events that impact your playthrough!

## How to use it

Open the command prompt (usually via the tilde ~ key on your keyboard) and enter one of these commands:

- **eclipse now:** skips time to the next eclipse event in game time.
- **eclipse next:** shows you when the next eclipse event is due to occur in game time.

## Options

Go into Options > Mods, where you can tweak some settings:

- **Time Before Eclipse:** the "eclipse now" command will forward game time to this many seconds before the next eclipse.
- **Time Skip Duration:** the time taken to smoothly transition from the current time to the time of the next eclipse.

The mod works by running a simulation of the game time and sky managers to find the point where an eclipse occurs. The results depend on the accuracy of the simulation, which you can tinker with using these options:

- **Simulation Iterations:** the higher the number, the longer the mod will look for an eclipse.
- **Simulation Time Step:** the lower the number, the more checks the mod will do at shorter time intervals, to find a more accurate time for the eclipse.
- **Simulation Threshold:** an eclipse occurs when the planet obscures the sun. Each iteration calculates how much of the sun is obscured, as a value between 0 and 1, and the simulation ends when this value reaches the threshold. The closer the threshold is to 1, the more likely you'll get a "total eclipse" rather than a partial one.

## Installation and Dependencies

> **IMPORTANT!** This mod needs the latest versions of [Tobey's BepInEx Pack](https://www.nexusmods.com/subnauticabelowzero/mods/344) and [Nautilus BZ](https://www.nexusmods.com/subnauticabelowzero/mods/373) (version 1.0.0-pre.50 or later), and only works with the 2025 patch and later game versions.

- **With Vortex:** use the latest version of Vortex and the [Subnautica Below Zero Support extension](https://www.nexusmods.com/site/mods/203), then let Vortex do its thing.
- **With the OpenMods Manager:** install the mod from the manager.
- **Manual installation:** unzip the mod into `<gamefolder>\BepInEx`.

## Playing Subnautica?

Aqua Eclipse Now is also available for [Subnautica](https://www.nexusmods.com/subnautica/mods/2795)!

## Source Code

All of my mods are open source, and you can find the full source code in my [Below Zero Mods GitHub Repository](https://github.com/mroshaw/BelowZeroThunderKitMods).

## Want to make your own mods for Subnautica?

If you'd like to try making your own mods for the Subnautica games, why not start with my [Beginner's Guide to Modding Subnautica](https://mroshaw.github.io/Subnautica/)? The guide covers all of the basics and includes a step-by-step walkthrough of your first mod!
