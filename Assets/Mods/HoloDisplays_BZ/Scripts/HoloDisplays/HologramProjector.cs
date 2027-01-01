using System;
using DaftAppleGames.ModTools.Extensions;
using Sirenix.OdinInspector;
using UnityEngine;

namespace DaftAppleGames.HoloDisplays
{
    /// <summary>
    /// Shows and rotates one display's copy of a hologram
    /// </summary>
    public class HologramProjector : MonoBehaviour
    {
        private static readonly int BodyColourProperty = Shader.PropertyToID("_BodyColor");
        private static readonly int EdgeColourProperty = Shader.PropertyToID("_EdgeColor");
        private static readonly int OpacityProperty = Shader.PropertyToID("_Opacity");
        private static readonly int BrightnessProperty = Shader.PropertyToID("_Brightness");
        private static readonly int GlitchSeedProperty = Shader.PropertyToID("_GlitchSeed");
        private static readonly int GlowColourProperty = Shader.PropertyToID("_GlowColor");

        [BoxGroup("Display Size")] [Tooltip("Holograms are scaled to turn within this width, in metres")]
        [SerializeField] private float maxDiameter = 2.0f;
        [BoxGroup("Display Size")] [Tooltip("Holograms are scaled to fit within this height, in metres")]
        [SerializeField] private float maxHeight = 1.4f;

        [BoxGroup("Glow")] [Tooltip("The parts of the base that glow in the hologram's colour")]
        [Required] [SerializeField] private Renderer[] glowRenderers;

        private GameObject hologram;
        private int latestRequest;
        private float fittedScale;
        private float scale = 1f;
        private MaterialPropertyBlock appearance;
        private MaterialPropertyBlock glowAppearance;
        private Color glowColour;
        private bool isGlowing;

        /// <summary>
        /// Raised when the requested entry turns out to have nothing to show
        /// </summary>
        internal event Action HologramUnavailable;

        /// <summary>
        /// Degrees per second. Positive turns right (clockwise from above), negative turns left.
        /// </summary>
        internal float RotationSpeed { get; set; }

        /// <summary>
        /// Multiplies the size that fits the display. 1 is the fitted size.
        /// </summary>
        internal float Scale
        {
            get
            {
                return scale;
            }
            set
            {
                scale = value;
                ApplyScale();
            }
        }

        private void Awake()
        {
            // The base stays dark until the display has power
            glowAppearance = new MaterialPropertyBlock();
            ApplyGlow();
        }

        private void Update()
        {
            if (hologram && RotationSpeed != 0f)
            {
                transform.Rotate(Vector3.up * RotationSpeed * Time.deltaTime);
            }
        }

        /// <summary>
        /// Changes how this display's holograms look. The opacity and brightness are percentages.
        /// </summary>
        internal void SetAppearance(Color bodyColour, Color edgeColour, int opacity, int brightness)
        {
            if (appearance is null)
            {
                appearance = new MaterialPropertyBlock();
                // Makes each display glitch at its own moments
                appearance.SetFloat(GlitchSeedProperty, UnityEngine.Random.value);
            }

            // Set as vectors because SetColor would convert these HDR colours, which are already linear
            appearance.SetVector(BodyColourProperty, bodyColour);
            appearance.SetVector(EdgeColourProperty, edgeColour);
            appearance.SetFloat(OpacityProperty, opacity / 100f);
            appearance.SetFloat(BrightnessProperty, brightness / 100f);
            ApplyAppearance();

            // The edge colours are brighter than white, which would wash out the glow
            glowColour = edgeColour / edgeColour.maxColorComponent;
            ApplyGlow();
        }

        /// <summary>
        /// Turns the glow of the base on or off
        /// </summary>
        internal void SetGlowing(bool glowing)
        {
            isGlowing = glowing;
            ApplyGlow();
        }

        /// <summary>
        /// Shows an entry, keeping the previous hologram until the new one has loaded
        /// </summary>
        internal void Show(HologramEntry entry)
        {
            latestRequest++;
            int request = latestRequest;
            HologramCache.Instance.RequestTemplate(entry, template => OnTemplateReady(request, template));
        }

        /// <summary>
        /// Removes the hologram, and ignores any that is still loading
        /// </summary>
        internal void Hide()
        {
            latestRequest++;
            ClearHologram();
        }

        private void OnTemplateReady(int request, HologramTemplate template)
        {
            // The display may have been deconstructed, or moved on to another object, during loading
            if (!this || request != latestRequest)
            {
                return;
            }

            ClearHologram();
            if (template is null)
            {
                HologramUnavailable?.Invoke();
                return;
            }

            hologram = Instantiate(template.Root, transform, false);
            fittedScale = GetFittedScale(template);
            ApplyScale();
            ApplyAppearance();
            hologram.SetLayerByIndex(gameObject.layer, true);
        }

        private void ApplyScale()
        {
            if (hologram)
            {
                hologram.transform.localScale = Vector3.one * (fittedScale * scale);
            }
        }

        private void ApplyAppearance()
        {
            if (!hologram)
            {
                return;
            }

            // Every display's holograms share one material, so this display's look is set on its own renderers
            foreach (Renderer hologramRenderer in hologram.GetComponentsInChildren<Renderer>(true))
            {
                hologramRenderer.SetPropertyBlock(appearance);
            }
        }

        private void ApplyGlow()
        {
            foreach (Renderer glowRenderer in glowRenderers)
            {
                // The game keeps its lighting in the same property block, so only the glow is replaced
                glowRenderer.GetPropertyBlock(glowAppearance);
                glowAppearance.SetVector(GlowColourProperty, isGlowing ? glowColour : Color.black);
                glowRenderer.SetPropertyBlock(glowAppearance);
            }
        }

        private float GetFittedScale(HologramTemplate template)
        {
            // Compared this way round so that a flat object can't divide by zero
            return 1f / Mathf.Max(template.Diameter / maxDiameter, template.Height / maxHeight);
        }

        private void ClearHologram()
        {
            if (hologram)
            {
                Destroy(hologram);
                hologram = null;
            }
        }
    }
}
