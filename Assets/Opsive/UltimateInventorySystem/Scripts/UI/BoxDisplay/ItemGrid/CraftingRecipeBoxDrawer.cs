/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid
{
    using Opsive.UltimateInventorySystem.Crafting;
    using Opsive.UltimateInventorySystem.UI.DataContainers;
    using UnityEngine;
    using UnityEngine.Serialization;

    /// <summary>
    /// The crafting recipe box drawer.
    /// </summary>
    public class CraftingRecipeBoxDrawer : BoxDrawer<CraftingRecipe>
    {
        [FormerlySerializedAs("m_CategoriesRecipeBoxes")]
        [Tooltip("The categories recipe boxes.")]
        [SerializeField] protected CategoryRecipeBoxSet m_CategoryRecipeBoxSet;

        public CategoryRecipeBoxSet CategoryRecipeBoxSet => m_CategoryRecipeBoxSet;

        /// <summary>
        /// Get the recipe box prefab for the crafting recipe.
        /// </summary>
        /// <param name="craftingRecipe">The crafting recipe.</param>
        /// <returns>The prefab game object.</returns>
        public override GameObject GetBoxPrefabFor(CraftingRecipe craftingRecipe)
        {
            return m_CategoryRecipeBoxSet.FindRecipeBoxPrefabForItem(craftingRecipe);
        }

    }
}