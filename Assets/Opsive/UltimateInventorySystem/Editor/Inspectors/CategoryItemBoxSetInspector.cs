/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Editor.Inspectors
{
    using Opsive.Shared.Editor.UIElements;
    using Opsive.UltimateInventorySystem.Core;
    using Opsive.UltimateInventorySystem.Editor.VisualElements;
    using Opsive.UltimateInventorySystem.Storage;
    using Opsive.UltimateInventorySystem.UI.DataContainers;
    using System;
    using System.Collections.Generic;
    using UnityEditor;
    using UnityEditor.UIElements;
    using UnityEngine;
    using UnityEngine.UIElements;

    /// <summary>
    /// The inspector for the categories Item box uis.
    /// </summary>
    [CustomEditor(typeof(CategoryItemBoxSet), true)]
    public class CategoryItemBoxSetInspector : DatabaseInspectorBase
    {
        protected const string c_CategoriesItemBoxUIs = "m_CategoriesItemBoxes";

        protected override List<string> PropertiesToExclude => new List<string>() { c_CategoriesItemBoxUIs };

        protected CategoryItemBoxSet m_CategoryItemBoxSet;
        protected List<CategoryItemBoxes> m_List;
        protected ReorderableList m_ReorderableList;

        protected VisualElement m_Container;

        /// <summary>
        /// Initialize the inspector when it is first selected.
        /// </summary>
        protected override void InitializeInspector()
        {
            m_CategoryItemBoxSet = target as CategoryItemBoxSet;

            if (m_CategoryItemBoxSet.CategoriesItemBoxUIArray == null) {
                m_CategoryItemBoxSet.CategoriesItemBoxUIArray = new CategoryItemBoxes[0];
            }

            base.InitializeInspector();
        }

        /// <summary>
        /// Create the inspector.
        /// </summary>
        /// <param name="container">The parent container.</param>
        protected override void CreateInspector(VisualElement container)
        {
            m_Container = container;

            m_List = new List<CategoryItemBoxes>(m_CategoryItemBoxSet.CategoriesItemBoxUIArray);
            Refresh();
        }

        /// <summary>
        /// Refresh the inspector.
        /// </summary>
        protected void Refresh()
        {
            if (m_Container == null) { return; }
            if (m_ReorderableList != null) {
                if (m_Container.Contains(m_ReorderableList) == false) { return; }
                m_Container.Remove(m_ReorderableList);
            }

            m_ReorderableList = new ReorderableList(
                m_List,
                (parent, index) =>
                {
                    var listElement = new ListElement(m_DatabaseField.value as InventorySystemDatabase);
                    listElement.Index = index;
                    listElement.OnValueChanged += OnValueChanged;
                    parent.Add(listElement);
                }, (parent, index) =>
                {
                    var listElement = parent.ElementAt(0) as ListElement;
                    listElement.Index = index;
                    listElement.Refresh((CategoryItemBoxes)m_ReorderableList.ItemsSource[index]);
                }, (parent) =>
                {
                    parent.Add(new Label("Category Item Boxes"));
                }, (index) => { return 43f; },
                (index) =>
                {
                    // Not implemented.
                }, () =>
                {
                    m_List.Add(default);

                    m_CategoryItemBoxSet.CategoriesItemBoxUIArray = m_List.ToArray();
                    m_ReorderableList.Refresh(m_List);
                    Shared.Editor.Utility.InspectorUtility.SetDirty(m_CategoryItemBoxSet);
                }, (index) =>
                {
                    if (index < 0 || index >= m_List.Count) { return; }

                    m_List.RemoveAt(index);

                    m_CategoryItemBoxSet.CategoriesItemBoxUIArray = m_List.ToArray();
                    m_ReorderableList.Refresh(m_List);
                    Shared.Editor.Utility.InspectorUtility.SetDirty(m_CategoryItemBoxSet);
                }, (i1, i2) =>
                {
                    var element1 = m_ReorderableList.ListItems[i1].ItemContents.ElementAt(0) as ListElement;
                    element1.Index = i1;
                    var element2 = m_ReorderableList.ListItems[i2].ItemContents.ElementAt(0) as ListElement;
                    element2.Index = i2;
                    m_CategoryItemBoxSet.CategoriesItemBoxUIArray = m_List.ToArray();
                    Shared.Editor.Utility.InspectorUtility.SetDirty(m_CategoryItemBoxSet);
                });

            m_Container.Add(m_ReorderableList);
        }

        /// <summary>
        /// Serialise when a value changes.
        /// </summary>
        /// <param name="index">The index.</param>
        /// <param name="value">The value.</param>
        private void OnValueChanged(int index, CategoryItemBoxes value)
        {
            m_List[index] = value;
            m_CategoryItemBoxSet.CategoriesItemBoxUIArray = m_List.ToArray();
            m_ReorderableList.Refresh(m_List);
            Shared.Editor.Utility.InspectorUtility.SetDirty(m_CategoryItemBoxSet);
        }

        /// <summary>
        /// The visual element for the object in the list.
        /// </summary>
        public class ListElement : VisualElement
        {
            public event Action<int, CategoryItemBoxes> OnValueChanged;
            public int Index { get; set; }

            protected ItemCategoryField m_CategoryObjectField;
            protected ObjectField m_ObjectField;

            /// <summary>
            /// The constructor.
            /// </summary>
            /// <param name="database">The inventory database.</param>
            public ListElement(InventorySystemDatabase database)
            {
                m_CategoryObjectField = new ItemCategoryField(
                    "Category",
                    database, new (string, Action<ItemCategory>)[]
                    {
                        ("Set Category", (x) =>
                        {
                            OnValueChanged?.Invoke(Index,new CategoryItemBoxes(x,m_ObjectField.value as GameObject));
                        })
                    },
                    (x) => true);
                Add(m_CategoryObjectField);

                m_ObjectField = new ObjectField();
                m_ObjectField.objectType = typeof(GameObject);
                m_ObjectField.label = "Item Box Prefab";
                m_ObjectField.RegisterValueChangedCallback(evt =>
                {
                    OnValueChanged?.Invoke(Index, new CategoryItemBoxes(m_CategoryObjectField.Value, evt.newValue as GameObject));
                });
                Add(m_ObjectField);
            }

            /// <summary>
            /// Refresh the component.
            /// </summary>
            /// <param name="value">The new category item boxes.</param>
            public void Refresh(CategoryItemBoxes value)
            {
                m_CategoryObjectField.Refresh(value.Category);
                m_ObjectField.value = value.ItemBoxPrefab;
            }
        }
    }
}