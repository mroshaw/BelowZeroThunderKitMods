using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UWE;
using static DaftAppleGames.HoloDisplays.HoloDisplaysPlugin;

namespace DaftAppleGames.HoloDisplays
{
    /// <summary>
    /// Makes each hologram once per game session, and shares it between all Holo Displays
    /// </summary>
    internal class HologramCache : MonoBehaviour
    {
        private const string HologramMaterialAssetName = "HologramMaterial.mat";

        private static readonly int GlitchFrequencyProperty = Shader.PropertyToID("_GlitchFrequency");
        private static readonly int GlitchMagnitudeProperty = Shader.PropertyToID("_GlitchMagnitude");

        private static HologramCache instance;

        // A null template is one that failed, so that it isn't tried again
        private readonly Dictionary<string, HologramTemplate> templates = new Dictionary<string, HologramTemplate>();
        private readonly Dictionary<string, List<Action<HologramTemplate>>> waitingCallbacks =
            new Dictionary<string, List<Action<HologramTemplate>>>();
        private readonly List<IPrefabRequest> prefabRequests = new List<IPrefabRequest>();

        private Transform templateParent;
        private Material hologramMaterial;

        /// <summary>
        /// The cache for the current game session. The game destroys it on returning to the main menu.
        /// </summary>
        internal static HologramCache Instance
        {
            get
            {
                if (!instance)
                {
                    instance = new GameObject(nameof(HologramCache)).AddComponent<HologramCache>();
                }
                return instance;
            }
        }

        private void Awake()
        {
            GameObject templateParentObject = new GameObject("Templates");
            templateParentObject.SetActive(false);
            templateParent = templateParentObject.transform;
            templateParent.SetParent(transform, false);
            hologramMaterial = ShaderAssetUtils.GetObjectFromAssetBundle<Material>(HologramMaterialAssetName) as Material;
            ApplyGlitch();
        }

        private void OnDestroy()
        {
            foreach (IPrefabRequest prefabRequest in prefabRequests)
            {
                prefabRequest.Release();
            }
        }

        /// <summary>
        /// Gives every hologram the glitch settings from the mod options. Does nothing until the first hologram is requested.
        /// </summary>
        internal static void UpdateGlitch()
        {
            if (instance)
            {
                instance.ApplyGlitch();
            }
        }

        private void ApplyGlitch()
        {
            // All holograms share this one material
            hologramMaterial.SetFloat(GlitchFrequencyProperty, ConfigFile.GlitchFrequency);
            hologramMaterial.SetFloat(GlitchMagnitudeProperty, ConfigFile.GlitchMagnitude / 100f);
        }

        /// <summary>
        /// Passes the template for an entry to the callback, now or once it has loaded. Passes null if it can't be shown.
        /// </summary>
        internal void RequestTemplate(HologramEntry entry, Action<HologramTemplate> onReady)
        {
            if (templates.TryGetValue(entry.Key, out HologramTemplate template))
            {
                onReady(template);
                return;
            }

            if (waitingCallbacks.TryGetValue(entry.Key, out List<Action<HologramTemplate>> callbacks))
            {
                callbacks.Add(onReady);
                return;
            }

            waitingCallbacks.Add(entry.Key, new List<Action<HologramTemplate>> { onReady });
            StartCoroutine(LoadTemplateAsync(entry));
        }

        private IEnumerator LoadTemplateAsync(HologramEntry entry)
        {
            // The request is kept until the session ends, because the template uses the prefab's meshes
            IPrefabRequest prefabRequest = PrefabDatabase.GetPrefabAsync(CraftData.GetClassIdForTechType(entry.TechType));
            prefabRequests.Add(prefabRequest);
            yield return prefabRequest;
            prefabRequest.TryGetPrefab(out GameObject prefab);

            HologramTemplate template = CreateTemplate(entry, prefab);
            templates.Add(entry.Key, template);
            if (template is null)
            {
                HologramCatalog.Main.MarkUnusable(entry.Key);
            }

            List<Action<HologramTemplate>> callbacks = waitingCallbacks[entry.Key];
            waitingCallbacks.Remove(entry.Key);
            foreach (Action<HologramTemplate> callback in callbacks)
            {
                callback(template);
            }
        }

        private HologramTemplate CreateTemplate(HologramEntry entry, GameObject prefab)
        {
            HologramTemplate template = null;
            if (prefab)
            {
                try
                {
                    template = HologramTemplateBuilder.Create(entry, prefab, templateParent, hologramMaterial);
                }
                catch (Exception exception)
                {
                    ModDebugLog.LogError($"Error creating the hologram for '{entry.Key}': {exception}");
                }
            }

            if (template is null)
            {
                ModDebugLog.LogWarning($"Could not create a hologram for '{entry.Key}' ({entry.TechType}).");
            }
            else
            {
                ModDebugLog.LogDebug($"Created hologram '{entry.Key}'. Diameter={template.Diameter}, Height={template.Height}.");
            }
            return template;
        }
    }
}
