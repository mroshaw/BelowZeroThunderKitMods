using System.Collections.Generic;
using DaftAppleGames.SubnauticaPets.Pets;
using HarmonyLib;
using UnityEngine;

namespace DaftAppleGames.SubnauticaPets.Patches
{
    /// <summary>
    /// Patches for the ResourceTrackerDatabase class.
    /// </summary>
    [HarmonyPatch(typeof(ResourceTrackerDatabase))]
    internal class ResourceTrackerDatabasePatches
    {
        private const int MaxOriginStackTraces = 5;
        private static int originStackTraceCount;

        /// <summary>
        /// Stops Pet DNA being registered with the scanner room at the world origin. A tube can briefly exist at
        /// (0, 0, 0) before it is positioned, and an entry made then is left behind as a marker with no tube.
        /// No real tube is ever placed at the origin, and a later registration from the placed tube adds it
        /// normally. The first few blocked registrations log a stack trace to identify where they come from.
        /// </summary>
        [HarmonyPatch(nameof(ResourceTrackerDatabase.Register))]
        [HarmonyPrefix]
        private static bool Register_Prefix(string uniqueId, Vector3 resourcePosition, TechType resourceTechType)
        {
            if (resourcePosition != Vector3.zero || !PetDnaResourceStore.IsDnaTechType(resourceTechType))
            {
                return true;
            }

            if (originStackTraceCount < MaxOriginStackTraces)
            {
                originStackTraceCount++;
                Debug.LogWarningFormat("Blocked Pet DNA scanner marker {0} ({1}) at the world origin. Source:\n{2}",
                    uniqueId, resourceTechType.AsString(), System.Environment.StackTrace);
            }

            return false;
        }

        /// <summary>
        /// Removes Pet DNA and pet entries from the scanner room data written to the save game. If the mod is
        /// uninstalled, saved entries can't be resolved or removed, and show in the scanner room as raw
        /// TechType numbers. Pet DNA entries are kept in the mod's own save data instead, see
        /// <see cref="PetDnaResourceStore"/>. Pet entries are only stripped to clean up older saves.
        /// </summary>
        [HarmonyPatch(nameof(ResourceTrackerDatabase.OnProtoSerialize))]
        [HarmonyPostfix]
        private static void OnProtoSerialize_Postfix(ResourceTrackerDatabase __instance,
            List<ResourceTrackerDatabase.ResourceInfo> ___savedResources)
        {
            ___savedResources.RemoveAll(IsPetResource);
        }

        /// <summary>
        /// Restores the Pet DNA entries from the mod's own save data, at the same point and under the same
        /// condition that the game restores its own saved entries.
        /// </summary>
        [HarmonyPatch(nameof(ResourceTrackerDatabase.OnProtoDeserialize))]
        [HarmonyPostfix]
        private static void OnProtoDeserialize_Postfix(ResourceTrackerDatabase __instance)
        {
            if (!BatchUpgrade.NeedsUpgrade(__instance.storedChangeSet))
            {
                PetDnaResourceStore.RestoreResources();
            }
        }

        private static bool IsPetResource(ResourceTrackerDatabase.ResourceInfo resourceInfo)
        {
            TechType techType = resourceInfo.techType;
            return PetDnaResourceStore.IsDnaTechType(techType) ||
                   techType == PengwingAdultPrefab.Info.TechType ||
                   techType == PenglingBabyPrefab.Info.TechType ||
                   techType == PinnacaridPrefab.Info.TechType ||
                   techType == SnowstalkerBabyPrefab.Info.TechType ||
                   techType == TrivalveBluePrefab.Info.TechType ||
                   techType == TrivalveYellowPrefab.Info.TechType;
        }
    }
}
