/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Editor.Inspectors
{
    using Opsive.UltimateInventorySystem.Core;
    using Opsive.UltimateInventorySystem.Editor.VisualElements;
    using Opsive.UltimateInventorySystem.Storage;
    using Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid;
    using Opsive.UltimateInventorySystem.UI.DataContainers;
    using System;
    using System.Collections.Generic;
    using UnityEditor;
    using UnityEngine.UIElements;

    /// <summary>
    /// A custom inspector for the inventory grid component.
    /// </summary>
    [CustomEditor(typeof(InventoryGrid), true)]
    public class InventoryGridInspector : DatabaseInspectorBase
    {
        protected const string c_DefaultCategory = "m_DefaultCategory";
        protected const string c_HideCategory = "m_HideCategory";

        protected override List<string> PropertiesToExclude => new List<string>() { c_DefaultCategory, c_HideCategory, "m_CategoryItemActionSet" };

        protected InventoryGrid m_InventoryGrid;
        protected VisualElement m_InnerContainer;
        protected ItemCategoryField m_DefaultItemCategoryField;
        protected ItemCategoryField m_HideItemCategoryField;
        protected ObjectFieldWithNestedInspector<CategoryItemActionSet, CategoryItemActionSetInspector>
            m_CategoryItemActionSet;

        /// <summary>
        /// Initialize the inspector when it is first selected.
        /// </summary>
        protected override void InitializeInspector()
        {
            m_InventoryGrid = target as InventoryGrid;

            base.InitializeInspector();
        }

        /// <summary>
        /// Create the inspector.
        /// </summary>
        /// <param name="container">The parent container.</param>
        protected override void CreateInspector(VisualElement container)
        {
            m_InnerContainer = new VisualElement();
            container.Add(m_InnerContainer);

            Refresh();
        }

        /// <summary>
        /// Draw the fields again when the database changes.
        /// </summary>
        protected void Refresh()
        {
            m_InnerContainer.Clear();

            m_DefaultItemCategoryField = new ItemCategoryField(
                "Default Category",
                m_DatabaseField.value as InventorySystemDatabase, new (string, Action<ItemCategory>)[]
                {
                    ("Set Category", (x) =>
                    {
                        m_InventoryGrid.DefaultCategory = x;
                        m_DefaultItemCategoryField.Refresh(x);
                        Shared.Editor.Utility.InspectorUtility.SetDirty(m_InventoryGrid);
                    })
                },
                (x) => true);
            m_DefaultItemCategoryField.Refresh(m_InventoryGrid.DefaultCategory);
            m_DefaultItemCategoryField.tooltip =
                "The default item category is used when no ItemCategoryTabControl is specified. Only draw items with the default item category. Can be null.";
            m_InnerContainer.Add(m_DefaultItemCategoryField);

            m_HideItemCategoryField = new ItemCategoryField(
                "Hide Category",
                m_DatabaseField.value as InventorySystemDatabase, new (string, Action<ItemCategory>)[]
                {
                    ("Set Category", (x) =>
                    {
                        m_InventoryGrid.HideCategory = x;
                        m_HideItemCategoryField.Refresh(x);
                        Shared.Editor.Utility.InspectorUtility.SetDirty(m_InventoryGrid);
                    })
                },
                (x) => true);
            m_HideItemCategoryField.Refresh(m_InventoryGrid.HideCategory);
            m_HideItemCategoryField.tooltip = "Any item in that category will be ignored/hidden in the UI.";
            m_InnerContainer.Add(m_HideItemCategoryField);

            m_CategoryItemActionSet = new ObjectFieldWithNestedInspector
                <CategoryItemActionSet, CategoryItemActionSetInspector>(
                    "Category Item Action Set",
                    m_InventoryGrid.m_CategoryItemActionSet,
                    "The categories item actions. Specifies the actions that can be performed on each item. Can be null.",
                    (newValue) =>
                    {
                        m_InventoryGrid.m_CategoryItemActionSet = newValue;
                        Shared.Editor.Utility.InspectorUtility.SetDirty(m_InventoryGrid);
                    });

            m_InnerContainer.Add(m_CategoryItemActionSet);
        }
    }
}