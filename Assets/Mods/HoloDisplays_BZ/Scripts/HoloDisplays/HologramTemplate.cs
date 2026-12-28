using UnityEngine;

namespace DaftAppleGames.HoloDisplays
{
    /// <summary>
    /// A finished, inactive hologram, centred on its root, that displays make their copies from
    /// </summary>
    internal class HologramTemplate
    {
        internal GameObject Root { get; }

        /// <summary>
        /// The width of the space the hologram needs to turn all the way round
        /// </summary>
        internal float Diameter { get; }
        internal float Height { get; }

        internal HologramTemplate(GameObject root, float diameter, float height)
        {
            Root = root;
            Diameter = diameter;
            Height = height;
        }
    }
}
