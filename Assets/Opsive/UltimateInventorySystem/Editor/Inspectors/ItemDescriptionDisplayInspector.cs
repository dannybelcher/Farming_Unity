/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Editor.Inspectors
{
    using Opsive.UltimateInventorySystem.Editor.VisualElements;
    using Opsive.UltimateInventorySystem.UI.DataContainers;
    using Opsive.UltimateInventorySystem.UI.VisualStructures;
    using System.Collections.Generic;
    using UnityEditor;
    using UnityEngine.UIElements;

    /// <summary>
    /// A custom inspector for the item hot bar grid component.
    /// </summary>
    [CustomEditor(typeof(ItemDescriptionDisplay), true)]
    public class ItemDescriptionDisplayInspector : InspectorBase
    {
        protected override List<string> PropertiesToExclude => new List<string>() { "m_CategoryAttributeBoxSet" };

        protected ItemDescriptionDisplay m_ItemDescription;
        protected ObjectFieldWithNestedInspector<CategoryAttributeBoxSet, CategoryAttributeBoxSetInspector>
            m_CategoryAttributeBoxSet;

        /// <summary>
        /// Initialize the inspector when it is first selected.
        /// </summary>
        protected override void InitializeInspector()
        {
            m_ItemDescription = target as ItemDescriptionDisplay;

            base.InitializeInspector();
        }

        /// <summary>
        /// Create the inspector.
        /// </summary>
        /// <param name="container">The parent container.</param>
        protected override void CreateInspector(VisualElement container)
        {
            m_CategoryAttributeBoxSet = new ObjectFieldWithNestedInspector
                <CategoryAttributeBoxSet, CategoryAttributeBoxSetInspector>(
                    "Category Attribute Box Set",
                    m_ItemDescription.m_CategoryAttributeBoxSet,
                    "The attribute boxes for each itemCategory.",
                    (newValue) =>
                    {
                        m_ItemDescription.m_CategoryAttributeBoxSet = newValue;
                        Shared.Editor.Utility.InspectorUtility.SetDirty(m_ItemDescription);
                    });

            container.Add(m_CategoryAttributeBoxSet);
        }
    }
}