using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace DaftAppleGames.HoloDisplays
{
    /// <summary>
    /// A button on the settings screen that offers one preset hologram colour
    /// </summary>
    public class HologramColourButton : MonoBehaviour
    {
        [BoxGroup("UI")] [Required] [SerializeField] private Button button;
        [BoxGroup("UI")] [Tooltip("Shown while this is the display's colour")]
        [Required] [SerializeField] private GameObject selectedIndicator;

        [BoxGroup("Colour")] [Tooltip("Identifies the colour in saved games, so don't change it once it has been released")]
        [Required] [SerializeField] private string colourKey;
        [BoxGroup("Colour")] [Tooltip("The colour of the surfaces that face the player")]
        [ColorUsage(false, true)] [SerializeField] private Color bodyColour;
        [BoxGroup("Colour")] [Tooltip("The colour of the glow around the edges")]
        [ColorUsage(false, true)] [SerializeField] private Color edgeColour;

        internal event Action<string> Pressed;

        internal string ColourKey => colourKey;
        internal Color BodyColour => bodyColour;
        internal Color EdgeColour => edgeColour;

        private void OnEnable()
        {
            button.onClick.AddListener(Press);
        }

        private void OnDisable()
        {
            button.onClick.RemoveListener(Press);
        }

        /// <summary>
        /// Marks this colour as the one in use, or not
        /// </summary>
        internal void SetSelected(bool isSelected)
        {
            selectedIndicator.SetActive(isSelected);
        }

        private void Press()
        {
            Pressed?.Invoke(colourKey);
        }
    }
}
