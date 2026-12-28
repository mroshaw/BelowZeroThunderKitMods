namespace DaftAppleGames.HoloDisplays
{
    /// <summary>
    /// The saved state of one Holo Display
    /// </summary>
    public class HoloDisplayState
    {
        public string ObjectKey { get; set; }
        public float RotationSpeed { get; set; }

        // Displays saved before the scale was added keep this value
        public float Scale { get; set; } = 1f;

        // Null for displays saved before the settings were added
        public HologramSettings? Settings { get; set; }
    }
}
