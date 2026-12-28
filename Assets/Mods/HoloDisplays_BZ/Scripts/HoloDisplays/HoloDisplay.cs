using Sirenix.OdinInspector;
using UnityEngine;
using static DaftAppleGames.HoloDisplays.HoloDisplaysPlugin;

namespace DaftAppleGames.HoloDisplays
{
    /// <summary>
    /// Owns the selected object, rotation speed and scale of one Holo Display, and connects its console to its projector
    /// </summary>
    public class HoloDisplay : MonoBehaviour, IConstructable
    {
        [BoxGroup("Components")] [Required] [SerializeField] private HologramConsole console;
        [BoxGroup("Components")] [Required] [SerializeField] private HologramConsoleLift consoleLift;
        [BoxGroup("Components")] [Required] [SerializeField] private HologramProjector projector;
        [BoxGroup("Components")] [Required] [SerializeField] private PowerConsumer powerConsumer;

        [BoxGroup("Rotation Settings")] [SerializeField] private float defaultRotationSpeed = 10f;
        [BoxGroup("Rotation Settings")] [SerializeField] private float maxRotationSpeed = 50f;
        [BoxGroup("Rotation Settings")] [SerializeField] private float minRotationSpeed = -50f;
        [BoxGroup("Rotation Settings")] [SerializeField] private float rotationSpeedStep = 10f;

        // 1 is the size that fits the display
        [BoxGroup("Scale Settings")] [SerializeField] private float defaultScale = 1f;
        [BoxGroup("Scale Settings")] [SerializeField] private float maxScale = 1.5f;
        [BoxGroup("Scale Settings")] [SerializeField] private float minScale = 0.5f;
        [BoxGroup("Scale Settings")] [SerializeField] private float scaleStep = 0.1f;

        private string selectedKey;
        private HologramEntry selectedEntry;
        private float rotationSpeed;
        private float scale;
        private int catalogVersion;
        private int skipDirection = 1;
        private bool isInitialised;
        private bool isOn;

        private void Awake()
        {
            console.SetScreenActive(false);
        }

        private void OnEnable()
        {
            console.PreviousCategoryPressed += SelectPreviousCategory;
            console.NextCategoryPressed += SelectNextCategory;
            console.PreviousObjectPressed += SelectPrevious;
            console.NextObjectPressed += SelectNext;
            console.DecreaseSpeedPressed += DecreaseRotationSpeed;
            console.IncreaseSpeedPressed += IncreaseRotationSpeed;
            console.DecreaseScalePressed += DecreaseScale;
            console.IncreaseScalePressed += IncreaseScale;
            projector.HologramUnavailable += SkipUnavailable;
        }

        // The game disables this component while the display is not fully built
        private void OnDisable()
        {
            console.PreviousCategoryPressed -= SelectPreviousCategory;
            console.NextCategoryPressed -= SelectNextCategory;
            console.PreviousObjectPressed -= SelectPrevious;
            console.NextObjectPressed -= SelectNext;
            console.DecreaseSpeedPressed -= DecreaseRotationSpeed;
            console.IncreaseSpeedPressed -= IncreaseRotationSpeed;
            console.DecreaseScalePressed -= DecreaseScale;
            console.IncreaseScalePressed -= IncreaseScale;
            projector.HologramUnavailable -= SkipUnavailable;
            SetOn(false);
        }

        private void Update()
        {
            if (!isInitialised)
            {
                // The encyclopaedia may not be complete until loading ends
                if (WaitScreen.main && WaitScreen.main.items.Count > 0)
                {
                    return;
                }
                Initialise();
            }

            if (catalogVersion != HologramCatalog.Main.Version)
            {
                RefreshSelection();
            }

            bool isPowered = powerConsumer.IsPowered();
            if (isPowered != isOn)
            {
                SetOn(isPowered);
            }
        }

        /// <summary>
        /// Forgets the saved state when deconstruction starts, and saves it again if construction completes
        /// </summary>
        public void OnConstructedChanged(bool constructed)
        {
            if (!constructed)
            {
                SaveData.Displays.Remove(GetId());
            }
            else if (isInitialised)
            {
                Save();
            }
        }

        /// <summary>
        /// Allows deconstruction at any time
        /// </summary>
        public bool CanDeconstruct(out string reason)
        {
            reason = null;
            return true;
        }

        /// <summary>
        /// Stops the base piece that the display stands on from being deconstructed first
        /// </summary>
        public bool IsDeconstructionObstacle()
        {
            return true;
        }

        private void Initialise()
        {
            isInitialised = true;
            rotationSpeed = defaultRotationSpeed;
            scale = defaultScale;
            if (SaveData.Displays.TryGetValue(GetId(), out HoloDisplayState state))
            {
                selectedKey = state.ObjectKey;
                rotationSpeed = Mathf.Clamp(state.RotationSpeed, minRotationSpeed, maxRotationSpeed);
                scale = Mathf.Clamp(state.Scale, minScale, maxScale);
            }

            console.ApplyGameStyle();
            ApplyRotationSpeed();
            ApplyScale();
            RefreshSelection();
        }

