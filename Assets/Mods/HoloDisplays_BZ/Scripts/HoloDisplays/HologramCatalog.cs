using System;
using System.Collections.Generic;
using static DaftAppleGames.HoloDisplays.HoloDisplaysPlugin;

namespace DaftAppleGames.HoloDisplays
{
    /// <summary>
    /// The ordered list of unlocked objects that have a prefab, shared by all Holo Displays
    /// </summary>
    internal class HologramCatalog
    {
        private const string SeaglideModelPath = "3rd Person Model";
        private const string FloraPath = "Research/Lifeforms/Flora";
        private const string PowerPath = "Tech/Power";
        private const string HabitatsPath = "Tech/Habitats";
        private const string AlienDataPath = "Research/Precursor";
        private const string SamPath = "DownloadedData/Sam";
        private const string AlienArtefactsNameKey = "HoloDisplay_AlienArtefacts";

        private readonly List<HologramEntry> entries = new List<HologramEntry>();

        // Found to have nothing to show when they were selected, so they are skipped for the rest of the session
        private readonly HashSet<string> unusableKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private Dictionary<string, PDAEncyclopedia.Entry> sessionEntries;
        private bool isOutOfDate;

        internal static HologramCatalog Main { get; } = new HologramCatalog();

        /// <summary>
        /// Goes up each time the list may have changed, so that displays know when to look again
        /// </summary>
        internal int Version { get; private set; }

        /// <summary>
        /// Leaves an entry out from now on, because its prefab can't be shown as a hologram
        /// </summary>
        internal void MarkUnusable(string key)
        {
            unusableKeys.Add(key);
        }

        /// <summary>
        /// Finds an available entry by its encyclopaedia key
        /// </summary>
        internal bool TryGetEntry(string key, out HologramEntry entry)
        {
            Refresh();
            int index = IndexOf(key);
            entry = index < 0 ? null : entries[index];
            return index >= 0;
        }

        /// <summary>
        /// Returns the first available entry, or null if there are none
        /// </summary>
        internal HologramEntry GetFirst()
        {
            Refresh();
            return entries.Find(IsUsable);
        }

        /// <summary>
        /// Returns the entry before (-1) or after (1) the given one in its category, wrapping at the ends,
        /// or null if there are none
        /// </summary>
        internal HologramEntry GetAdjacent(string key, int direction)
        {
            Refresh();
            int startIndex = IndexOf(key);
            if (startIndex < 0)
            {
                return GetFirst();
            }

            // Ends at the given entry itself if there are no others in its category
            string category = entries[startIndex].Category;
            int index = startIndex;
            do
            {
                index = GetAdjacentIndex(index, direction);
            }
            while (index != startIndex && !(IsInCategory(entries[index], category) && IsUsable(entries[index])));
            return entries[index];
        }

        /// <summary>
        /// Returns the first entry of the category before (-1) or after (1) the given entry's, wrapping at the ends,
        /// or null if there are none
        /// </summary>
        internal HologramEntry GetFirstInAdjacentCategory(string key, int direction)
        {
            Refresh();
            int startIndex = IndexOf(key);
            if (startIndex < 0)
            {
                return GetFirst();
            }

            // Each category's entries are together in the list. Ends where it started if there is only one category.
            string category = entries[startIndex].Category;
            int index = startIndex;
            do
            {
                index = GetAdjacentIndex(index, direction);
            }
            while (index != startIndex && (IsInCategory(entries[index], category) || !IsUsable(entries[index])));

            string adjacentCategory = entries[index].Category;
            return entries.Find(entry => IsInCategory(entry, adjacentCategory) && IsUsable(entry));
        }

        /// <summary>
        /// Returns true if there is another category to change to
        /// </summary>
        internal bool HasOtherCategory(string category)
        {
            Refresh();
            return entries.Exists(entry => !IsInCategory(entry, category) && IsUsable(entry));
        }

        private int GetAdjacentIndex(int index, int direction)
        {
            return (index + direction + entries.Count) % entries.Count;
        }

        private static bool IsInCategory(HologramEntry entry, string category)
        {
            return string.Equals(entry.Category, category, StringComparison.OrdinalIgnoreCase);
        }

        private bool IsUsable(HologramEntry entry)
        {
            return !unusableKeys.Contains(entry.Key);
        }

        private int IndexOf(string key)
        {
            return entries.FindIndex(entry => string.Equals(entry.Key, key, StringComparison.OrdinalIgnoreCase));
        }

        private void Refresh()
        {
            // The game creates a new collection, and drops all event handlers, for each loaded game
            if (!ReferenceEquals(sessionEntries, PDAEncyclopedia.entries))
            {
                sessionEntries = PDAEncyclopedia.entries;
                unusableKeys.Clear();
                PDAEncyclopedia.onAdd += OnEntryAdded;
                Language.OnLanguageChanged -= MarkOutOfDate;
                Language.OnLanguageChanged += MarkOutOfDate;
                isOutOfDate = true;
            }

            if (isOutOfDate)
            {
                isOutOfDate = false;
                Build();
            }
        }

