/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Editor.Inspectors
{
    using Opsive.UltimateInventorySystem.Core;
    using Opsive.UltimateInventorySystem.Editor.VisualElements;
    using Opsive.UltimateInventorySystem.ItemActions;
    using Opsive.UltimateInventorySystem.Storage;
    using System;
    using System.Collections.Generic;
    using UnityEditor;
    using UnityEngine.UIElements;

    /// <summary>
    /// Custom editor to display the category item actions.
    /// </summary>
    [CustomEditor(typeof(CategoryItemActions), true)]
    public class CategoryItemActionsInspector : DatabaseInspectorBase
    {
        protected const string c_ItemCategory = "m_ItemCategory";
        protected const string c_ItemActions = "m_ItemActionCollection";

        protected override List<string> PropertiesToExclude => new List<string>() { c_ItemCategory, c_ItemActions };

        protected CategoryItemActions m_CategoryItemActions;
        private ItemCategoryField m_ItemCategoryField;

        /// <summary>
        /// Initialize the inspector when it is first selected.
        /// </summary>
        protected override void InitializeInspector()
        {
            m_CategoryItemActions = target as CategoryItemActions;

            base.InitializeInspector();
        }

        /// <summary>
        /// Create the inspector.
        /// </summary>
        /// <param name="container">The parent container.</param>
        protected override void CreateInspector(VisualElement container)
        {

            var itemActionCollection = m_CategoryItemActions.ItemActionCollection;

            m_ItemCategoryField = new ItemCategoryField(
                "Item Category",
                m_DatabaseField.value as InventorySystemDatabase,
                new (string, Action<ItemCategory>)[]
                {
                    ("Set Category", (x) =>
                    {
                        m_CategoryItemActions.ItemCategory = x;
                        m_ItemCategoryField.Refresh(m_CategoryItemActions.ItemCategory);
                        Shared.Editor.Utility.InspectorUtility.SetDirty(m_CategoryItemActions);
                    })
                },
                (x) => true);
            m_ItemCategoryField.Refresh(m_CategoryItemActions.ItemCategory);

            container.Add(m_ItemCategoryField);

            if (itemActionCollection == null) {
                itemActionCollection = new ItemActionCollection();
                m_CategoryItemActions.ItemActionCollection = itemActionCollection;
            }

            var itemActionsField = new ItemActionCollectionField(m_CategoryItemActions, itemActionCollection, "Item Actions", null);

            container.Add(itemActionsField);
        }
    }
}