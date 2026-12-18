using System.Collections;
using System.Collections.Generic;
using System.Text;
using ProtoBuf;
using UnityEngine;
using static DaftAppleGames.SubnauticaPets.SubnauticaPetsPlugin;

namespace DaftAppleGames.SubnauticaPets.Pets
{
    /// <summary>
    ///     Simple MonoBehaviour class to manage Pet DNA collectible behaviour
    /// </summary>
    [ProtoContract]
    internal class PetDna : MonoBehaviour, IProtoEventListener
    {
        private const int CurrentPlacementVersion = 1;
        private const float NestDetectionRange = 3.0f;
        private const int NestDetectionFrameCount = 30;
        private const float GroundProbeOffset = 0.25f;
        private const float GroundProbeRadius = 1.25f;
        private const float GroundSearchDistance = 25.0f;
        private const float GroundClearance = 0.03f;
        private const float MinimumFloorNormalY = 0.5f;
        private const float MaximumFloorHeightAboveSlot = 0.5f;
        private const int GroundPlacementAttemptCount = 120;
        private const int MaxFloorHits = 16;
        private const float EmbeddedCheckRadius = 0.05f;
        private const float EmbeddedCheckDistance = 50.0f;

        private static readonly Vector3[] GroundProbeDirections =
        {
            Vector3.zero,
            Vector3.forward,
            Vector3.back,
            Vector3.left,
            Vector3.right,
            new Vector3(0.7071068f, 0.0f, 0.7071068f),
            new Vector3(-0.7071068f, 0.0f, 0.7071068f),
            new Vector3(0.7071068f, 0.0f, -0.7071068f),
            new Vector3(-0.7071068f, 0.0f, -0.7071068f)
        };

        // Below Zero builds much of its rock and ice scenery from prefabs with Default layer colliders
        // rather than voxel terrain, so the floor search must include both or it passes through them.
        private static readonly RaycastHit[] FloorHitBuffer = new RaycastHit[MaxFloorHits];
        private static readonly Collider[] EmbeddedOverlapBuffer = new Collider[MaxFloorHits];

        private static readonly Vector3[] EmbeddedCheckDirections =
        {
            Vector3.up,
            Vector3.down,
            Vector3.forward,
            Vector3.back,
            Vector3.left,
            Vector3.right
        };

        // All live DNA tube instances, so the light setting can be applied when it changes
        private static readonly HashSet<PetDna> AllInstances = new HashSet<PetDna>();

        private bool wasDeserialized;

        [ProtoMember(1)]
        private int placementVersion;

        private Light[] lights;

        private void Awake()
        {
            lights = GetComponentsInChildren<Light>(true);
            AllInstances.Add(this);
            SetLightsEnabled(ConfigFile is null || ConfigFile.EnableDnaSampleLights);
        }

        private void OnDestroy()
        {
            AllInstances.Remove(this);
        }

        /// <summary>
        ///     Enables or disables the light on all existing DNA tube instances.
        /// </summary>
        internal static void SetAllLightsEnabled(bool isEnabled)
        {
            foreach (PetDna petDna in AllInstances)
            {
                if (petDna != null)
                {
                    petDna.SetLightsEnabled(isEnabled);
                }
            }
        }

        private void SetLightsEnabled(bool isEnabled)
        {
            foreach (Light tubeLight in lights)
            {
                if (tubeLight != null)
                {
                    tubeLight.enabled = isEnabled;
                }
            }
        }

        private IEnumerator Start()
        {
            if (wasDeserialized)
            {
                // Saves made before the floor search included scenery prefabs can hold tubes buried
                // in rock or terrain, which can never be collected, so remove those once the world loads.
                yield return WaitForWorldToLoad();
                if (IsEmbedded())
                {
                    Debug.LogWarningFormat(this,
                        "Pet DNA at {0} is embedded in terrain or scenery and will be removed.",
                        transform.position);
                    RemoveTube();
                    yield break;
                }

                if (placementVersion >= CurrentPlacementVersion)
                {
                    UpdateTrackedPosition();
                    yield break;
                }
            }

            // The nest and its loot slot can be activated in either order. Give the nest
            // manager a short window to register before deciding this is ordinary ground loot.
            for (int frame = 0; frame < NestDetectionFrameCount; frame++)
            {
                SeaMonkeyNest nest = SeaMonkeyNestsManager.GetNearestNest(transform.position, NestDetectionRange);
                if (nest != null)
                {
                    nest.AddItem(gameObject);
                    KeepUpright();
                    placementVersion = CurrentPlacementVersion;
                    UpdateTrackedPosition();
                    yield break;
                }

                yield return null;
            }

            yield return WaitForWorldToLoad();

            for (int attempt = 0; attempt < GroundPlacementAttemptCount; attempt++)
            {
                if (TrySettleOnGround())
                {
                    placementVersion = CurrentPlacementVersion;
                    UpdateTrackedPosition();
                    yield break;
                }

                yield return null;
            }

            Debug.LogWarningFormat(this,
                "Pet DNA at {0} could not find a suitable floor after terrain loading and will not be spawned.",
                transform.position);

            RemoveTube();
        }