        private void OnEntryAdded(CraftNode node, bool verbose)
        {
            MarkOutOfDate();
        }

        private void MarkOutOfDate()
        {
            isOutOfDate = true;
            Version++;
        }

        private void Build()
        {
            entries.Clear();
            Dictionary<string, TechType> scannerTechTypes = GetScannerTechTypes();

            Dictionary<string, PDAEncyclopedia.Entry>.Enumerator unlockedEntries = PDAEncyclopedia.GetEntries();
            while (unlockedEntries.MoveNext())
            {
                // Many entries are only text, and are left out because they have no prefab
                if (PDAEncyclopedia.GetEntryData(unlockedEntries.Current.Key, out PDAEncyclopedia.EntryData entryData) &&
                    TryCreateEntry(entryData, scannerTechTypes, out HologramEntry entry))
                {
                    entries.Add(entry);
                }
            }

            entries.Sort(CompareEntries);
            ModDebugLog.LogDebug($"Hologram catalogue built with {entries.Count} entries.");
        }

        private static bool TryCreateEntry(PDAEncyclopedia.EntryData entryData,
            Dictionary<string, TechType> scannerTechTypes, out HologramEntry entry)
        {
            entry = null;

            // Sam's items are left out, because they don't make good holograms
            if (string.Equals(entryData.path, SamPath, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            // Some objects can't be scanned, but their entry has the same name as their TechType
            if (!scannerTechTypes.TryGetValue(entryData.key, out TechType techType) &&
                !(TechTypeExtensions.FromString(entryData.key, out techType, true) && HasPrefab(techType)))
            {
                return false;
            }

            string modelPath = techType == TechType.Seaglide ? SeaglideModelPath : null;
            string name = Language.main.Get($"Ency_{entryData.key}");
            string category = GetCategory(entryData.path);
            string categoryName = Language.main.Get(GetCategoryNameKey(category));
            entry = new HologramEntry(entryData.key, category, categoryName, name, techType, modelPath);
            return true;
        }

        /// <summary>
        /// Returns the category for an encyclopaedia path. The three kinds of flora share one,
        /// and power goes with the habitats.
        /// </summary>
        private static string GetCategory(string path)
        {
            if (path.StartsWith($"{FloraPath}/", StringComparison.OrdinalIgnoreCase))
            {
                return FloraPath;
            }

            return string.Equals(path, PowerPath, StringComparison.OrdinalIgnoreCase) ? HabitatsPath : path;
        }

        /// <summary>
        /// Returns the localisation key for a category's name. The game calls the alien objects "Alien Data".
        /// </summary>
        private static string GetCategoryNameKey(string category)
        {
            return string.Equals(category, AlienDataPath, StringComparison.OrdinalIgnoreCase)
                ? AlienArtefactsNameKey
                : $"EncyPath_{category}";
        }

        /// <summary>
        /// Links each encyclopaedia key to a TechType that has a prefab. Whole objects are preferred to fragments.
        /// </summary>
        private static Dictionary<string, TechType> GetScannerTechTypes()
        {
            Dictionary<string, TechType> techTypes = new Dictionary<string, TechType>(StringComparer.OrdinalIgnoreCase);
            AddScannerTechTypes(techTypes, false);
            AddScannerTechTypes(techTypes, true);
            return techTypes;
        }

        private static void AddScannerTechTypes(Dictionary<string, TechType> techTypes, bool fragments)
        {
            Dictionary<TechType, PDAScanner.EntryData>.Enumerator scannerEntries = PDAScanner.GetAllEntriesData();
            while (scannerEntries.MoveNext())
            {
                PDAScanner.EntryData scannerEntry = scannerEntries.Current.Value;
                if (scannerEntry.isFragment != fragments || string.IsNullOrEmpty(scannerEntry.encyclopedia) ||
                    techTypes.ContainsKey(scannerEntry.encyclopedia))
                {
                    continue;
                }

                TechType techType = fragments ? scannerEntry.blueprint : scannerEntry.key;
                if (HasPrefab(techType))
                {
                    techTypes.Add(scannerEntry.encyclopedia, techType);
                }
            }
        }

        private static bool HasPrefab(TechType techType)
        {
            return !string.IsNullOrEmpty(CraftData.GetClassIdForTechType(techType));
        }

        private static int CompareEntries(HologramEntry first, HologramEntry second)
        {
            int result = string.Compare(first.CategoryName, second.CategoryName, StringComparison.CurrentCultureIgnoreCase);
            if (result == 0)
            {
                // Keeps categories apart if two have the same name
                result = string.Compare(first.Category, second.Category, StringComparison.OrdinalIgnoreCase);
            }
            return result != 0
                ? result
                : string.Compare(first.Name, second.Name, StringComparison.CurrentCultureIgnoreCase);
        }
    }
}
