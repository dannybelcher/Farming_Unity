/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid.ItemBoxes
{
    using Opsive.UltimateInventorySystem.Crafting;
    using UnityEngine;

    /// <summary>
    /// Recipe box UI which references a ItemBoxUI and set the main recipe output to it.
    /// </summary>
    public class FirstOutputRecipeBox : BoxModule<CraftingRecipe>
    {
        [Tooltip("The item box UI for the recipe output item.")]
        [SerializeField] protected ItemBoxObject m_ItemBoxObject;

        /// <summary>
        /// Set the recipe.
        /// </summary>
        /// <param name="info">The new recipe value.</param>
        public override void SetValue(CraftingRecipe info)
        {
            var itemAmounts = info?.DefaultOutput?.ItemAmounts;
            if (itemAmounts == null || itemAmounts.Count == 0) {
                Debug.LogWarning("Recipe is missing a main output item.");
                return;
            }

            m_ItemBoxObject.SetValue((itemAmounts[0], null));
        }

        /// <summary>
        /// Clear the box.
        /// </summary>
        public override void Clear()
        {
            m_ItemBoxObject.Clear();
        }
    }
}