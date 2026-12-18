using System.Collections.Generic;
using UnityEngine;

namespace DaftAppleGames.SubnauticaPets.Pets
{
    /// <summary>
    /// Keeps the scanner room's known Pet DNA locations in the mod's own save data, rather than the game's
    /// ResourceTrackerDatabase save, so uninstalling the mod leaves no unresolvable entries behind.
    /// </summary>
    internal static class PetDnaResourceStore
    {
        // Entries read from the mod save data, waiting to be restored into the ResourceTrackerDatabase
        private static List<PetDnaResource> loadedResources = new List<PetDnaResource>();

        // Reused by RemoveOrphanedResources to avoid allocating on each periodic check
        private static readonly List<ResourceTrackerDatabase.ResourceInfo> NearbyResources =
            new List<ResourceTrackerDatabase.ResourceInfo>();

        /// <summary>
        /// Sets the entries loaded from the mod save data.
        /// </summary>
        internal static void SetLoadedResources(List<PetDnaResource> resources)
        {
            loadedResources = resources ?? new List<PetDnaResource>();
        }

        /// <summary>
        /// Returns all Pet DNA entries currently known to the scanner room, for saving.
        /// </summary>
        internal static List<PetDnaResource> GetCurrentResources()
        {
            List<PetDnaResource> resources = new List<PetDnaResource>();
            foreach (TechType techType in GetDnaTechTypes())
            {
                foreach (ResourceTrackerDatabase.ResourceInfo resourceInfo in ResourceTrackerDatabase.GetNodes(techType))
                {
                    resources.Add(new PetDnaResource
                    {
                        TechTypeName = techType.AsString(),
                        UniqueId = resourceInfo.uniqueId,
                        PositionX = resourceInfo.position.x,
                        PositionY = resourceInfo.position.y,
                        PositionZ = resourceInfo.position.z
                    });
                }
            }

            return resources;
        }

        /// <summary>
        /// Registers the loaded Pet DNA entries with the scanner room, as the game does for its own saved entries.
        /// </summary>
        internal static void RestoreResources()
        {
            TechType[] dnaTechTypes = GetDnaTechTypes();
            foreach (PetDnaResource resource in loadedResources)
            {
                TechType techType;
                if (!TryGetDnaTechType(dnaTechTypes, resource.TechTypeName, out techType))
                {
                    continue;
                }

                // Entries at the world origin were left behind by tubes that were never positioned.
                // Registering them is also blocked by ResourceTrackerDatabasePatches, so they are dropped here.
                Vector3 position = new Vector3(resource.PositionX, resource.PositionY, resource.PositionZ);
                if (position == Vector3.zero)
                {
                    continue;
                }

                ResourceTrackerDatabase.Register(resource.UniqueId, position, techType);
            }
        }

        /// <summary>
        /// Removes scanner room entries near the position whose DNA tube no longer exists, such as tubes that were
        /// destroyed before they unregistered themselves. Only call this once the world around the position has
        /// finished loading, as a tube that hasn't streamed in yet would otherwise be treated as missing.
        /// </summary>
        internal static void RemoveOrphanedResources(Vector3 position, float radius)
        {
            foreach (TechType techType in GetDnaTechTypes())
            {
                NearbyResources.Clear();
                ResourceTrackerDatabase.GetNodes(position, radius, techType, NearbyResources);
                foreach (ResourceTrackerDatabase.ResourceInfo resourceInfo in NearbyResources)
                {
                    UniqueIdentifier identifier;
                    if (UniqueIdentifier.TryGetIdentifier(resourceInfo.uniqueId, out identifier))
                    {
                        continue;
                    }

                    Debug.LogWarningFormat("Removing orphaned Pet DNA scanner marker {0} ({1}) at {2}.",
                        resourceInfo.uniqueId, techType.AsString(), resourceInfo.position);
                    ResourceTrackerDatabase.Unregister(resourceInfo.uniqueId, techType);
                }
            }

            NearbyResources.Clear();
        }

        /// <summary>
        /// Returns true if the TechType is one of the Pet DNA TechTypes.
        /// </summary>
        internal static bool IsDnaTechType(TechType techType)
        {
            foreach (TechType dnaTechType in GetDnaTechTypes())
            {
                if (techType == dnaTechType)
                {
                    return true;
                }
            }

            return false;
        }

        // Matches by name rather than number, so entries survive any change to the TechType numbering
        private static bool TryGetDnaTechType(TechType[] dnaTechTypes, string techTypeName, out TechType techType)
        {
            foreach (TechType dnaTechType in dnaTechTypes)
            {
                if (dnaTechType.AsString() == techTypeName)
                {
                    techType = dnaTechType;
                    return true;
                }
            }

            techType = TechType.None;
            return false;
        }

        private static TechType[] GetDnaTechTypes()
        {
            return new[]
            {
                PetDnaPrefabs.PengwingAdultDnaPrefab.Info.TechType,
                PetDnaPrefabs.PenglingBabyDnaPrefab.Info.TechType,
                PetDnaPrefabs.PinnacaridDnaPrefab.Info.TechType,
                PetDnaPrefabs.SnowstalkerBabyDnaPrefab.Info.TechType,
                PetDnaPrefabs.TrivalveBlueDnaPrefab.Info.TechType,
                PetDnaPrefabs.TrivalveYellowDnaPrefab.Info.TechType,
                PetDnaPrefabs.RockPuncherDnaPrefab.Info.TechType
            };
        }

        /// <summary>
        /// A scanner room entry for a Pet DNA sample, in a form that can be written to the mod save data.
        /// </summary>
        internal class PetDnaResource
        {
            public string TechTypeName { get; set; }
            public string UniqueId { get; set; }
            public float PositionX { get; set; }
            public float PositionY { get; set; }
            public float PositionZ { get; set; }
        }
    }
}