        private IEnumerator WaitForWorldToLoad()
        {
            Bounds streamingBounds = new Bounds(transform.position, Vector3.one);
            // Wait for the scenery entities as well as the terrain, so rock and ice prefabs are present.
            while (LargeWorldStreamer.main == null ||
                   !LargeWorldStreamer.main.IsRangeActiveAndBuilt(streamingBounds) ||
                   !LargeWorldStreamer.main.IsWorldSettled())
            {
                yield return null;
            }
        }

        /// <summary>
        ///     ResourceTracker registers the tube with the scanner room at its spawn slot in its Start, and the
        ///     tube is moved after that. Without this the scanner room marker stays at the slot, which can be
        ///     inside rock or ice, and that position is kept in the save.
        /// </summary>
        private void UpdateTrackedPosition()
        {
            ResourceTracker resourceTracker = GetComponent<ResourceTracker>();
            if (resourceTracker != null)
            {
                resourceTracker.UpdatePosition();
            }
        }

        private void RemoveTube()
        {
            // ResourceTracker has already registered this tube with the scanner room in its Start,
            // and does not unregister on destroy, so remove it here to avoid a phantom entry.
            ResourceTracker resourceTracker = GetComponent<ResourceTracker>();
            if (resourceTracker != null)
            {
                resourceTracker.Unregister();
            }

            Object.Destroy(gameObject);
        }

