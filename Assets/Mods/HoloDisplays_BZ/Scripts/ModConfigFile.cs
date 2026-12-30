using Nautilus.Json;
using Nautilus.Options;
using Nautilus.Options.Attributes;

namespace DaftAppleGames.HoloDisplays
{
    /// <summary>
    /// Nautilus mod config class
    /// </summary>
    [Menu("Holo Displays")]
    internal class ModConfigFile : ConfigFile
    {
        [Slider("Glitch Frequency", LabelLanguageId = "HoloDisplay_GlitchFrequency", TooltipLanguageId = "Tooltip_HoloDisplay_GlitchFrequency",
            Min = 0, Max = 30, Step = 1, DefaultValue = 2), OnChange(nameof(GlitchChangedHandler))]
        public int GlitchFrequency = 2;

        [Slider("Glitch Magnitude", LabelLanguageId = "HoloDisplay_GlitchMagnitude", TooltipLanguageId = "Tooltip_HoloDisplay_GlitchMagnitude",
            Min = 0, Max = 100, Step = 5, DefaultValue = 25, Format = "{0}%"), OnChange(nameof(GlitchChangedHandler))]
        public int GlitchMagnitude = 25;

        [Toggle("Detailed Logging", LabelLanguageId = "HoloDisplay_DetailedLogging", TooltipLanguageId = "Tooltip_HoloDisplay_DetailedLogging"), OnChange(nameof(DetailedLoggingChangedHandler))]
        public bool DetailedLogging = false;

        /// <summary>
        /// Set the Detailed Logging on the Mod Logger
        /// </summary>
        private void DetailedLoggingChangedHandler(ToggleChangedEventArgs newArgs)
        {
            HoloDisplaysPlugin.ModDebugLog.SetDetailedLoggingState(newArgs.Value);
        }

        /// <summary>
        /// Applies the glitch settings to the holograms that are already showing
        /// </summary>
        private void GlitchChangedHandler(SliderChangedEventArgs newArgs)
        {
            HologramCache.UpdateGlitch();
        }
    }
}