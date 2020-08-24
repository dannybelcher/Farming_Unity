/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid
{
    using Opsive.UltimateInventorySystem.Core;
    using Opsive.UltimateInventorySystem.Storage;
    using UnityEngine;

    /// <summary>
    /// Item Category Tab Control is used to organize an InventoryUI panel by ItemCategories.
    /// </summary>
    public class ItemCategoryTabControl : TabControl<ItemCategory>, IDatabaseSwitcher
    {
        /// <summary>
        /// Print an error message if categories are not valid.
        /// </summary>
        private void Awake()
        {
            InventorySystemManager.CheckIfComponentIsValidWithLoadedDatabase(this);
        }

        /// <summary>
        /// Draw the tab.
        /// </summary>
        /// <param name="tabToggle">The tab toggle.</param>
        /// <param name="category">The item Category.</param>
        protected override void DrawTabToggle(TabToggle tabToggle, ItemCategory category)
        {
            if (category == null) { return; }

            tabToggle.SetText(category.name);

            if (category.IsInitialized == false) { return; }

            if (category.TryGetCategoryAttributeValue<Sprite>("CategoryIcon", out var icon)) {
                tabToggle.SetIcon(icon);
            }
        }

        /// <summary>
        /// Check if the object contained by this component are part of the database.
        /// </summary>
        /// <param name="database">The database.</param>
        /// <returns>True if all the objects in the component are part of that database.</returns>
        bool IDatabaseSwitcher.IsComponentValidForDatabase(InventorySystemDatabase database)
        {
            if (database == null) { return false; }

            for (int i = 0; i < m_TabObjects.Length; i++) {
                if (database.Contains(m_TabObjects[i])) { continue; }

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

            for (int i = 0; i < m_TabObjects.Length; i++) {
                if (database.Contains(m_TabObjects[i])) { continue; }

                m_TabObjects[i] = database.FindSimilar(m_TabObjects[i]);
            }

            return null;
        }
    }
}
