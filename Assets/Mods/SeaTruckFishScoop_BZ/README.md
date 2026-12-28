# Seatruck Fish Scoop BZ

**Stop squishing innocent fish. Scoop them up instead!**

![Seatruck Fish Scoop BZ](./media/FishScoopUpgradeFabricator.png)

Do you regularly find yourself on a deadly rampage, mowing down innocent Hoopfish in your Seatruck? Feel bad? Well, you bloody well should do! Or maybe you just really need some fuel for that shiny new bioreactor?

This mod adds a "Seatruck Fish Scoop" upgrade module that, when enabled, acts like an underwater vacuum, slurping up innocent fish and depositing them into any attached Seatruck aquariums. You can then collect fish from the aquariums as normal, purge the contents into open water, or even automatically refill base bioreactors! The module can also be configured to automatically eject scooped fish if attached aquariums are full.

## Features

- **A new Seatruck upgrade** in the Upgrade Workbench: the "Seatruck Fish Scoop".
- **Scoop while you're away.** The scoop can be tweaked to work even when you're not piloting the Seatruck.
- **Catch and release.** Use your catch to top up nearby bioreactors, or just release the fish back into the wild.

## How to use it

Using the mod is easy, and follows the same process as existing Seatruck upgrades:

1. Craft the Seatruck Fish Scoop upgrade in the Upgrade Workbench.
2. Install it in a Seatruck as you would any other upgrade.
3. Select it using the 1-4 key for the slot it's installed in.
4. Press the configured primary action once to toggle the scoop, or hold it to purge all aquariums.

If you purge aquariums while close to base bioreactors, aquarium stock will be automatically transferred until they are at capacity.

## Options

Go into Options > Mods, where you can tweak some settings:

- **Scoop While Static:** if enabled, fish bumping into the Seatruck while it's static will be scooped. If disabled, the Seatruck must be moving to scoop.
- **Only Scoop While Piloting:** if enabled, you must be inside and piloting the Seatruck for fish to be scooped. If disabled, and "Scoop While Static" is enabled, fish can be scooped while you are away from the Seatruck.
- **Release Failed Scoop Fish:** if enabled, fish will be safely ejected if there is no room in attached aquariums. If disabled, fish will be damaged just as they are if you hit them without the scoop.
- **Bioreactor Range:** bioreactors within this range when you purge the aquariums will receive the purged fish, until they are at capacity. Fish will be distributed across multiple bioreactors, if more than one is within range.
- **Show Alerts:** show or hide the "Scoop enabled/disabled" alerts.
- **Detailed logging:** only enable this if you have an issue and want to provide useful logging when reporting a bug.

## Installation and Dependencies

> **IMPORTANT!** This mod needs the latest versions of [Tobey's BepInEx Pack](https://www.nexusmods.com/subnauticabelowzero/mods/344) and [Nautilus BZ](https://www.nexusmods.com/subnauticabelowzero/mods/373) (version 1.0.0-pre.50 or later), and only works with the 2025 patch and later game versions.

- **With Vortex:** use the latest version of Vortex and the [Subnautica Below Zero Support extension](https://www.nexusmods.com/site/mods/203), then let Vortex do its thing.
- **With the OpenMods Manager:** install the mod from the manager.
- **Manual installation:** unzip the mod into `<gamefolder>\BepInEx`.

You can see how to install and use the mod in this video:

[Watch the Seatruck Fish Scoop BZ video on YouTube](https://www.youtube.com/watch?v=k3IrTAR-9Kw)

## Source Code

All of my mods are open source, and you can find the full source code in my [Below Zero Mods GitHub Repository](https://github.com/mroshaw/BelowZeroThunderKitMods).

## Attribution

Full credit to DaWrecka for the idea!

## Want to make your own mods for Subnautica?

If you'd like to try making your own mods for the Subnautica games, why not start with my [Beginner's Guide to Modding Subnautica](https://mroshaw.github.io/Subnautica/)? The guide covers all of the basics and includes a step-by-step walkthrough of your first mod!