        /// <summary>
        ///     True only when the tube is fully embedded: its centre and every corner of its bounds are inside
        ///     a scenery prefab collider or solid terrain. A tube partly sunk into the ground is kept.
        ///     Tubes in a Sea Monkey nest are never treated as embedded, as nests hold items inside their mesh.
        /// </summary>
        internal bool IsEmbedded()
        {
            if (SeaMonkeyNestsManager.GetNearestNest(transform.position, NestDetectionRange) != null)
            {
                return false;
            }

            Bounds bounds = UWE.Utils.GetEncapsulatedAABB(gameObject);
            if (!IsPointEmbedded(bounds.center))
            {
                return false;
            }

            Vector3 min = bounds.min;
            Vector3 max = bounds.max;
            for (int corner = 0; corner < 8; corner++)
            {
                Vector3 point = new Vector3(
                    (corner & 1) == 0 ? min.x : max.x,
                    (corner & 2) == 0 ? min.y : max.y,
                    (corner & 4) == 0 ? min.z : max.z);
                if (!IsPointEmbedded(point))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsPointEmbedded(Vector3 point)
        {
            return IsInsideScenery(point) || IsInsideSolidMesh(point);
        }

        private static bool IsInsideScenery(Vector3 centre)
        {
            int overlapCount = Physics.OverlapSphereNonAlloc(centre, EmbeddedCheckRadius, EmbeddedOverlapBuffer,
                1 << LayerID.Default, QueryTriggerInteraction.Ignore);
            for (int index = 0; index < overlapCount; index++)
            {
                if (EmbeddedOverlapBuffer[index].attachedRigidbody == null)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        ///     Terrain and iceberg colliders are hollow meshes, so an overlap test cannot see a point buried
        ///     deep inside. From inside a mesh, the first surface reached in a direction is the back of a face,
        ///     which is only found when back faces are included. Meshes can be open (an iceberg may have no top),
        ///     so the point counts as inside when more directions reach a back face first than a front face.
        /// </summary>
        private static bool IsInsideSolidMesh(Vector3 point)
        {
            int backFaceCount = 0;
            int frontFaceCount = 0;
            foreach (Vector3 direction in EmbeddedCheckDirections)
            {
                RaycastHit frontHit;
                RaycastHit anyHit;
                bool hasFrontHit;
                bool hasAnyHit;
                CastSolidMesh(point, direction, out frontHit, out hasFrontHit, out anyHit, out hasAnyHit);
                if (!hasAnyHit)
                {
                    continue;
                }

                if (IsBackFaceFirst(frontHit, hasFrontHit, anyHit))
                {
                    backFaceCount++;
                }
                else
                {
                    frontFaceCount++;
                }
            }

            return backFaceCount > frontFaceCount;
        }

        private static bool IsBackFaceFirst(RaycastHit frontHit, bool hasFrontHit, RaycastHit anyHit)
        {
            return !hasFrontHit || anyHit.distance < frontHit.distance - 0.01f;
        }

        private static void CastSolidMesh(Vector3 origin, Vector3 direction, out RaycastHit frontHit,
            out bool hasFrontHit, out RaycastHit anyHit, out bool hasAnyHit)
        {
            hasFrontHit = TryRaycastStatic(origin, direction, EmbeddedCheckDistance, out frontHit);

            bool previousHitBackfaces = Physics.queriesHitBackfaces;
            Physics.queriesHitBackfaces = true;
            try
            {
                hasAnyHit = TryRaycastStatic(origin, direction, EmbeddedCheckDistance, out anyHit);
            }
            finally
            {
                Physics.queriesHitBackfaces = previousHitBackfaces;
            }
        }

        /// <summary>
        ///     Describes what the embedded check sees at the tube's centre, for the petdna check console command.
        /// </summary>
        internal string DescribeEmbeddedCheck()
        {
            Bounds bounds = UWE.Utils.GetEncapsulatedAABB(gameObject);
            Vector3 centre = bounds.center;
            StringBuilder output = new StringBuilder();
            output.AppendFormat("Embedded: {0}. Centre {1}: inside scenery box {2}, inside mesh {3}.",
                IsEmbedded(), centre, IsInsideScenery(centre), IsInsideSolidMesh(centre));

            foreach (Vector3 direction in EmbeddedCheckDirections)
            {
                RaycastHit frontHit;
                RaycastHit anyHit;
                bool hasFrontHit;
                bool hasAnyHit;
                CastSolidMesh(centre, direction, out frontHit, out hasFrontHit, out anyHit, out hasAnyHit);
                output.AppendLine();
                if (!hasAnyHit)
                {
                    output.AppendFormat("  {0}: no hit", direction);
                    continue;
                }

                output.AppendFormat("  {0}: {1} of {2} (layer {3}) at {4:F2} m", direction,
                    IsBackFaceFirst(frontHit, hasFrontHit, anyHit) ? "BACK face" : "front face",
                    anyHit.collider.name, anyHit.collider.gameObject.layer, anyHit.distance);
            }

            return output.ToString();
        }

        public void OnProtoSerialize(ProtobufSerializer serializer)
        {
        }

        public void OnProtoDeserialize(ProtobufSerializer serializer)
        {
            wasDeserialized = true;
        }

        /// <summary>
        ///     Small entity slots may be authored against walls or steep terrain. Move a newly
        ///     distributed tube to the floor beneath the slot before making it upright.
        /// </summary>
        private bool TrySettleOnGround()
        {
            Vector3 slotPosition = transform.position;
            RaycastHit hit;
            if (!TryFindFloor(slotPosition, out hit))
            {
                return false;
            }

            ApplyRestingPose(hit.normal, slotPosition);

            Bounds bounds = UWE.Utils.GetEncapsulatedAABB(gameObject);
            float boundsBottomOffset = bounds.min.y - transform.position.y;
            float rootHeight = hit.point.y + GroundClearance - boundsBottomOffset;
            transform.position = new Vector3(hit.point.x, rootHeight, hit.point.z);
            return true;
        }

        private static bool TryFindFloor(Vector3 slotPosition, out RaycastHit floorHit)
        {
            floorHit = default(RaycastHit);
            float bestDistanceSquared = float.MaxValue;
            bool foundFloor = false;

            for (int index = 0; index < GroundProbeDirections.Length; index++)
            {
                Vector3 horizontalOffset = GroundProbeDirections[index] * GroundProbeRadius;
                Vector3 upperOrigin = slotPosition + horizontalOffset + Vector3.up * GroundProbeOffset;
                foundFloor |= TryUseCloserFloor(upperOrigin, slotPosition, ref floorHit, ref bestDistanceSquared);

                Vector3 lowerOrigin = slotPosition + horizontalOffset - Vector3.up * GroundProbeOffset;
                foundFloor |= TryUseCloserFloor(lowerOrigin, slotPosition, ref floorHit, ref bestDistanceSquared);
            }

            return foundFloor;
        }

        private static bool TryUseCloserFloor(Vector3 origin, Vector3 slotPosition, ref RaycastHit floorHit,
            ref float bestDistanceSquared)
        {
            RaycastHit candidate;
            if (!TryRaycastStaticSurface(origin, out candidate))
            {
                return false;
            }

            if (candidate.normal.y < MinimumFloorNormalY ||
                candidate.point.y > slotPosition.y + MaximumFloorHeightAboveSlot)
            {
                return false;
            }

            float distanceSquared = (candidate.point - slotPosition).sqrMagnitude;
            if (distanceSquared >= bestDistanceSquared)
            {
                return false;
            }

            floorHit = candidate;
            bestDistanceSquared = distanceSquared;
            return true;
        }

        /// <summary>
        ///     Finds the first static surface below the origin, on either voxel terrain or scenery prefabs.
        ///     Colliders with a rigidbody (creatures, vehicles, pickups, this tube) are not floors.
        /// </summary>
        private static bool TryRaycastStaticSurface(Vector3 origin, out RaycastHit surfaceHit)
        {
            return TryRaycastStatic(origin, Vector3.down, GroundSearchDistance, out surfaceHit);
        }

        private static bool TryRaycastStatic(Vector3 origin, Vector3 direction, float distance,
            out RaycastHit surfaceHit)
        {
            surfaceHit = default(RaycastHit);
            int layerMask = Voxeland.GetTerrainLayerMask() | (1 << LayerID.Default);
            int hitCount = Physics.RaycastNonAlloc(origin, direction, FloorHitBuffer, distance,
                layerMask, QueryTriggerInteraction.Ignore);

            bool foundSurface = false;
            float closestDistance = float.MaxValue;
            for (int index = 0; index < hitCount; index++)
            {
                RaycastHit hit = FloorHitBuffer[index];
                if (hit.collider.attachedRigidbody != null || hit.distance >= closestDistance)
                {
                    continue;
                }

                surfaceHit = hit;
                closestDistance = hit.distance;
                foundSurface = true;
            }

            return foundSurface;
        }

        /// <summary>
        ///     Give the tube a stable, natural-looking pose relative to the floor. Most tubes
        ///     lie down, while a smaller number lean or remain upright.
        /// </summary>
        private void ApplyRestingPose(Vector3 floorNormal, Vector3 slotPosition)
        {
            System.Random random = CreatePoseRandom(slotPosition);
            float poseSelection = (float)random.NextDouble();
            float tilt;

            if (poseSelection < 0.15f)
            {
                tilt = 0.0f;
            }
            else if (poseSelection < 0.35f)
            {
                tilt = Mathf.Lerp(20.0f, 60.0f, (float)random.NextDouble());
            }
            else
            {
                tilt = Mathf.Lerp(80.0f, 100.0f, (float)random.NextDouble());
            }

            float yaw = (float)random.NextDouble() * 360.0f;
            Quaternion surfaceAlignment = Quaternion.FromToRotation(Vector3.up, floorNormal);
            Quaternion yawRotation = Quaternion.AngleAxis(yaw, floorNormal);
            Vector3 tiltAxis = yawRotation * (surfaceAlignment * Vector3.forward);

            transform.rotation = Quaternion.AngleAxis(tilt, tiltAxis) * yawRotation * surfaceAlignment;
        }

        private static System.Random CreatePoseRandom(Vector3 slotPosition)
        {
            int seed;
            unchecked
            {
                seed = 17;
                seed = seed * 31 + Mathf.RoundToInt(slotPosition.x * 100.0f);
                seed = seed * 31 + Mathf.RoundToInt(slotPosition.y * 100.0f);
                seed = seed * 31 + Mathf.RoundToInt(slotPosition.z * 100.0f);
            }

            return new System.Random(seed);
        }

        /// <summary>
        ///     Preserve the spawn slot's yaw while removing pitch and roll that could rotate
        ///     a nest item below the surrounding nest geometry.
        /// </summary>
        private void KeepUpright()
        {
            float yaw = transform.eulerAngles.y;
            transform.rotation = Quaternion.Euler(0.0f, yaw, 0.0f);
        }
    }
}
