using Nautilus.Json;
using Nautilus.Options;
using Nautilus.Options.Attributes;

namespace DaftAppleGames.MoreAquariums
{
    /// <summary>
    /// Nautilus mod config class
    /// </summary>
    [Menu("More Aquariums")]
    internal class ModConfigFile : ConfigFile
    {
        [Toggle("Use Observatory Flood Water (Requires Restart)", LabelLanguageId = "MoreAquariums_ObservatoryFloodWater", TooltipLanguageId = "Tooltip_MoreAquariums_ObservatoryFloodWater")]
        public bool UseObservatoryFloodWater = true;
        
        [Toggle("Bubble Audio (Requires Restart)", LabelLanguageId = "MoreAquariums_BubbleAudio", TooltipLanguageId = "Tooltip_MoreAquariums_BubbleAudio")]
        public bool BubbleAudioEnabled = true;
        
        [Toggle("Detailed Logging", LabelLanguageId = "MoreAquariums_DetailedLogging", TooltipLanguageId = "Tooltip_MoreAquariums_DetailedLogging"), OnChange(nameof(DetailedLoggingChangedHandler))]
        public bool DetailedLogging = false;
        
        /// <summary>
        /// Set the Detailed Logging on the Mod Logger
        /// </summary>
        private void DetailedLoggingChangedHandler(ToggleChangedEventArgs newArgs)
        {
            MoreAquariumsPlugin.ModDebugLog.SetDetailedLoggingState(newArgs.Value);
        }
    }
}