using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Crafting;
using Nautilus.Utility;
using UnityEngine;
using static DaftAppleGames.HoloDisplays.HoloDisplaysPlugin;

namespace DaftAppleGames.HoloDisplays
{
    /// <summary>
    /// Static class for creating the Holo Display buildable
    /// </summary>
    internal static class HoloDisplayPrefab
    {
        private const string ClassId = "HoloDisplay";
        private const string PrefabAssetName = "HoloDisplay.prefab";
        private const string IconAssetName = "HoloDisplayIcon.png";
        private const string ModelName = "HoloDisplayModel";

        private static PrefabInfo info;

        internal static TechType TechType => info.TechType;

        /// <summary>
        /// Registers the Holo Display. Its name and description come from the localisation files.
        /// </summary>
        internal static void Register()
        {
            info = PrefabInfo
                .WithTechType(ClassId, null, null, unlockAtStart: true)
                .WithIcon(ModAssetUtils.GetObjectFromAssetBundle<Sprite>(IconAssetName) as Sprite);

            RecipeData recipe = new RecipeData(
                new Ingredient(TechType.Titanium, 2),
                new Ingredient(TechType.Glass, 1),
                new Ingredient(TechType.CopperWire, 1),
                new Ingredient(TechType.ComputerChip, 1));

            CustomPrefab holoDisplayPrefab = new CustomPrefab(info);
            holoDisplayPrefab.SetRecipe(recipe);
            holoDisplayPrefab.SetPdaGroupCategory(TechGroup.InteriorModules, TechCategory.InteriorModule);
            holoDisplayPrefab.SetGameObject(CreatePrefab);
            holoDisplayPrefab.Register();
        }

        private static GameObject CreatePrefab()
        {
            GameObject prefabGameObject = ModAssetUtils.GetPrefabInstanceFromAssetBundle(PrefabAssetName, false);
            GameObject model = prefabGameObject.transform.Find(ModelName).gameObject;

            MaterialUtils.ApplySNShaders(model);
            PrefabUtils.AddBasicComponents(prefabGameObject, ClassId, info.TechType, LargeWorldEntity.CellLevel.Medium);
            // While loading a save, the game can start this before the display is in its base, and would then move it out of the base
            prefabGameObject.GetComponent<LargeWorldEntity>().enabled = false;
            PrefabUtils.AddConstructable(
                prefabGameObject,
                info.TechType,
                ConstructableFlags.Ground | ConstructableFlags.Base | ConstructableFlags.Rotatable,
                model);
            return prefabGameObject;
        }
    }
}
