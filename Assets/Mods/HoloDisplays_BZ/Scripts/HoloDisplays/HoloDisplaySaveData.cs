using System.Collections.Generic;
using Nautilus.Json;
using Nautilus.Json.Attributes;

namespace DaftAppleGames.HoloDisplays
{
    /// <summary>
    /// The saved state of every Holo Display, by the ID of its PrefabIdentifier
    /// </summary>
    [FileName("HoloDisplays")]
    internal class HoloDisplaySaveData : SaveDataCache
    {
        public Dictionary<string, HoloDisplayState> Displays { get; set; } = new Dictionary<string, HoloDisplayState>();
    }
}
