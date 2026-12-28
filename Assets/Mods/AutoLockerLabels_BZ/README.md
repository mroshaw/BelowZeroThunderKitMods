# Auto Locker Labels BZ

**Fill your lockers, and let the labels look after themselves.**

![Auto Locker Labels BZ](./media/AutoLabelScreenshot.png)

This mod automatically generates locker labels based on the items stored within. For example:

- **All 'Copper' items:** the locker label will be 'COPPER'.
- **'Copper' and 'Titanium' items:** the locker label will be 'METALS'.
- **'Coffee' and 'Hoopfish':** the locker label will be 'FOOD'.
- **Lots of different items:** the locker label will be 'MIXED'.

Categories are fully customisable, and support custom items added by other mods. You can find details of all the categories and item mappings in [this document](https://github.com/mroshaw/BelowZeroThunderKitMods/blob/main/Assets/Mods/AutoLockerLabels_BZ/CATEGORIES.md).

To make sure you get the most out of the mod, it also adds a customisable label to the larger, freestanding locker, with the same UI controls as the small locker, including the colour selector.

Auto labelling is available on large freestanding lockers, wall lockers and waterproof lockers.

![Auto Locker Labels BZ](./media/LabelExample.png)

## Features

- **Customisable labels** on freestanding lockers, which work in the same way as the wall lockers.
- **A new toggle button** within the existing locker UI, to turn automatic labelling on or off.
- **Labels and toggles are saved** with your game.
- **Fully customisable categories** and item mappings, including items added by other mods.
- **A mod option** to tweak how the automatic naming works.

## How to use it

Interact with a locker label as you would normally, and use the new toggle control to turn automatic labelling on or off.

### Large lockers

![Auto Locker Labels BZ](./media/LargeLockerGuide.png)

### Wall lockers

![Auto Locker Labels BZ](./media/WallLockerGuide.png)

### Waterproof lockers

![Auto Locker Labels BZ](./media/FloatingLockerGuide.png)

## How to customise categories

You can view, amend, add and remove categories, and change which items belong to them, via the Options > Mods menu. Under the "Auto Locker Labels" heading, you'll see a "Configure Categories" button. Click this to access the customisation UI.

![Customising categories](./media/CategoryCustomisationScreenshot.png)

The UI itself is self-explanatory, but do create a post if you're unsure. When clicking the "Add TechType" button to add items to a category, you can use the "Custom Only" checkbox to show items added by other mods.

![Adding items to a category](./media/AddTechTypesScreenshot.png)

This makes it really easy to categorise custom items from your other mods.

If you'd like to see more categories, or change the ones that are there, please do leave a post and I'll do my best to accommodate!

## Options

Go into Options > Mods, where you can tweak some settings:

- **Configure Categories:** opens the customisation UI, as explained above.
- **Dominant item ratio:** if the percentage of a single item in a locker exceeds this threshold, then the locker will be labelled according to that single item. So, if this value is 90, and 'Titanium' represents more than 90% of a locker's contents, it will be labelled 'TITANIUM'. This is to prevent the accidental addition of one or two items from forcing the label to 'MIXED'.
- **Detailed logging:** only enable this if you have an issue and want to provide useful logging when reporting a bug.

## Installation and Dependencies

> **IMPORTANT!** This mod needs the latest versions of [Tobey's BepInEx Pack](https://www.nexusmods.com/subnauticabelowzero/mods/344) and [Nautilus BZ](https://www.nexusmods.com/subnauticabelowzero/mods/373) (version 1.0.0-pre.50 or later), and only works with the 2025 patch and later game versions.

- **With Vortex:** use the latest version of Vortex and the [Subnautica Below Zero Support extension](https://www.nexusmods.com/site/mods/203), then let Vortex do its thing.
- **With the OpenMods Manager:** install the mod from the manager.
- **Manual installation:** unzip the mod into `<gamefolder>\BepInEx`.

## Playing Subnautica?

Auto Locker Labels is also available for [Subnautica](https://www.nexusmods.com/subnautica/mods/4152)!

## Source Code

All of my mods are open source, and you can find the full source code in my [Below Zero Mods GitHub Repository](https://github.com/mroshaw/BelowZeroThunderKitMods).

## Attribution

Thank you to Discord user "**.epanastatis.**" for the idea! Here's the original idea info:

> **Suggestion #3436**
>
> Automatic locker labels. Place items in standing or wall lockers, and the label is automatically populated for you based on the contents. Could handle specific items (E.g. copper ore would set the locker label to Copper or Cu) and varieties of items (E.g. titanium and copper ore would set the locker label to Metals or Ore)

## Want to make your own mods for Subnautica?

If you'd like to try making your own mods for the Subnautica games, why not start with my [Beginner's Guide to Modding Subnautica](https://mroshaw.github.io/Subnautica/)? The guide covers all of the basics and includes a step-by-step walkthrough of your first mod!
