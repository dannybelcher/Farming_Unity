/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Editor.Inspectors
{
    using Opsive.UltimateInventorySystem.Editor.VisualElements;
    using Opsive.UltimateInventorySystem.UI.DataContainers;
    using Opsive.UltimateInventorySystem.UI.Hotbar;
    using System.Collections.Generic;
    using UnityEditor;
    using UnityEngine.UIElements;

    /// <summary>
    /// A custom inspector for the item hot bar grid component.
    /// </summary>
    [CustomEditor(typeof(ItemHotbar), true)]
    public class ItemHotbarInspector : InspectorBase
    {
        protected override List<string> PropertiesToExclude => new List<string>() { "m_HotItemActionSet" };

        protected ItemHotbar m_ItemHotbar;
        protected ObjectFieldWithNestedInspector<CategoryItemActionSet, CategoryItemActionSetInspector>
            m_CategoryItemActionSet;

        /// <summary>
        /// Initialize the inspector when it is first selected.
        /// </summary>
        protected override void InitializeInspector()
        {
            m_ItemHotbar = target as ItemHotbar;

            base.InitializeInspector();
        }

        /// <summary>
        /// Create the inspector.
        /// </summary>
        /// <param name="container">The parent container.</param>
        protected override void CreateInspector(VisualElement container)
        {
            m_CategoryItemActionSet = new ObjectFieldWithNestedInspector
                <CategoryItemActionSet, CategoryItemActionSetInspector>(
                "Category Item Action Set",
                m_ItemHotbar.m_HotItemActionSet,
                "The categories item actions. Specifies the actions that can be performed on each item. Can be null.",
                (newValue) =>
                {
                    m_ItemHotbar.m_HotItemActionSet = newValue;
                    Shared.Editor.Utility.InspectorUtility.SetDirty(m_ItemHotbar);
                });

            container.Add(m_CategoryItemActionSet);
        }
    }
}