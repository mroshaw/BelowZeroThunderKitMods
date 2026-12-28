# Seatruck Dock Recall BZ

**Lost your Seatruck? We're here to help!**

![Seatruck Dock Recall BZ](./media~/recallui.png)

Can't be bothered swimming out in the cold, dark ocean from the comfort of your base? With Seatruck Dock Recall, you can recall the nearest Seatruck back to any Seatruck Dock base module, direct from the Seatruck Dock console.

> **VERY IMPORTANT!** This is still a largely "experimental" preview version of the mod. There will be some bugs, the pathfinding is not quite optimised, and the Autopilot method is still prone to getting "stuck". Please report any bugs, issues or suggestions via the "Posts" tab on the Nexus Mods page.

## Features

- **Works through the existing console** attached to any Seatruck Dock base module.
- **Recalls the closest Seatruck** within a configurable range.
- **Multiple Seatrucks** can be recalled to different docks at once.
- **Two recall methods** are available, so you can choose the one that suits you.

## How does it get home?

You can choose between these recall methods in the mod options:

- **Autopilot:** using a grid-based navigation and pathfinding system, the Seatruck will attempt to drive itself all the way back to the dock. This is the "lore-friendly" approach, though it has some limitations (see below).
- **Teleport:** a bit of a cheat, the Seatruck is magically transported to the end of the dock, after which it will drive itself in.

## Known Issues

- Pathfinding is limited, so there's a chance the Seatruck will get stuck while navigating home.
- Sometimes the autopilot will spin the Seatruck out of control. It often corrects itself, but sometimes it will get stuck.
- Grid generation can only account for objects and terrain spawned at a point in time. So longer ranges often result in failed pathfinding, as chunks of terrain and obstacles are not spawned.
- The grid generation and pathfinding algorithms are pretty quick, but huge ranges or small cell distances could still cause a bit of slowdown.
- The autopilot will navigate to a point around 20m from the end of the dock tube. This must be clear of obstacles, or the Seatruck will get stuck.

If you're at all interested in the technical details of how this all works, see the implementation details below.

## Options

Go into Options > Mods, where you can tweak some settings:

- **Recall Method:** choose between "Teleport" and "Autopilot (Physics)", as explained above.
- **Maximum Recall Range:** how far away a Seatruck can be and still be recalled.
- **Autopilot Speed Modifier:** how fast the autopilot drives the Seatruck.
- **Avoidance Accuracy:** how much of the area around the Seatruck the autopilot considers. Larger values take in more terrain, but cost more memory and time.
- **Path Cell Distance:** the lower the value, the more accurate the pathfinding, but the greater the impact on performance and memory. Changing this requires a restart of the game.
- **Detailed logging:** only enable this if you have an issue and want to provide useful logging when reporting a bug.

## Installation and Dependencies

> **IMPORTANT!** This mod needs the latest versions of [Tobey's BepInEx Pack](https://www.nexusmods.com/subnauticabelowzero/mods/344) and [Nautilus BZ](https://www.nexusmods.com/subnauticabelowzero/mods/373) (version 1.0.0-pre.50 or later), and only works with the 2025 patch and later game versions.

- **With Vortex:** use the latest version of Vortex and the [Subnautica Below Zero Support extension](https://www.nexusmods.com/site/mods/203), then let Vortex do its thing.
- **With the OpenMods Manager:** install the mod from the manager.
- **Manual installation:** unzip the mod into `<gamefolder>\BepInEx`.

## Source Code

All of my mods are open source, and you can find the full source code in my [Below Zero Mods GitHub Repository](https://github.com/mroshaw/BelowZeroThunderKitMods).

## Implementation details

The navigation system works on the basis of a `NavGrid`. This is a three dimensional cube as an array of `NavCells` - essentially spheres at intersecting points throughout the `NavGrid`. Each cell has a Boolean value that determines whether or not there is an obstacle/collider within the bounds of that cell, which would block the Seatruck from travelling through it.

This 3D grid is generated with the Seatruck Dock in it's center and each cell is evaluated as to whether it's "walkable" by means of a sphere cast that detects colliders on a particular set of layers.

![](./media~/navgridexample.png)

Hopefully you can see in the screenshot above, the grid cube with it's center at the little chequered flag sphere that represents the end of the docking tube. Green cells are traversable, red cells are not.

The size and density of the grid is determined by the range (how far out from the center point the last cell sits on a particular axis) and the distance between each cell in the grid. A large range and large cell distance gives good performance but poorer accuracy. The smaller the distance between the cells, the longer it takes to generate the grid and perform path finding - each cell must be evaluated as "traversable", so any combination of the two parameters that increase the number of cells means more calculations. Both parameters are configurable in the mod options.

A navigation agent, in this case our Seatruck, can use this grid to calculate a path from it's current location within the grid to the dock. It does this by traversing the grid, looking for a way to get from cell to cell without being blocked by an unpassable cell.

![](./media~/pathexample.png)

In this screenshot, you can just make out the white spheres that represent the path from the Seatruck's original position to the end of the docking tube. This path is called pathfinding, and is implemented using the [A* path finding algorithm](https://en.wikipedia.org/wiki/A*_search_algorithm).

## Limitations / Considerations

A `NavGrid` is generated when the game is started / loaded for each Seatruck Dock that's spawned. A new grid will be created if and when a new Dock is built by the player. This means the validity of each cell is correct at the point in time the grid was created - if the player were to spawn a load of obstacles in the game, the grid won't know about them. There is a button in the mod options to regenerate all grids, but it's not ideal.

The grid doesn't particularly take into account the size or makeup of the selected Seatruck. So you may have many modules attached, aquariums and suchlike, that make even "valid" cells unpassable.

And lastly, the grid itself takes processing time and memory to create and refresh. Though this is done asynchronously, via `Coroutines`, it still can have an impact on game performance. Path calculation is also processor intensive, especially where large grids and/or shorter cell distances are involved. I'm actively tuning both algorithms to try to get a balance of performance and accuracy.

## Want to make your own mods for Subnautica?

If you'd like to try making your own mods for the Subnautica games, why not start with my [Beginner's Guide to Modding Subnautica](https://mroshaw.github.io/Subnautica/)? The guide covers all of the basics and includes a step-by-step walkthrough of your first mod!
