using System;
using Nautilus.Utility;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DaftAppleGames.HoloDisplays
{
    /// <summary>
    /// The console screen. It reports button presses, and shows what it is given.
    /// </summary>
    public class HologramConsole : MonoBehaviour
    {
        private const string NoObjectsTextKey = "HoloDisplay_NoObjects";
        private const string GameScreenPath = "EditScreen/Active";

        [BoxGroup("UI")] [Required] [SerializeField] private GameObject screen;
        [BoxGroup("UI")] [Tooltip("Lets the screen respond to the pointer")]
        [Required] [SerializeField] private CanvasGroup screenGroup;
        [BoxGroup("UI")] [Required] [SerializeField] private TextMeshProUGUI categoryText;
        [BoxGroup("UI")] [Required] [SerializeField] private Button previousCategoryButton;
        [BoxGroup("UI")] [Required] [SerializeField] private Button nextCategoryButton;
        [BoxGroup("UI")] [Required] [SerializeField] private TextMeshProUGUI objectNameText;
        [BoxGroup("UI")] [Required] [SerializeField] private Button previousObjectButton;
        [BoxGroup("UI")] [Required] [SerializeField] private Button nextObjectButton;
        [BoxGroup("UI")] [Required] [SerializeField] private Button decreaseRotationSpeedButton;
        [BoxGroup("UI")] [Required] [SerializeField] private Button increaseRotationSpeedButton;
        [BoxGroup("UI")] [Required] [SerializeField] private Button decreaseScaleButton;
        [BoxGroup("UI")] [Required] [SerializeField] private Button increaseScaleButton;
        [BoxGroup("UI")] [Required] [SerializeField] private Button settingsButton;
        [BoxGroup("UI")] [Required] [SerializeField] private HologramSettingsScreen settingsScreen;

        internal event Action PreviousCategoryPressed;
        internal event Action NextCategoryPressed;
        internal event Action PreviousObjectPressed;
        internal event Action NextObjectPressed;
        internal event Action DecreaseSpeedPressed;
        internal event Action IncreaseSpeedPressed;
        internal event Action DecreaseScalePressed;
        internal event Action IncreaseScalePressed;

        private void OnEnable()
        {
            previousCategoryButton.onClick.AddListener(PreviousCategory);
            nextCategoryButton.onClick.AddListener(NextCategory);
            previousObjectButton.onClick.AddListener(PreviousObject);
            nextObjectButton.onClick.AddListener(NextObject);
            decreaseRotationSpeedButton.onClick.AddListener(DecreaseRotationSpeed);
            increaseRotationSpeedButton.onClick.AddListener(IncreaseRotationSpeed);
            decreaseScaleButton.onClick.AddListener(DecreaseScale);
            increaseScaleButton.onClick.AddListener(IncreaseScale);
            settingsButton.onClick.AddListener(OpenSettings);
            settingsScreen.OkayPressed += CloseSettings;
        }

        private void OnDisable()
        {
            previousCategoryButton.onClick.RemoveListener(PreviousCategory);
            nextCategoryButton.onClick.RemoveListener(NextCategory);
            previousObjectButton.onClick.RemoveListener(PreviousObject);
            nextObjectButton.onClick.RemoveListener(NextObject);
            decreaseRotationSpeedButton.onClick.RemoveListener(DecreaseRotationSpeed);
            increaseRotationSpeedButton.onClick.RemoveListener(IncreaseRotationSpeed);
            decreaseScaleButton.onClick.RemoveListener(DecreaseScale);
            increaseScaleButton.onClick.RemoveListener(IncreaseScale);
            settingsButton.onClick.RemoveListener(OpenSettings);
            settingsScreen.OkayPressed -= CloseSettings;
        }

        /// <summary>
        /// Turns the screen on or off. Turning it off also releases the player's cursor.
        /// </summary>
        internal void SetScreenActive(bool isActive)
        {
            screen.SetActive(isActive);
        }

        /// <summary>
        /// Shows or hides the buttons. While they are hidden, the screen still shows the category and object names but can't be used.
        /// Either way, it goes back to the main screen if the settings were open.
        /// </summary>
        internal void SetButtonsActive(bool isActive)
        {
            CloseSettings();
            screenGroup.blocksRaycasts = isActive;
            previousCategoryButton.gameObject.SetActive(isActive);
            nextCategoryButton.gameObject.SetActive(isActive);
            previousObjectButton.gameObject.SetActive(isActive);
            nextObjectButton.gameObject.SetActive(isActive);
            decreaseRotationSpeedButton.gameObject.SetActive(isActive);
            increaseRotationSpeedButton.gameObject.SetActive(isActive);
            decreaseScaleButton.gameObject.SetActive(isActive);
            increaseScaleButton.gameObject.SetActive(isActive);
            settingsButton.gameObject.SetActive(isActive);
        }

        /// <summary>
        /// Replaces the exported font and image material, which don't display correctly in the game, with the game's own
        /// </summary>
        internal void ApplyGameStyle()
        {
            FontUtils.SetFontInChildren(screen, FontUtils.Aller_Rg);
            Material gameMaterial = GetGameScreenMaterial();
            foreach (Image image in screen.GetComponentsInChildren<Image>(true))
            {
                image.material = gameMaterial;
            }
        }

        /// <summary>
        /// Returns the material that the game's own moonpool upgrade console uses for its screen
        /// </summary>
        private static Material GetGameScreenMaterial()
        {
            // The game loads every base piece before it creates a base
            Transform upgradeConsole = Base.pieces[(int)Base.Piece.MoonpoolUpgradeConsole].prefab;
            return upgradeConsole.Find(GameScreenPath).GetComponent<Image>().material;
        }

        /// <summary>
        /// Shows the category and name of the selected object, or a message if it is null because none are available
        /// </summary>
        internal void ShowObject(HologramEntry entry)
        {
            bool isAvailable = !(entry is null);
            objectNameText.text = isAvailable ? entry.Name : Language.main.Get(NoObjectsTextKey);
            previousObjectButton.interactable = isAvailable;
            nextObjectButton.interactable = isAvailable;
            categoryText.text = isAvailable ? entry.CategoryName : string.Empty;
        }

        /// <summary>
        /// Disables the category buttons when there is no other category to change to
        /// </summary>
        internal void SetCategoryButtons(bool canChange)
        {
            previousCategoryButton.interactable = canChange;
            nextCategoryButton.interactable = canChange;
        }

        /// <summary>
        /// Disables a speed button when the speed is at its limit
        /// </summary>
        internal void SetSpeedButtons(bool canDecrease, bool canIncrease)
        {
            decreaseRotationSpeedButton.interactable = canDecrease;
            increaseRotationSpeedButton.interactable = canIncrease;
        }

        /// <summary>
        /// Disables a scale button when the scale is at its limit
        /// </summary>
        internal void SetScaleButtons(bool canDecrease, bool canIncrease)
        {
            decreaseScaleButton.interactable = canDecrease;
            increaseScaleButton.interactable = canIncrease;
        }

        private void OpenSettings()
        {
            SetSettingsOpen(true);
        }

        private void CloseSettings()
        {
            SetSettingsOpen(false);
        }

        private void SetSettingsOpen(bool isOpen)
        {
            screenGroup.gameObject.SetActive(!isOpen);
            settingsScreen.gameObject.SetActive(isOpen);
        }

        private void IncreaseRotationSpeed()
        {
            IncreaseSpeedPressed?.Invoke();
        }

        private void DecreaseRotationSpeed()
        {
            DecreaseSpeedPressed?.Invoke();
        }

        private void IncreaseScale()
        {
            IncreaseScalePressed?.Invoke();
        }

        private void DecreaseScale()
        {
            DecreaseScalePressed?.Invoke();
        }

        private void NextCategory()
        {
            NextCategoryPressed?.Invoke();
        }

        private void PreviousCategory()
        {
            PreviousCategoryPressed?.Invoke();
        }

        private void NextObject()
        {
            NextObjectPressed?.Invoke();
        }

        private void PreviousObject()
        {
            PreviousObjectPressed?.Invoke();
        }

#if UNITY_EDITOR
        [Button("Inc Rotation")]
        private void IncRotation()
        {
            IncreaseRotationSpeed();
        }
        
        [Button("Dec Rotation")]
        private void DecRotation()
        {
            DecreaseRotationSpeed();
        }
#endif
    }
}