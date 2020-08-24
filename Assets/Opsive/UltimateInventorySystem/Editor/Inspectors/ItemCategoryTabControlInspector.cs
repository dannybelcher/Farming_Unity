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
    using Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid;
    using System;
    using System.Collections.Generic;
    using UnityEditor;
    using UnityEngine.UIElements;

    /// <summary>
    /// Custom inspector for the item category ta control.
    /// </summary>
    [CustomEditor(typeof(ItemCategoryTabControl), true)]
    public class ItemCategoryTabControlInspector : DatabaseInspectorBase
    {
        protected const string c_TabObjectsProperty = "m_TabObjects";

        protected override List<string> PropertiesToExclude => new List<string>() { c_TabObjectsProperty };

        protected ItemCategoryTabControl m_CategoryTabControl;
        protected List<ItemCategory> m_List;
        protected ReorderableList m_ReorderableList;

        protected VisualElement m_Container;

        /// <summary>
        /// Initialize the inspector when it is first selected.
        /// </summary>
        protected override void InitializeInspector()
        {
            m_CategoryTabControl = target as ItemCategoryTabControl;

            if (m_CategoryTabControl.TabObjectArray == null) {
                m_CategoryTabControl.TabObjectArray = new ItemCategory[0];
                return;
            }

            base.InitializeInspector();
        }

        /// <summary>
        /// Creat the inspector.
        /// </summary>
        /// <param name="container">The parent container.</param>
        protected override void CreateInspector(VisualElement container)
        {
            m_Container = container;

            m_List = new List<ItemCategory>(m_CategoryTabControl.TabObjectArray);
            Refresh();
        }

        /// <summary>
        /// Refresh when the database is changed.
        /// </summary>
        protected void Refresh()
        {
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
                    listElement.Refresh(m_ReorderableList.ItemsSource[index] as ItemCategory);
                }, (parent) =>
                {
                    parent.Add(new Label("Tab Item Categories"));
                }, (index) => { return 25f; },
                (index) =>
                {
                    //nothing
                }, () =>
                {
                    m_List.Add(default);

                    m_CategoryTabControl.TabObjectArray = m_List.ToArray();
                    m_ReorderableList.Refresh(m_List);
                    Shared.Editor.Utility.InspectorUtility.SetDirty(m_CategoryTabControl);
                }, (index) =>
                {
                    if (index < 0 || index >= m_List.Count) { return; }

                    m_List.RemoveAt(index);

                    m_CategoryTabControl.TabObjectArray = m_List.ToArray();
                    m_ReorderableList.Refresh(m_List);
                    Shared.Editor.Utility.InspectorUtility.SetDirty(m_CategoryTabControl);
                }, (i1, i2) =>
                {
                    var element1 = m_ReorderableList.ListItems[i1].ItemContents.ElementAt(0) as ListElement;
                    element1.Index = i1;
                    var element2 = m_ReorderableList.ListItems[i2].ItemContents.ElementAt(0) as ListElement;
                    element2.Index = i2;
                    m_CategoryTabControl.TabObjectArray = m_List.ToArray();
                    Shared.Editor.Utility.InspectorUtility.SetDirty(m_CategoryTabControl);
                });

            m_Container.Add(m_ReorderableList);
        }

        /// <summary>
        /// Serialize and update the visuals.
        /// </summary>
        /// <param name="index">The index.</param>
        /// <param name="value">The value.</param>
        private void OnValueChanged(int index, ItemCategory value)
        {
            m_List[index] = value;
            m_CategoryTabControl.TabObjectArray = m_List.ToArray();
            m_ReorderableList.Refresh(m_List);
            Shared.Editor.Utility.InspectorUtility.SetDirty(m_CategoryTabControl);
        }

        // <summary>
        /// The list element for the tabs.
        /// </summary>
        public class ListElement : VisualElement
        {
            public event Action<int, ItemCategory> OnValueChanged;
            public int Index { get; set; }

            protected ItemCategoryField m_CategoryObjectField;

            /// <summary>
            /// The list element.
            /// </summary>
            public ListElement(InventorySystemDatabase database)
            {
                m_CategoryObjectField = new ItemCategoryField(
                    "",
                    database, new (string, Action<ItemCategory>)[]
                    {
                        ("Set Category", (x) =>
                        {
                            OnValueChanged?.Invoke(Index,x);
                        })
                    },
                    (x) => true);
                Add(m_CategoryObjectField);
            }

            /// <summary>
            /// Update the visuals.
            /// </summary>
            /// <param name="value">The new value.</param>
            public void Refresh(ItemCategory value)
            {
                m_CategoryObjectField.Refresh(value);
            }
        }
    }
}