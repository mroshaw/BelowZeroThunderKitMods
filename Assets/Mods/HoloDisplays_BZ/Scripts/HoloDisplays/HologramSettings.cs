namespace DaftAppleGames.HoloDisplays
{
    /// <summary>
    /// The look that the player has chosen for one display's holograms
    /// </summary>
    public struct HologramSettings
    {
        /// <summary>
        /// The key of a colour button on the settings screen
        /// </summary>
        public string ColourKey { get; set; }

        /// <summary>
        /// How much of the background is covered, as a percentage
        /// </summary>
        public int Opacity { get; set; }

        /// <summary>
        /// How strongly the hologram glows, as a percentage. 100 is the colour's own brightness.
        /// </summary>
        public int Brightness { get; set; }
    }
}
