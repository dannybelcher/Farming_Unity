/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Editor.Inspectors
{
    using Opsive.Shared.Editor.UIElements;
    using Opsive.UltimateInventorySystem.Crafting;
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
    /// The inspector for the categories recipe box UIs.
    /// </summary>
    [CustomEditor(typeof(CategoryRecipeBoxSet), true)]
    public class CategoryRecipeBoxSetInspector : DatabaseInspectorBase
    {
        protected const string c_CategoriesItemBoxUIs = "m_CategoriesRecipeBoxes";

        protected override List<string> PropertiesToExclude => new List<string>() { c_CategoriesItemBoxUIs };

        protected CategoryRecipeBoxSet m_CategoryRecipeBoxSet;
        protected List<CategoryRecipeBoxes> m_List;
        protected ReorderableList m_ReorderableList;

        protected VisualElement m_Container;

        /// <summary>
        /// Initialize the inspector when it is first selected.
        /// </summary>
        protected override void InitializeInspector()
        {
            m_CategoryRecipeBoxSet = target as CategoryRecipeBoxSet;

            if (m_CategoryRecipeBoxSet.CategoriesRecipeBoxUIArray == null) {
                m_CategoryRecipeBoxSet.CategoriesRecipeBoxUIArray = new CategoryRecipeBoxes[0];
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

            m_List = new List<CategoryRecipeBoxes>(m_CategoryRecipeBoxSet.CategoriesRecipeBoxUIArray);
            Refresh();
        }

        /// <summary>
        /// Refresh the inspector when the database changes.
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
                    listElement.Refresh((CategoryRecipeBoxes)m_ReorderableList.ItemsSource[index]);
                }, (parent) =>
                {
                    parent.Add(new Label("Categories Recipe Boxes"));
                }, (index) => { return 43f; },
                (index) =>
                {
                    //nothing
                }, () =>
                {
                    m_List.Add(default);

                    m_CategoryRecipeBoxSet.CategoriesRecipeBoxUIArray = m_List.ToArray();
                    m_ReorderableList.Refresh(m_List);
                    Shared.Editor.Utility.InspectorUtility.SetDirty(m_CategoryRecipeBoxSet);
                }, (index) =>
                {
                    if (index < 0 || index >= m_List.Count) { return; }

                    m_List.RemoveAt(index);

                    m_CategoryRecipeBoxSet.CategoriesRecipeBoxUIArray = m_List.ToArray();
                    m_ReorderableList.Refresh(m_List);
                    Shared.Editor.Utility.InspectorUtility.SetDirty(m_CategoryRecipeBoxSet);
                }, (i1, i2) =>
                {
                    m_CategoryRecipeBoxSet.CategoriesRecipeBoxUIArray = m_List.ToArray();
                    Shared.Editor.Utility.InspectorUtility.SetDirty(m_CategoryRecipeBoxSet);
                });

            m_Container.Add(m_ReorderableList);
        }

        /// <summary>
        /// Serialize the object when a value changes.
        /// </summary>
        /// <param name="index">The index.</param>
        /// <param name="value">The value.</param>
        private void OnValueChanged(int index, CategoryRecipeBoxes value)
        {
            m_List[index] = value;
            m_CategoryRecipeBoxSet.CategoriesRecipeBoxUIArray = m_List.ToArray();
            m_ReorderableList.Refresh(m_List);
            Shared.Editor.Utility.InspectorUtility.SetDirty(m_CategoryRecipeBoxSet);
        }

        /// <summary>
        /// The visual element in a list.
        /// </summary>
        public class ListElement : VisualElement
        {
            public event Action<int, CategoryRecipeBoxes> OnValueChanged;
            public int Index { get; set; }

            protected CraftingCategoryField m_CategoryObjectField;
            protected ObjectField m_ObjectField;

            /// <summary>
            /// The constructor.
            /// </summary>
            /// <param name="database">The inventory database.</param>
            public ListElement(InventorySystemDatabase database)
            {
                m_CategoryObjectField = new CraftingCategoryField(
                    "Category",
                    database, new (string, Action<CraftingCategory>)[]
                    {
                        ("Set Category", (x) =>
                        {
                            OnValueChanged?.Invoke(Index,new CategoryRecipeBoxes(x,m_ObjectField.value as GameObject));
                        })
                    },
                    (x) => true);
                Add(m_CategoryObjectField);

                m_ObjectField = new ObjectField();
                m_ObjectField.objectType = typeof(GameObject);
                m_ObjectField.label = "Item Box Prefab";
                m_ObjectField.RegisterValueChangedCallback(evt =>
                {
                    OnValueChanged?.Invoke(Index, new CategoryRecipeBoxes(m_CategoryObjectField.Value, evt.newValue as GameObject));
                });
                Add(m_ObjectField);
            }

            /// <summary>
            /// Refresh the visual element.
            /// </summary>
            /// <param name="value">The new category recipe boxes.</param>
            public void Refresh(CategoryRecipeBoxes value)
            {
                m_CategoryObjectField.Refresh(value.Category);
                m_ObjectField.value = value.RecipeBoxPrefab;
            }
        }
    }
}