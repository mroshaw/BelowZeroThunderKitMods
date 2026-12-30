using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using DaftAppleGames.ModTools;
using HarmonyLib;
using Nautilus.Handlers;
using Nautilus.Utility;
using UnityEngine;

namespace DaftAppleGames.HoloDisplays
{
    [BepInPlugin(MyGuid, PluginName, VersionString)]
    [BepInDependency("com.snmodding.nautilus")]
    public class HoloDisplaysPlugin : BaseUnityPlugin
    {
        private const string MyGuid = "com.mroshaw.holodisplaysbz";
        private const string PluginName = "Holo Displays BZ";
        private const string VersionString = "1.2.0";
        
        private const string AssetBundleName = "holodisplaysassetbundle";
        private const string ShaderBundleName = "holodisplaysshaderbundle";
        
        internal static ModAssetBundleUtils ModAssetUtils;
        internal static ModAssetBundleUtils ShaderAssetUtils;
        internal static HoloDisplaySaveData SaveData;
        
        // Config file / UI initialisation
        private static readonly Harmony Harmony = new Harmony(MyGuid);
#if !UNITY_EDITOR
        internal static readonly ModConfigFile ConfigFile = OptionsPanelHandler.RegisterModOptions<ModConfigFile>();
        internal static ModLog ModDebugLog;
#else
        internal static readonly ModConfigFile ConfigFile;
        internal static ModLog ModDebugLog = new ModLog(null, true);
#endif
        
        private void Awake()
        {
            // Set up logging and asset bundle

            ModDebugLog =  new ModLog(Logger, ConfigFile.DetailedLogging);
            ModAssetUtils = new ModAssetBundleUtils(AssetBundleName, Assembly.GetExecutingAssembly(),true, ModDebugLog);

            // Shaders only work on the platform that their bundle was built for
            string platformFolder = Application.platform == RuntimePlatform.OSXPlayer ? "Mac" : "Win";
            ShaderAssetUtils = new ModAssetBundleUtils($"{platformFolder}/{ShaderBundleName}", Assembly.GetExecutingAssembly(), true, ModDebugLog);
            
            LanguageHandler.RegisterLocalizationFolder();

            // Clear the previous game's displays before each load, because loading only adds to them
            SaveData = SaveDataHandler.RegisterSaveDataCache<HoloDisplaySaveData>();
            SaveData.OnStartedLoading += (sender, args) => SaveData.Displays.Clear();

            HoloDisplayPrefab.Register();

            // Patch in our MOD
            Harmony.PatchAll();
            ModDebugLog.LogInfo($"PluginName: {PluginName}, VersionString: {VersionString} is loaded.");
        }
    }
}
