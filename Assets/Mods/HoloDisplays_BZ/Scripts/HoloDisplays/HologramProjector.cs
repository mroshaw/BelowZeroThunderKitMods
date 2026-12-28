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
        [BoxGroup("Display Size")] [Tooltip("Holograms are scaled to turn within this width, in metres")]
        [SerializeField] private float maxDiameter = 2.0f;
        [BoxGroup("Display Size")] [Tooltip("Holograms are scaled to fit within this height, in metres")]
        [SerializeField] private float maxHeight = 1.4f;

        private GameObject hologram;
        private int latestRequest;
        private float fittedScale;
        private float scale = 1f;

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

        private void Update()
        {
            if (hologram && RotationSpeed != 0f)
            {
                transform.Rotate(Vector3.up * RotationSpeed * Time.deltaTime);
            }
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
            hologram.SetLayerByIndex(gameObject.layer, true);
        }

        private void ApplyScale()
        {
            if (hologram)
            {
                hologram.transform.localScale = Vector3.one * (fittedScale * scale);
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
