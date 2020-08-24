/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Editor.Inspectors
{
    using Opsive.UltimateInventorySystem.Editor.VisualElements;
    using Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid;
    using Opsive.UltimateInventorySystem.UI.DataContainers;
    using System.Collections.Generic;
    using UnityEditor;
    using UnityEngine.UIElements;

    /// <summary>
    /// A custom inspector for the item box drawer component.
    /// </summary>
    [CustomEditor(typeof(ItemBoxDrawer), true)]
    public class ItemBoxDrawerInspector : InspectorBase
    {
        protected override List<string> PropertiesToExclude => new List<string>() { "m_CategoryItemBoxSet" };

        protected ItemBoxDrawer m_ItemBoxDrawer;
        protected ObjectFieldWithNestedInspector<CategoryItemBoxSet, CategoryItemBoxSetInspector>
            m_CategoryItemBoxSet;

        /// <summary>
        /// Initialize the inspector when it is first selected.
        /// </summary>
        protected override void InitializeInspector()
        {
            m_ItemBoxDrawer = target as ItemBoxDrawer;

            base.InitializeInspector();
        }

        /// <summary>
        /// Create the inspector.
        /// </summary>
        /// <param name="container">The parent container.</param>
        protected override void CreateInspector(VisualElement container)
        {
            m_CategoryItemBoxSet = new ObjectFieldWithNestedInspector
                <CategoryItemBoxSet, CategoryItemBoxSetInspector>(
                    "Category Item Box Set",
                    m_ItemBoxDrawer.CategoryItemBoxSet,
                    "The item boxes for each itemCategory.",
                    (newValue) =>
                    {
                        m_ItemBoxDrawer.CategoryItemBoxSet = newValue;
                        Shared.Editor.Utility.InspectorUtility.SetDirty(m_ItemBoxDrawer);
                    });

            container.Add(m_CategoryItemBoxSet);
        }
    }
}