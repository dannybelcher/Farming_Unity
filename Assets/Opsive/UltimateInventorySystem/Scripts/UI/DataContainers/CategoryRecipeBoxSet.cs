/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.DataContainers
{
    using Opsive.UltimateInventorySystem.Core;
    using Opsive.UltimateInventorySystem.Crafting;
    using Opsive.UltimateInventorySystem.Storage;
    using Opsive.UltimateInventorySystem.UI.BoxDisplay;
    using System;
    using UnityEngine;

    /// <summary>
    /// A scriptable object to map Crafting categories to Recipe boxes.
    /// </summary>
    [CreateAssetMenu(fileName = "CategoryRecipeBoxSet", menuName = "Ultimate Inventory System/UI/Category Recipe Box Set", order = 1)]
    public class CategoryRecipeBoxSet : ScriptableObject, IDatabaseSwitcher
    {

        [Tooltip("The recipe box when the recipe is null.")]
        [SerializeField] protected GameObject m_EmptyRecipeBox;

        [Tooltip("The recipe box mapped to a recipe category.")]
        [SerializeField] protected CategoryRecipeBoxes[] m_CategoriesRecipeBoxes;

        public CategoryRecipeBoxes[] CategoriesRecipeBoxUIArray {
            get => m_CategoriesRecipeBoxes;
            set => m_CategoriesRecipeBoxes = value;
        }

        /// <summary>
        /// Find the recipe box UI prefab for the recipe specified.
        /// </summary>
        /// <param name="recipe">The recipe.</param>
        /// <returns>The prefab with the recipe box UI.</returns>
        public GameObject FindRecipeBoxPrefabForItem(CraftingRecipe recipe)
        {
            if (recipe == null) {
                if (m_EmptyRecipeBox == null) {
                    Debug.LogWarning($"The Empty Recipe Box must be specified.");
                }

                return m_EmptyRecipeBox;
            }

            var selectedCategoryRecipeBoxUI = new CategoryRecipeBoxes();
            for (int i = 0; i < m_CategoriesRecipeBoxes.Length; i++) {
                var category = m_CategoriesRecipeBoxes[i].Category;

                if (category == null) {
                    if (selectedCategoryRecipeBoxUI.Category == null) {
                        selectedCategoryRecipeBoxUI = m_CategoriesRecipeBoxes[i];
                    }
                    continue;
                }

                if (category.InherentlyContains(recipe) == false) { continue; }

                if (selectedCategoryRecipeBoxUI.Category != null
                   && category.InherentlyContains(selectedCategoryRecipeBoxUI.Category)) { continue; }

                selectedCategoryRecipeBoxUI = m_CategoriesRecipeBoxes[i];
            }

            if (selectedCategoryRecipeBoxUI.RecipeBoxPrefab == null
                || selectedCategoryRecipeBoxUI.RecipeBoxPrefab.GetComponent<BoxObject<CraftingRecipe>>() == null) {
                Debug.LogWarning($"Missing an itemBoxUi type for {recipe?.Category?.name} category.");
            }

            return selectedCategoryRecipeBoxUI.RecipeBoxPrefab;
        }

        /// <summary>
        /// Check if the object contained by this component are part of the database.
        /// </summary>
        /// <param name="database">The database.</param>
        /// <returns>True if all the objects in the component are part of that database.</returns>
        bool IDatabaseSwitcher.IsComponentValidForDatabase(InventorySystemDatabase database)
        {
            if (database == null) { return false; }

            for (int i = 0; i < m_CategoriesRecipeBoxes.Length; i++) {
                var category = m_CategoriesRecipeBoxes[i].Category;
                if (database.Contains(category)) { continue; }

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

            for (int i = 0; i < m_CategoriesRecipeBoxes.Length; i++) {
                var category = m_CategoriesRecipeBoxes[i].Category;
                if (database.Contains(category)) { continue; }

                category = database.FindSimilar(category);

                m_CategoriesRecipeBoxes[i] =
                    new CategoryRecipeBoxes(category,
                        m_CategoriesRecipeBoxes[i].RecipeBoxPrefab);

            }

            return null;
        }
    }

    /// <summary>
    /// The struct with a category and a game object.
    /// </summary>
    [Serializable]
    public struct CategoryRecipeBoxes
    {
        [Tooltip("The crafting category.")]
        [SerializeField] private CraftingCategory m_Category;


        [Tooltip("The recipe box prefab.")]
        [SerializeField] private GameObject m_RecipeBoxPrefab;

        public CraftingCategory Category => m_Category;
        public GameObject RecipeBoxPrefab => m_RecipeBoxPrefab;

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="category">The category.</param>
        /// <param name="recipeBoxPrefab">The prefab.</param>
        public CategoryRecipeBoxes(CraftingCategory category, GameObject recipeBoxPrefab)
        {
            m_Category = category;
            m_RecipeBoxPrefab = recipeBoxPrefab;
        }
    }
}