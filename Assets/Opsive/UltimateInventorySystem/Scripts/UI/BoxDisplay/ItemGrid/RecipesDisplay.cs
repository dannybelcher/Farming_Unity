/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid
{
    using Opsive.UltimateInventorySystem.Core;
    using Opsive.UltimateInventorySystem.Crafting;
    using System.Collections.Generic;

    /// <summary>
    /// Recipe display is a grid of crafting recipes.
    /// </summary>
    public class RecipesDisplay : GridDisplay<CraftingRecipe>, IGridDisplayWithItemCategory
    {
        protected CraftingRecipe[] m_AvailableRecipes;
        protected CraftingCategory m_DisplayCategory;
        protected ItemCategory m_DisplayItemCategory;

        protected bool m_FilterByRecipeCategory = true;

        public IReadOnlyList<CraftingRecipe> AvailableRecipes => m_AvailableRecipes;
        public CraftingCategory CategoryDisplay => m_DisplayCategory;
        public ItemCategory ItemCategoryDisplay => m_DisplayItemCategory;

        /// <summary>
        /// Set the available recipes.
        /// </summary>
        /// <param name="recipes">The recipes.</param>
        public void SetAvailableRecipes(CraftingRecipe[] recipes)
        {
            m_AvailableRecipes = recipes;
        }

        /// <summary>
        /// Set the recipe category to display.
        /// </summary>
        /// <param name="category">The crafting category.</param>
        public void SetRecipeCategoryDisplay(CraftingCategory category)
        {
            m_DisplayCategory = category;
            m_FilterByRecipeCategory = true;
            RefreshElements();
        }

        /// <summary>
        /// Set the itemCategory to display
        /// </summary>
        /// <param name="itemCategory">The itemCategory.</param>
        public void SetItemCategoryDisplay(ItemCategory itemCategory)
        {
            m_DisplayItemCategory = itemCategory;
            m_FilterByRecipeCategory = false;
            RefreshElements();
        }

        /// <summary>
        /// Refresh the display.
        /// </summary>
        protected override void RefreshElements()
        {
            m_Elements.Clear();
            if (m_AvailableRecipes == null) { return; }

            for (int i = 0; i < m_AvailableRecipes.Length; i++) {

                if (m_FilterByRecipeCategory) {
                    if (m_DisplayCategory != null
                        && !m_DisplayCategory.InherentlyContains(m_AvailableRecipes[i])) {
                        continue;
                    }
                } else {

                    if (m_AvailableRecipes[i].DefaultOutput.ItemAmounts.Count <= 0) { continue; }

                    var firstOutput = m_AvailableRecipes[i].DefaultOutput.ItemAmounts[0].Item;

                    if (m_DisplayItemCategory != null
                        && !m_DisplayItemCategory.InherentlyContains(firstOutput)) {
                        continue;
                    }
                }
                m_Elements.Add(m_AvailableRecipes[i]);
            }
        }
    }
}