using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using UnityEngine;
using static DaftAppleGames.MoreAquariums.MoreAquariumsPlugin;

namespace DaftAppleGames.MoreAquariums
{
    /// <summary>
    /// Provides registration shared by Observatory-derived aquarium base pieces.
    /// </summary>
    public abstract class BaseAquariumPrefab
    {
        private const TechType CloneTechType = TechType.BaseObservatory;

        /// <summary>
        /// Registers an unchanged Observatory clone as a custom base piece.
        /// </summary>
        internal static PrefabInfo RegisterInternal(string classId,
            string iconAssetName, RecipeData recipeData)
        {
            PrefabInfo info = PrefabInfo
                .WithTechType(classId, null, null, unlockAtStart: true)
                .WithIcon(ModAssetUtils.GetObjectFromAssetBundle<Sprite>(iconAssetName) as Sprite);
            CustomPrefab baseAquariumPrefab = new CustomPrefab(info);

            CloneTemplate observatoryTemplate = new CloneTemplate(
                baseAquariumPrefab.Info, CloneTechType)
            {
                ModifyPrefab = prefabGameObject => ConfigureClonedPrefab(
                    prefabGameObject, classId, info.TechType)
            };

            baseAquariumPrefab.SetGameObject(observatoryTemplate);
            baseAquariumPrefab.SetRecipe(recipeData);
            baseAquariumPrefab.SetPdaGroupCategoryAfter(
                TechGroup.BasePieces, TechCategory.BasePiece, CloneTechType);
            baseAquariumPrefab.Register();

            ModDebugLog.LogDebug(
                $"{classId} prototype registered as an unchanged Observatory clone.");
            return info;
        }

        /// <summary>
        /// Applies the custom identity and confirms that the clone remains constructable.
        /// </summary>
        private static void ConfigureClonedPrefab(GameObject prefabGameObject,
            string classId, TechType techType)
        {
            if (!prefabGameObject)
            {
                ModDebugLog.LogError(
                    $"Could not create the {classId} Observatory clone.");
                return;
            }

            BaseDeconstructable[] deconstructableComponents =
                prefabGameObject.GetComponentsInChildren<BaseDeconstructable>(true);
            foreach (BaseDeconstructable deconstructableComponent in
                     deconstructableComponents)
            {
                deconstructableComponent.recipe = techType;
            }

            Constructable constructable = prefabGameObject.GetComponent<Constructable>();
            if (!constructable)
            {
                ModDebugLog.LogError(
                    $"The {classId} Observatory clone has no Constructable component.");
                return;
            }

            if (!constructable.model)
            {
                ModDebugLog.LogError(
                    $"The {classId} Observatory clone has no construction model.");
                return;
            }

            if (!constructable.model.GetComponent<BaseAquariumGhost>())
            {
                constructable.model.AddComponent<BaseAquariumGhost>();
            }

            ModDebugLog.LogDebug(
                $"Validated {classId} clone. Model: {constructable.model.name}. " +
                $"Updated {deconstructableComponents.Length} deconstructable recipes and " +
                $"added the base aquarium ghost marker.");
        }
    }
}
