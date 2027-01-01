using DaftAppleGames.SubnauticaPets.BaseParts;
using HarmonyLib;
using static DaftAppleGames.SubnauticaPets.SubnauticaPetsPlugin;

namespace DaftAppleGames.SubnauticaPets.Patches
{
    [HarmonyPatch(typeof(PictureFrame))]
    internal static class PictureFramePatches
    {
        /// <summary>
        /// Saved Pet Consoles can have a PictureFrame added back on load by the game's serializer. That component has
        /// no image renderer, so the vanilla Awake would throw a NullReferenceException.
        /// </summary>
        [HarmonyPatch(nameof(PictureFrame.Awake))]
        [HarmonyPrefix]
        private static bool Awake_Prefix(PictureFrame __instance)
        {
            if (__instance.imageRenderer || !__instance.GetComponentInChildren<PetConsole>(true))
            {
                return true;
            }

            __instance.enabled = false;
            return false;
        }

        [HarmonyPatch(nameof(PictureFrame.OnEnable))]
        [HarmonyPrefix]
        private static bool OnEnable_Prefix(PictureFrame __instance)
        {
            // If the component is on a PetConsole, then disable it
            var petConsole = __instance.GetComponentInChildren<PetConsole>();
            if (!petConsole) return true;

            Log.LogDebug("Disabling PictureFrame...");
            __instance.enabled = false;
            return false;
        }
    }
}