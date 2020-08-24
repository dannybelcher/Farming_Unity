/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.DataContainers
{
    using Opsive.UltimateInventorySystem.Core;
    using Opsive.UltimateInventorySystem.Storage;
    using System;
    using UnityEngine;

    /// <summary>
    /// A scriptable object used to map item categories to item boxes.
    /// </summary>
    [CreateAssetMenu(fileName = "CategoryItemBoxSet", menuName = "Ultimate Inventory System/UI/Category Item Box Set", order = 1)]
    public class CategoryItemBoxSet : ScriptableObject, IDatabaseSwitcher
    {
        [Tooltip("The item box when the item is null.")]
        [SerializeField] protected GameObject m_EmptyItemBoxUI;

        [Tooltip("The item box mapped to an itemCategory.")]
        [SerializeField] protected CategoryItemBoxes[] m_CategoriesItemBoxes;

        public CategoryItemBoxes[] CategoriesItemBoxUIArray {
            get => m_CategoriesItemBoxes;
            set => m_CategoriesItemBoxes = value;
        }

        /// <summary>
        /// Return the prefab that matches the item category best.
        /// </summary>
        /// <param name="item">The item.</param>
        /// <returns>The prefab containing an item box UI.</returns>
        public GameObject FindItemBoxUIPrefabForItem(Item item)
        {
            if (item == null) {
                if (m_EmptyItemBoxUI == null) {
                    Debug.LogWarning($"The Empty Item Box must be specified.");
                }

                return m_EmptyItemBoxUI;
            }

            var selectedCategoryItemBoxUI = new CategoryItemBoxes();
            for (int i = 0; i < m_CategoriesItemBoxes.Length; i++) {
                var category = m_CategoriesItemBoxes[i].Category;

                if (category == null) {
                    if (selectedCategoryItemBoxUI.Category == null) {
                        selectedCategoryItemBoxUI = m_CategoriesItemBoxes[i];
                    }
                    continue;
                }

                if (category.InherentlyContains(item) == false) { continue; }

                if (selectedCategoryItemBoxUI.Category != null
                    && selectedCategoryItemBoxUI.Category.InherentlyContains(category) == false) { continue; }

                selectedCategoryItemBoxUI = m_CategoriesItemBoxes[i];
            }

            if (selectedCategoryItemBoxUI.ItemBoxPrefab == null) {
                Debug.LogWarning($"Missing an itemBoxUi type for {item?.Category?.name} category.");
            }

            return selectedCategoryItemBoxUI.ItemBoxPrefab;
        }

        /// <summary>
        /// Check if the object contained by this component are part of the database.
        /// </summary>
        /// <param name="database">The database.</param>
        /// <returns>True if all the objects in the component are part of that database.</returns>
        bool IDatabaseSwitcher.IsComponentValidForDatabase(InventorySystemDatabase database)
        {
            if (database == null) { return false; }

            for (int i = 0; i < m_CategoriesItemBoxes.Length; i++) {
                var category = m_CategoriesItemBoxes[i].Category;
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

            for (int i = 0; i < m_CategoriesItemBoxes.Length; i++) {
                var category = m_CategoriesItemBoxes[i].Category;
                if (database.Contains(category)) { continue; }

                category = database.FindSimilar(category);

                m_CategoriesItemBoxes[i] =
                    new CategoryItemBoxes(category,
                        m_CategoriesItemBoxes[i].ItemBoxPrefab);

            }

            return null;
        }
    }

    /// <summary>
    /// An struct with an ItemCategory and a Game Object.
    /// </summary>
    [Serializable]
    public struct CategoryItemBoxes
    {
        [Tooltip("The item category.")]
        [SerializeField] private ItemCategory m_Category;

        [Tooltip("The item box UI prefab.")]
        [SerializeField] private GameObject m_ItemBoxPrefab;

        public ItemCategory Category => m_Category;
        public GameObject ItemBoxPrefab => m_ItemBoxPrefab;

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="category">The category.</param>
        /// <param name="itemBoxPrefab">The prefab.</param>
        public CategoryItemBoxes(ItemCategory category, GameObject itemBoxPrefab)
        {
            m_Category = category;
            m_ItemBoxPrefab = itemBoxPrefab;
        }
    }
}
