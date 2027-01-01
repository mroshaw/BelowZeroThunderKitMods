using Nautilus.Json;
using Nautilus.Options;
using Nautilus.Options.Attributes;
using Nautilus.Utility;
using UnityEngine;
using DaftAppleGames.AutoLockerLabels_BZ.AutoLockerLabels;
using static DaftAppleGames.AutoLockerLabels_BZ.AutoLockerLabelsPlugin;

namespace DaftAppleGames.AutoLockerLabels_BZ
{
    /// <summary>
    /// Nautilus mod config class
    /// </summary>
    [Menu("Auto Locker Labels")]
    public class ModConfigFile : ConfigFile
    {
        private const string CategoryConfigUiPrefabAssetName = "CategoryConfigUi.prefab";
        private static CategoryConfigDialog categoryConfigDialog;

        /// <summary>
        /// Opens the automatic locker category configuration dialog.
        /// </summary>
        [Button("Configure Categories")]
        public void ConfigureCategories(ButtonClickedEventArgs eventArgs)
        {
            if (!categoryConfigDialog)
            {
                GameObject categoryConfigUi = ModAssetUtils.GetPrefabInstanceFromAssetBundle(
                    CategoryConfigUiPrefabAssetName,
                    false);
                if (!categoryConfigUi)
                {
                    ModDebugLog.LogError("Could not load the category configuration UI prefab.");
                    return;
                }

                categoryConfigDialog = categoryConfigUi.GetComponentInChildren<CategoryConfigDialog>(true);
                if (!categoryConfigDialog)
                {
                    ModDebugLog.LogError("The category configuration UI has no CategoryConfigDialog component.");
                    Object.Destroy(categoryConfigUi);
                    return;
                }
            }

            categoryConfigDialog.Reparent();
            categoryConfigDialog.Show();

            FontUtils.SetFontInChildren(categoryConfigDialog.gameObject, FontUtils.Aller_Rg);
        }

        /// <summary>
        /// Threshold for an item to override the locker label
        /// </summary>
        [Slider(
            "Dominant item ratio",
            Tooltip = "If the percentage of a single item in a locker exceeds this threshold, then the locker will be labelled according to that single item. e.g. by default, if 60% of all items are 'Copper', the label wil be 'COPPER'",
            Step = 1, Format = "{0}", Min = 1, Max = 100, DefaultValue = 60)]
        public int DominantItemRatio = 60;
        
        /// <summary>
        /// Toggle to allow Auto Locker Labels to be enabled by default
        /// </summary>
        [Toggle("Enabled By Default", Tooltip="Check this to enable Auto Locker Labels on new lockers by default.")]
        public bool EnabledByDefault = true;
        
        /// <summary>
        /// Enable detailed logging
        /// </summary>
        [Toggle("Detailed logging", Tooltip="Use this to produce a detailed log when reporting bugs. Logs are written to %LOCALAPPDATA%low\\Unknown Worlds\\Below Zero\\Player.log"), OnChange(nameof(OnLoggingChanged))]
        public bool DetailedLogging = false;
        
        /// <summary>
        /// Handle toggling of detailed logging
        /// </summary>
        private void OnLoggingChanged(ToggleChangedEventArgs eventArgs)
        {
            ModDebugLog.SetDetailedLoggingState(eventArgs.Value);
        }
    }
}