        /// <summary>
        /// Finds the selected object in the catalogue, or the first available one if it isn't there
        /// </summary>
        private void RefreshSelection()
        {
            catalogVersion = HologramCatalog.Main.Version;
            if (HologramCatalog.Main.TryGetEntry(selectedKey, out HologramEntry entry))
            {
                bool isSameObject = !(selectedEntry is null) && selectedEntry.Key == entry.Key;
                SetEntry(entry, !isSameObject);
                return;
            }

            // An object that is no longer available stays in the save, in case the mod that added it returns
            bool isFirstSelection = string.IsNullOrEmpty(selectedKey);
            SetEntry(HologramCatalog.Main.GetFirst(), true);
            if (isFirstSelection && !(selectedEntry is null))
            {
                Save();
            }
        }

        private void SelectPreviousCategory()
        {
            skipDirection = 1;
            Select(HologramCatalog.Main.GetFirstInAdjacentCategory(selectedKey, -1));
        }

        private void SelectNextCategory()
        {
            skipDirection = 1;
            Select(HologramCatalog.Main.GetFirstInAdjacentCategory(selectedKey, 1));
        }

        private void SelectPrevious()
        {
            skipDirection = -1;
            Select(HologramCatalog.Main.GetAdjacent(selectedKey, -1));
        }

        private void SelectNext()
        {
            skipDirection = 1;
            Select(HologramCatalog.Main.GetAdjacent(selectedKey, 1));
        }

        /// <summary>
        /// Moves on from an object that can't be shown, in the direction the player was going
        /// </summary>
        private void SkipUnavailable()
        {
            HologramEntry entry = HologramCatalog.Main.GetAdjacent(selectedKey, skipDirection);
            if (!(entry is null) && entry.Key == selectedKey)
            {
                // Nothing else in this category can be shown
                entry = HologramCatalog.Main.GetFirstInAdjacentCategory(selectedKey, skipDirection);
            }
            Select(entry);
        }

        private void Select(HologramEntry entry)
        {
            if (entry is null || entry.Key == selectedKey)
            {
                return;
            }

            SetEntry(entry, true);
            Save();
        }

        private void SetEntry(HologramEntry entry, bool isNewObject)
        {
            selectedEntry = entry;
            if (!(entry is null))
            {
                selectedKey = entry.Key;
            }

            console.ShowObject(entry);
            console.SetCategoryButtons(!(entry is null) && HologramCatalog.Main.HasOtherCategory(entry.Category));
            if (isOn && isNewObject)
            {
                ShowHologram();
            }
        }

        private void IncreaseRotationSpeed()
        {
            ChangeRotationSpeed(rotationSpeedStep);
        }

        private void DecreaseRotationSpeed()
        {
            ChangeRotationSpeed(-rotationSpeedStep);
        }

        private void ChangeRotationSpeed(float change)
        {
            rotationSpeed = Mathf.Clamp(rotationSpeed + change, minRotationSpeed, maxRotationSpeed);
            ApplyRotationSpeed();
            Save();
        }

        private void ApplyRotationSpeed()
        {
            projector.RotationSpeed = rotationSpeed;
            console.SetSpeedButtons(rotationSpeed > minRotationSpeed, rotationSpeed < maxRotationSpeed);
        }

        private void IncreaseScale()
        {
            ChangeScale(scaleStep);
        }

        private void DecreaseScale()
        {
            ChangeScale(-scaleStep);
        }

        private void ChangeScale(float change)
        {
            // Rounded so that repeated steps land exactly on the limits
            scale = Mathf.Clamp(Mathf.Round((scale + change) * 100f) / 100f, minScale, maxScale);
            ApplyScale();
            Save();
        }

        private void ApplyScale()
        {
            projector.Scale = scale;
            console.SetScaleButtons(scale > minScale, scale < maxScale);
        }

        private void SetOn(bool on)
        {
            isOn = on;
            console.SetScreenActive(on);
            consoleLift.SetPowered(on);
            if (on)
            {
                ShowHologram();
            }
            else
            {
                projector.Hide();
            }
        }

        private void ShowHologram()
        {
            if (selectedEntry is null)
            {
                projector.Hide();
            }
            else
            {
                projector.Show(selectedEntry);
            }
        }

        private void Save()
        {
            SaveData.Displays[GetId()] = new HoloDisplayState { ObjectKey = selectedKey, RotationSpeed = rotationSpeed, Scale = scale };
        }

        private string GetId()
        {
            return GetComponent<PrefabIdentifier>().Id;
        }
    }
}
