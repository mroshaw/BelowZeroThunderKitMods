namespace DaftAppleGames.HoloDisplays
{
    /// <summary>
    /// An unlocked encyclopaedia entry that can be shown as a hologram
    /// </summary>
    internal class HologramEntry
    {
        internal string Key { get; }
        internal string Category { get; }
        internal string CategoryName { get; }
        internal string Name { get; }
        internal TechType TechType { get; }

        /// <summary>
        /// The child of the source prefab to show, or null to show the whole prefab
        /// </summary>
        internal string ModelPath { get; }

        internal HologramEntry(string key, string category, string categoryName, string name, TechType techType, string modelPath)
        {
            Key = key;
            Category = category;
            CategoryName = categoryName;
            Name = name;
            TechType = techType;
            ModelPath = modelPath;
        }
    }
}
