/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Demo.Interaction.Interactables
{
    using Opsive.Shared.Utility;
    using Opsive.UltimateInventorySystem.Core;
    using Opsive.UltimateInventorySystem.Crafting;
    using Opsive.UltimateInventorySystem.Demo.UI.Menus.Crafting;
    using Opsive.UltimateInventorySystem.Interactions;
    using Opsive.UltimateInventorySystem.Storage;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>
    /// Crafting interactable behavior.
    /// </summary>
    public class CraftingInteractableBehavior : MenuInteractableBehavior, IDatabaseSwitcher
    {
        [Tooltip("The crafting menu.")]
        [SerializeField] protected CraftingMenu m_CraftingMenu;
        [Tooltip("The recipes to display in the menu.")]
        [SerializeField] protected CraftingRecipe[] m_MiscellanousRecipes;
        [Tooltip("The recipes with the categories specified will be visible in the menu.")]
        [SerializeField] protected CraftingCategory[] m_RecipeCategories;

        protected CraftingRecipe[] m_Recipes;

        /// <summary>
        /// Initialize.
        /// </summary>
        protected override void Start()
        {
            base.Start();

            if ((this as IDatabaseSwitcher).IsComponentValidForDatabase(InventorySystemManager.Instance.Database) == false) {
                Debug.LogError("The Crafting interactable behavior has recipes and crafting categories from the wrong database, please fix it.");
                return;
            }

            var recipeList = new List<CraftingRecipe>(m_MiscellanousRecipes);

            for (int i = 0; i < m_RecipeCategories.Length; i++) {
                var pooledArray = GenericObjectPool.Get<CraftingRecipe[]>();
                var recipesCount = m_RecipeCategories[i].GetAllChildrenElements(ref pooledArray);
                for (int j = 0; j < recipesCount; j++) {
                    recipeList.Add(pooledArray[j]);
                }
                GenericObjectPool.Return(pooledArray);
            }

            m_Recipes = recipeList.ToArray();
        }

        /// <summary>
        /// Open the craft menu on interact.
        /// </summary>
        /// <param name="interactor">The interactor.</param>
        protected override void OnInteractInternal(IInteractor interactor)
        {
            if (!(interactor is IInteractorWithInventory interactorWithInventory)) { return; }

            m_CraftingMenu.SetClientInventory(interactorWithInventory.Inventory);
            m_CraftingMenu.SetRecipes(m_Recipes);
            m_PanelManager.OpenMenu(m_CraftingMenu);
        }

        /// <summary>
        /// Check if the object contained by this component are part of the database.
        /// </summary>
        /// <param name="database">The database.</param>
        /// <returns>True if all the objects in the component are part of that database.</returns>
        bool IDatabaseSwitcher.IsComponentValidForDatabase(InventorySystemDatabase database)
        {
            if (database == null) { return false; }

            for (int i = 0; i < m_MiscellanousRecipes.Length; i++) {
                if (database.Contains(m_MiscellanousRecipes[i])) { continue; }

                return false;
            }

            for (int i = 0; i < m_RecipeCategories.Length; i++) {
                if (database.Contains(m_RecipeCategories[i])) { continue; }

                return false;
            }

            return true;
        }

        /// <summary>
        /// Replace any object that is not in the database by an equivalent object in the specified database.
        /// </summary>
        /// <param name="database">The database.</param>
        /// <returns>The objects that have been changed.</returns>
        ModifiedObjectWithDatabaseObjects IDatabaseSwitcher.ReplaceInventoryObjectsBySelectedDatabaseEquivalents(InventorySystemDatabase database)
        {
            if (database == null) { return null; }

            for (int i = 0; i < m_MiscellanousRecipes.Length; i++) {
                if (database.Contains(m_MiscellanousRecipes[i])) { continue; }

                m_MiscellanousRecipes[i] = database.FindSimilar(m_MiscellanousRecipes[i]);
            }

            for (int i = 0; i < m_RecipeCategories.Length; i++) {
                if (database.Contains(m_RecipeCategories[i])) { continue; }

                m_RecipeCategories[i] = database.FindSimilar(m_RecipeCategories[i]);
            }

            return null;
        }
    }
}
