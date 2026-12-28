using HarmonyLib;

namespace DaftAppleGames.HoloDisplays.Patches
{
    /// <summary>
    /// Sets the direction that a Holo Display faces when the player starts to place it
    /// </summary>
    [HarmonyPatch(typeof(Builder))]
    internal static class BuilderPatches
    {
        // The game faces an item's front towards the player, but the console is on the display's right-hand side
        private const float StartingRotation = -90f;

        /// <summary>
        /// Turns a new ghost so that its console faces the player, who can still rotate it from there
        /// </summary>
        [HarmonyPatch("CreateGhost")]
        [HarmonyPostfix]
        private static void CreateGhost_Postfix(bool __result, TechType ___constructableTechType)
        {
            // The result is only true when the ghost is new, so the player's own rotation is never replaced
            if (__result && ___constructableTechType == HoloDisplayPrefab.TechType)
            {
                Builder.additiveRotation = StartingRotation;
            }
        }
    }
}
