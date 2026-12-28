using System;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DaftAppleGames.HoloDisplays
{
    /// <summary>
    /// The console's settings screen. It reports button presses, and shows what it is given.
    /// </summary>
    public class HologramSettingsScreen : MonoBehaviour
    {
        [BoxGroup("UI")] [Tooltip("The first is the colour of new displays")]
        [Required] [SerializeField] private HologramColourButton[] colourButtons;
        [BoxGroup("UI")] [Required] [SerializeField] private TextMeshProUGUI opacityText;
        [BoxGroup("UI")] [Required] [SerializeField] private Button decreaseOpacityButton;
        [BoxGroup("UI")] [Required] [SerializeField] private Button increaseOpacityButton;
        [BoxGroup("UI")] [Required] [SerializeField] private TextMeshProUGUI brightnessText;
        [BoxGroup("UI")] [Required] [SerializeField] private Button decreaseBrightnessButton;
        [BoxGroup("UI")] [Required] [SerializeField] private Button increaseBrightnessButton;
        [BoxGroup("UI")] [Required] [SerializeField] private Button applyToAllButton;
        [BoxGroup("UI")] [Required] [SerializeField] private Button okayButton;

        internal event Action<string> ColourPressed;
        internal event Action DecreaseOpacityPressed;
        internal event Action IncreaseOpacityPressed;
        internal event Action DecreaseBrightnessPressed;
        internal event Action IncreaseBrightnessPressed;
        internal event Action ApplyToAllPressed;
        internal event Action OkayPressed;

        private void OnEnable()
        {
            foreach (HologramColourButton colourButton in colourButtons)
            {
                colourButton.Pressed += SelectColour;
            }
            decreaseOpacityButton.onClick.AddListener(DecreaseOpacity);
            increaseOpacityButton.onClick.AddListener(IncreaseOpacity);
            decreaseBrightnessButton.onClick.AddListener(DecreaseBrightness);
            increaseBrightnessButton.onClick.AddListener(IncreaseBrightness);
            applyToAllButton.onClick.AddListener(ApplyToAll);
            okayButton.onClick.AddListener(Okay);
        }

        private void OnDisable()
        {
            foreach (HologramColourButton colourButton in colourButtons)
            {
                colourButton.Pressed -= SelectColour;
            }
            decreaseOpacityButton.onClick.RemoveListener(DecreaseOpacity);
            increaseOpacityButton.onClick.RemoveListener(IncreaseOpacity);
            decreaseBrightnessButton.onClick.RemoveListener(DecreaseBrightness);
            increaseBrightnessButton.onClick.RemoveListener(IncreaseBrightness);
            applyToAllButton.onClick.RemoveListener(ApplyToAll);
            okayButton.onClick.RemoveListener(Okay);
        }

        /// <summary>
        /// Returns the button for a colour, or the first one if the colour is unknown
        /// </summary>
        internal HologramColourButton GetColour(string colourKey)
        {
            foreach (HologramColourButton colourButton in colourButtons)
            {
                if (colourButton.ColourKey == colourKey)
                {
                    return colourButton;
                }
            }
            return colourButtons[0];
        }

        /// <summary>
        /// Marks the colour that is in use
        /// </summary>
        internal void ShowColour(HologramColourButton selectedColour)
        {
            foreach (HologramColourButton colourButton in colourButtons)
            {
                colourButton.SetSelected(colourButton == selectedColour);
            }
        }

        /// <summary>
        /// Shows the opacity, and disables a button when it is at its limit
        /// </summary>
        internal void ShowOpacity(int percentage, bool canDecrease, bool canIncrease)
        {
            opacityText.text = $"{percentage}%";
            decreaseOpacityButton.interactable = canDecrease;
            increaseOpacityButton.interactable = canIncrease;
        }

        /// <summary>
        /// Shows the brightness, and disables a button when it is at its limit
        /// </summary>
        internal void ShowBrightness(int percentage, bool canDecrease, bool canIncrease)
        {
            brightnessText.text = $"{percentage}%";
            decreaseBrightnessButton.interactable = canDecrease;
            increaseBrightnessButton.interactable = canIncrease;
        }

        private void SelectColour(string colourKey)
        {
            ColourPressed?.Invoke(colourKey);
        }

        private void DecreaseOpacity()
        {
            DecreaseOpacityPressed?.Invoke();
        }

        private void IncreaseOpacity()
        {
            IncreaseOpacityPressed?.Invoke();
        }

        private void DecreaseBrightness()
        {
            DecreaseBrightnessPressed?.Invoke();
        }

        private void IncreaseBrightness()
        {
            IncreaseBrightnessPressed?.Invoke();
        }

        private void ApplyToAll()
        {
            ApplyToAllPressed?.Invoke();
        }

        private void Okay()
        {
            OkayPressed?.Invoke();
        }
    }
}
