using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace DaftAppleGames.HoloDisplays
{
    /// <summary>
    /// Turns a copy of a game prefab into a hologram that has only visual parts
    /// </summary>
    internal static class HologramTemplateBuilder
    {
        // The game's name for its effect meshes, such as light cones
        private const string EffectNamePrefix = "x_";

        // Effect meshes that don't use the prefix: the box around the Sea Truck and its modules, and the tube around fast vehicles
        private static readonly HashSet<string> EffectNames = new HashSet<string> { "DepthClearer", "ScreenSpeedFX" };

        /// <summary>
        /// Creates a template under the given parent, or returns null if the prefab can't be shown.
        /// The parent must be inactive, so that none of the prefab's own scripts can start.
        /// </summary>
        internal static HologramTemplate Create(HologramEntry entry, GameObject prefab, Transform inactiveParent, Material material)
        {
            Transform source = string.IsNullOrEmpty(entry.ModelPath)
                ? prefab.transform
                : prefab.transform.Find(entry.ModelPath);
            if (!source)
            {
                return null;
            }

            GameObject root = new GameObject(entry.Key);
            root.transform.SetParent(inactiveParent, false);
            GameObject model = Object.Instantiate(source.gameObject, root.transform, false);
            model.SetActive(true);

            HideEffectMeshes(model);
            HideLowerDetailLevels(model);
            if (!TryRemoveComponents(model))
            {
                Object.Destroy(root);
                return null;
            }
            ConfigureAnimators(model);
            ApplyMaterial(model, material);

            if (!TryGetBounds(root.transform, out Bounds bounds))
            {
                Object.Destroy(root);
                return null;
            }

            model.transform.localPosition -= bounds.center;
            float diameter = 2 * new Vector2(bounds.extents.x, bounds.extents.z).magnitude;
            return new HologramTemplate(root, diameter, bounds.size.y);
        }

        /// <summary>
        /// Hides meshes that are invisible or see-through in the game, which would show as solid parts of the hologram
        /// </summary>
        private static void HideEffectMeshes(GameObject model)
        {
            foreach (Renderer renderer in model.GetComponentsInChildren<Renderer>(true))
            {
                string rendererName = renderer.name;
                if (rendererName.StartsWith(EffectNamePrefix, StringComparison.Ordinal) || EffectNames.Contains(rendererName))
                {
                    renderer.enabled = false;
                }
            }
        }

        /// <summary>
        /// Without this, the game would choose a low detail model because the hologram is small on screen
        /// </summary>
        private static void HideLowerDetailLevels(GameObject model)
        {
            foreach (LODGroup lodGroup in model.GetComponentsInChildren<LODGroup>(true))
            {
                HashSet<Renderer> visibleRenderers = new HashSet<Renderer>();
                foreach (LOD lod in lodGroup.GetLODs())
                {
                    bool isBestLevel = visibleRenderers.Count == 0;
                    foreach (Renderer renderer in lod.renderers)
                    {
                        if (!renderer)
                        {
                            continue;
                        }

                        if (isBestLevel)
                        {
                            visibleRenderers.Add(renderer);
                        }
                        else if (!visibleRenderers.Contains(renderer))
                        {
                            renderer.enabled = false;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Removes everything that isn't visual. Returns false if anything could not be removed.
        /// </summary>
        private static bool TryRemoveComponents(GameObject model)
        {
            foreach (Transform child in model.GetComponentsInChildren<Transform>(true))
            {
                // Some components require others, so each pass removes only those that nothing else needs
                bool isAnyRemoved = true;
                bool isAnyLeft = true;
                while (isAnyLeft && isAnyRemoved)
                {
                    isAnyRemoved = false;
                    isAnyLeft = false;
                    foreach (Component component in child.GetComponents<Component>())
                    {
                        // A missing script is null
                        if (!component || IsVisual(component))
                        {
                            continue;
                        }

                        if (IsRequired(component))
                        {
                            isAnyLeft = true;
                            continue;
                        }

                        Object.DestroyImmediate(component);
                        isAnyRemoved = true;
                    }
                }

                if (isAnyLeft)
                {
                    return false;
                }
            }
            return true;
        }

        private static bool IsVisual(Component component)
        {
            return component is Transform || component is MeshFilter || component is MeshRenderer ||
                   component is SkinnedMeshRenderer || component is Animator;
        }

        private static bool IsRequired(Component component)
        {
            foreach (Component other in component.GetComponents<Component>())
            {
                if (!other || other == component)
                {
                    continue;
                }

                // Unity enforces this one without declaring it
                if (component is ParticleSystemRenderer && other is ParticleSystem)
                {
                    return true;
                }

                foreach (RequireComponent requirement in other.GetType().GetCustomAttributes(typeof(RequireComponent), true))
                {
                    if (IsRequiredType(requirement.m_Type0, component) || IsRequiredType(requirement.m_Type1, component) ||
                        IsRequiredType(requirement.m_Type2, component))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static bool IsRequiredType(Type requiredType, Component component)
        {
            return !(requiredType is null) && requiredType.IsInstanceOfType(component);
        }

        private static void ConfigureAnimators(GameObject model)
        {
            foreach (Animator animator in model.GetComponentsInChildren<Animator>(true))
            {
                // Root motion could move the hologram off its base, and events call scripts that have been removed
                animator.applyRootMotion = false;
                animator.fireEvents = false;
            }
        }

        private static void ApplyMaterial(GameObject model, Material material)
        {
            foreach (Renderer renderer in model.GetComponentsInChildren<Renderer>(true))
            {
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;

                Material[] materials = new Material[renderer.sharedMaterials.Length];
                for (int i = 0; i < materials.Length; i++)
                {
                    materials[i] = material;
                }
                renderer.sharedMaterials = materials;
            }
        }

        /// <summary>
        /// Measures the meshes, because an inactive renderer has no bounds of its own
        /// </summary>
        private static bool TryGetBounds(Transform root, out Bounds bounds)
        {
            bounds = new Bounds();
            bool isFound = false;
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                if (!IsVisible(renderer, root) || !TryGetMeshBounds(renderer, out Bounds meshBounds, out Matrix4x4 meshToWorld))
                {
                    continue;
                }

                Matrix4x4 meshToRoot = root.worldToLocalMatrix * meshToWorld;
                for (int corner = 0; corner < 8; corner++)
                {
                    Vector3 direction = new Vector3((corner & 1) == 0 ? -1 : 1, (corner & 2) == 0 ? -1 : 1, (corner & 4) == 0 ? -1 : 1);
                    Vector3 point = meshToRoot.MultiplyPoint3x4(meshBounds.center + Vector3.Scale(meshBounds.extents, direction));
                    if (isFound)
                    {
                        bounds.Encapsulate(point);
                    }
                    else
                    {
                        bounds = new Bounds(point, Vector3.zero);
                        isFound = true;
                    }
                }
            }
            return isFound && bounds.size.sqrMagnitude > 0;
        }

        private static bool IsVisible(Renderer renderer, Transform root)
        {
            if (!renderer.enabled)
            {
                return false;
            }

            for (Transform current = renderer.transform; current != root; current = current.parent)
            {
                if (!current.gameObject.activeSelf)
                {
                    return false;
                }
            }
            return true;
        }

        private static bool TryGetMeshBounds(Renderer renderer, out Bounds meshBounds, out Matrix4x4 meshToWorld)
        {
            meshBounds = new Bounds();
            meshToWorld = renderer.transform.localToWorldMatrix;

            if (renderer is SkinnedMeshRenderer skinnedRenderer)
            {
                Mesh skinnedMesh = skinnedRenderer.sharedMesh;
                if (!skinnedMesh)
                {
                    return false;
                }

                // The bones, not the renderer's own transform, decide where a skinned mesh is drawn
                Transform[] bones = skinnedRenderer.bones;
                Matrix4x4[] bindPoses = skinnedMesh.bindposes;
                if (bones.Length > 0 && bindPoses.Length > 0 && bones[0])
                {
                    meshBounds = skinnedMesh.bounds;
                    meshToWorld = bones[0].localToWorldMatrix * bindPoses[0];
                    return true;
                }

                meshBounds = skinnedRenderer.localBounds;
                if (skinnedRenderer.rootBone)
                {
                    meshToWorld = skinnedRenderer.rootBone.localToWorldMatrix;
                }
                return true;
            }

            MeshFilter meshFilter = renderer.GetComponent<MeshFilter>();
            if (!meshFilter || !meshFilter.sharedMesh)
            {
                return false;
            }
            meshBounds = meshFilter.sharedMesh.bounds;
            return true;
        }
    }
}
