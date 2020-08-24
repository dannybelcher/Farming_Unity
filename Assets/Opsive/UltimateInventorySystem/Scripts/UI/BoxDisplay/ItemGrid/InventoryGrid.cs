/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid
{
    using Opsive.Shared.Utility;
    using Opsive.UltimateInventorySystem.Core;
    using Opsive.UltimateInventorySystem.Core.DataStructures;
    using Opsive.UltimateInventorySystem.Core.InventoryCollections;
    using Opsive.UltimateInventorySystem.ItemActions;
    using Opsive.UltimateInventorySystem.Storage;
    using Opsive.UltimateInventorySystem.UI.DataContainers;
    using Opsive.UltimateInventorySystem.UI.VisualStructures;
    using System;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.Serialization;
    using EventHandler = Shared.Events.EventHandler;

    /// <summary>
    /// An enum to sort the Inventory.
    /// </summary>
    public enum InventorySortBy
    {
        None,        //Do not sort.
        Name,        //Sort by name.
        CategoryName,//Sort by category name.
    }

    /// <summary>
    /// The inventory grid  UI.
    /// </summary>
    public class InventoryGrid : GridGeneric<ItemInfo>, IDatabaseSwitcher
    {
        public event Action<ItemInfo, int> OnItemSelected;
        public event Action<ItemInfo, int> OnItemClicked;

        [Tooltip("The inventory to draw.")]
        [SerializeField] protected Inventory m_Inventory;
        [Tooltip("The item user. Defaults to the Inventory Item User if null.")]
        [SerializeField] protected ItemUser m_ItemUser;
        [Tooltip("The default item category is used when no ItemCategoryTabControl is specified. Only draw items with the default item category. Can be null.")]
        [SerializeField] protected ItemCategory m_DefaultCategory;
        [Tooltip("The item category tab control is used to split the grid in itemCategory pages where items are only displayed when they match the selected ItemCategory tab. Can be null.")]
        [SerializeField] protected ItemCategoryTabControl m_ItemCategoryTabControl;
        [Tooltip("The item description panel. Can be null.")]
        [SerializeField] public ItemDescriptionDisplayBase m_ItemDescriptionPanel;
        [FormerlySerializedAs("m_CategoriesItemActions")]
        [Tooltip("The categories item actions. Specifies the actions that can be performed on each item. Can be null.")]
        [SerializeField] public CategoryItemActionSet m_CategoryItemActionSet;
        [Tooltip("The action panel will open when clicking an item, displaying the actions that can be used on it. Can be null.")]
        [SerializeField] protected ItemActionPanel m_ActionPanel;
        [Tooltip("The sort options.")]
        [SerializeField] protected InventorySortBy m_SortBy;
        [Tooltip("The item collections that should not be drawn.")]
        [SerializeField]
        protected ItemCollectionID[] m_ItemCollectionsToIgnore =
            { ItemCollectionPurpose.Loadout, ItemCollectionPurpose.Hide };
        [Tooltip("Any item in that category will be ignored/hidden in the UI.")]
        [SerializeField] protected ItemCategory m_HideCategory;
        [Tooltip("The items with the hide category which have this boolean attribute set to true will be shown.")]
        [SerializeField] protected string m_ShowAttributeName;

        protected bool m_IsRegisteredToInventoryUpdate = false;

        protected ItemInfo[] m_ItemAmounts;

        protected ItemAction[] m_ItemActions;

        protected int m_PageIndex;
        protected int m_PageCount;

        protected bool IsItemCategoryTabValid => m_ItemCategoryTabControl != null;

        protected ItemCategory CategoryPage => IsItemCategoryTabValid ? m_ItemCategoryTabControl.CurrentTab : m_DefaultCategory;
        protected override int StartIndex => m_PageIndex * m_GridSizeCount;
        protected override int EndIndex => (m_PageIndex + 1) * m_GridSizeCount;

        public Inventory Inventory => m_Inventory;

        public InventorySortBy SortBy {
            get => m_SortBy;
            set => m_SortBy = value;
        }

        internal ItemCategory DefaultCategory {
            get => m_DefaultCategory;
            set => m_DefaultCategory = value;
        }

        internal ItemCategory HideCategory {
            get => m_HideCategory;
            set => m_HideCategory = value;
        }

        protected Comparer<ItemInfo> m_ItemDefaultComparer = Comparer<ItemInfo>.Create((i1, i2) => 0);
        protected Comparer<ItemInfo> m_ItemNameComparer = Comparer<ItemInfo>.Create((i1, i2) =>
        {
            var compare = i2.Item.name.CompareTo(i1.Item.name);

            if (compare != 0) { return compare; }

            compare = 0;

            return compare;
        });
        protected Comparer<ItemInfo> m_ItemCategoryNameComparer = Comparer<ItemInfo>.Create((i1, i2) =>
        {
            var compare = i2.Item.Category.name.CompareTo(i1.Item.Category.name);

            if (compare != 0) { return compare; }

            compare = i2.Item.name.CompareTo(i1.Item.name);

            return compare;
        });

        protected Func<ItemInfo, (ItemCategory itemCategory, int sortIndex), bool> m_FilterFunction;

        /// <summary>
        /// Initialize the object.
        /// </summary>
        public override void Initialize()
        {
            if (m_IsInitialized) { return; }

            base.Initialize();

            m_ItemAmounts = new ItemInfo[m_GridSizeCount];
            m_ItemActions = new ItemAction[5];

            m_Elements = new ResizableArray<ItemInfo>(m_ItemAmounts, false, 0);

            m_FilterFunction = FilterFunction;

            if (m_ItemCategoryTabControl != null) {
                m_ItemCategoryTabControl.Initialize();
                m_ItemCategoryTabControl.OnPageChange += () =>
                {
                    m_PageIndex = m_ItemCategoryTabControl.PageIndex;
                    m_PageCount = m_ItemCategoryTabControl.PageCount;
                    Draw();
                };
            }

            m_PageIndex = 0;

            m_GridEventSystem.OnUnavailableNavigationLeft += PreviousPage;
            m_GridEventSystem.OnUnavailableNavigationRight += NextPage;

            if (m_ActionPanel != null) {
                SetItemUser(m_ItemUser != null ? m_ItemUser : m_Inventory?.ItemUser);

                m_ActionPanel.OnAfterAnyItemActionInvoke += Draw;
                m_ActionPanel.Close();
            }

            OnElementSelected += ItemSelect;
            OnEmptySelected += ClearDescription;
            OnElementClicked += ItemClick;
            OnBeforeDraw += BeforeDrawing;

            RegisterToInventoryUpdate();
        }

        /// <summary>
        /// Listen to the inventory update event.
        /// </summary>
        protected override void OnEnable()
        {
            RegisterToInventoryUpdate();
            base.OnEnable();
        }

        /// <summary>
        /// Stop listening to the inventory update event.
        /// </summary>
        protected virtual void OnDisable()
        {
            UnregisterFromInventoryUpdate();
        }

        /// <summary>
        /// Set the inventory.
        /// </summary>
        /// <param name="inventory">The inventory.</param>
        public void SetInventory(Inventory inventory)
        {
            if (m_Inventory == inventory) { return; }

            UnregisterFromInventoryUpdate();

            m_Inventory = inventory;

            RegisterToInventoryUpdate();

            Draw();
        }

        /// <summary>
        /// Set the item user.
        /// </summary>
        /// <param name="itemUser">The item user.</param>
        public void SetItemUser(ItemUser itemUser)
        {
            m_ItemUser = itemUser;
            if (m_ActionPanel != null) {
                m_ActionPanel.SetItemUser(m_ItemUser);
            }
        }

        /// <summary>
        /// Register to the inventory update event.
        /// </summary>
        protected virtual void RegisterToInventoryUpdate()
        {
            if (m_IsRegisteredToInventoryUpdate || m_Inventory == null || gameObject.activeInHierarchy == false) { return; }
            EventHandler.RegisterEvent(m_Inventory, EventNames.c_Inventory_OnUpdate, InventoryUpdated);
            m_IsRegisteredToInventoryUpdate = true;
        }

        /// <summary>
        /// Unregister from the inventory update event.
        /// </summary>
        protected virtual void UnregisterFromInventoryUpdate()
        {
            if (m_Inventory == null || !m_IsRegisteredToInventoryUpdate) { return; }
            EventHandler.UnregisterEvent(m_Inventory, EventNames.c_Inventory_OnUpdate, InventoryUpdated);
            m_IsRegisteredToInventoryUpdate = false;
        }

        /// <summary>
        /// Draw the UI whenever the inventory changes.
        /// </summary>
        /// <param name="inventory">The inventory.</param>
        protected virtual void InventoryUpdated()
        {
            if (gameObject.activeInHierarchy == false) { return; }
            Draw();
        }

        /// <summary>
        /// Select the item.
        /// </summary>
        /// <param name="itemInfo">The item info to select.</param>
        /// <param name="index">The index selected.</param>
        private void ItemSelect(ItemInfo itemInfo, int index)
        {
            DrawDescription(itemInfo, index);
            OnItemSelected?.Invoke(itemInfo, index);
        }

        /// <summary>
        /// Click an item.
        /// </summary>
        /// <param name="itemInfo">The item info clicked.</param>
        /// <param name="index">The index clicked.</param>
        private void ItemClick(ItemInfo itemInfo, int index)
        {
            OpenItemAction(itemInfo, index);
            OnItemClicked?.Invoke(itemInfo, index);
        }

        /// <summary>
        /// Clear the description on the item.
        /// </summary>
        /// <param name="index">The index.</param>
        private void ClearDescription(int index)
        {
            if (m_ItemDescriptionPanel == null) { return; }
            m_ItemDescriptionPanel.Clear();
        }

        /// <summary>
        /// Draw the description for an item.
        /// </summary>
        /// <param name="itemInfo">The item info.</param>
        /// <param name="index">The index.</param>
        protected virtual void DrawDescription(ItemInfo itemInfo, int index)
        {
            if (m_ItemDescriptionPanel == null) { return; }

            m_ItemDescriptionPanel.SetItem(itemInfo);
        }

        /// <summary>
        /// Open the item action panel.
        /// </summary>
        /// <param name="itemInfo">The item info selected.</param>
        /// <param name="index">The index.</param>
        protected virtual void OpenItemAction(ItemInfo itemInfo, int index)
        {
            if (m_ActionPanel == null || m_CategoryItemActionSet == null) {
                return;
            }

            var itemActionCount = m_CategoryItemActionSet.GetItemActionsForItem(itemInfo.Item, ref m_ItemActions);
            m_ActionPanel.AssignActions(m_ItemActions, 0, itemActionCount, itemInfo, m_ItemUser);

            if (m_ParentPanel == null) {
                Debug.LogWarning("Parent Panel is not set.");
            }
            m_ActionPanel.Open(m_ParentPanel, m_GridEventSystem.GetButton(index));
        }

        /// <summary>
        /// Close the item action panel.
        /// </summary>
        public virtual void CloseItemAction(bool selectPrevious)
        {
            if (m_ActionPanel == null) { return; }

            m_ActionPanel.Close(selectPrevious);
        }

        /// <summary>
        /// A method called before the grid is drawn.
        /// </summary>
        protected virtual void BeforeDrawing()
        {
            SetCategoryPageCounts();
            if (IsItemCategoryTabValid) {
                m_ItemCategoryTabControl.SetPageIndexForTab(CategoryPage, m_PageIndex);
            }

            SetElements();
        }

        /// <summary>
        /// Set the page count for the category tabs knowing the number of items.
        /// </summary>
        protected virtual void SetCategoryPageCounts()
        {
            var listSlice = GetFilteredAndSortedItemAmounts(ref m_ItemAmounts, CategoryPage, -1);
            m_PageCount = 1 + ((listSlice.Count - 1) / m_GridSizeCount);

            if (IsItemCategoryTabValid == false) { return; }
            m_ItemCategoryTabControl.SetPageCountForTab(CategoryPage, m_PageCount);
        }

        /// <summary>
        /// Set the elements.
        /// </summary>
        protected void SetElements()
        {
            m_Elements.Clear();
            var listSlice = GetFilteredAndSortedItemAmounts(ref m_ItemAmounts, CategoryPage, (int)m_SortBy);
            m_Elements.Initialize(m_ItemAmounts, false, listSlice.Count);
        }

        /// <summary>
        /// The filter function.
        /// </summary>
        /// <param name="itemInfo">The item info.</param>
        /// <param name="filterAndSortParams">The filter and sort parameter.</param>
        /// <returns>True if the itemInfo should be kept.</returns>
        protected virtual bool FilterFunction(ItemInfo itemInfo, (ItemCategory itemCategory, int sortIndex) filterAndSortParams)
        {
            for (int i = 0; i < m_ItemCollectionsToIgnore.Length; i++) {
                if (m_ItemCollectionsToIgnore[i].Compare(itemInfo.ItemCollection)) { return false; }
            }

            if (m_HideCategory != null && m_HideCategory.InherentlyContains(itemInfo.Item)) {
                if (string.IsNullOrWhiteSpace(m_ShowAttributeName) == false &&
                    itemInfo.Item.TryGetAttributeValue(m_ShowAttributeName, out bool show)) {
                    if (show == false) { return false; }
                } else {
                    return false;
                }
            }

            if (filterAndSortParams.itemCategory == null) { return true; }

            return filterAndSortParams.itemCategory.InherentlyContains(itemInfo.Item);
        }

        /// <summary>
        /// Get the filtered and sorted item amounts.
        /// </summary>
        /// <param name="itemAmounts">A item amount array reference which will store the result.</param>
        /// <param name="itemCategory">The item category.</param>
        /// <param name="sortIndex">The sort index.</param>
        /// <returns>The number of itemAmounts.</returns>
        protected virtual ListSlice<ItemInfo> GetFilteredAndSortedItemAmounts(ref ItemInfo[] itemAmounts, ItemCategory itemCategory, int sortIndex)
        {
            if (m_Inventory == null) { return (itemAmounts, 0, 0); }
            var sortFilterParam = (itemCategory, sortIndex);
            var filteredListSlice = sortIndex == -1 ?
                m_Inventory.GetItemInfos(ref itemAmounts, sortFilterParam, m_FilterFunction, 0) :
                m_Inventory.GetItemInfos(ref itemAmounts, sortFilterParam, m_FilterFunction, GetSortComparer(sortIndex), 0);

            return filteredListSlice;
        }

        /// <summary>
        /// Get the sort comparer.
        /// </summary>
        /// <param name="sortByIndex">The sort index.</param>
        /// <returns>The comparer for the index provided.</returns>
        protected virtual Comparer<ItemInfo> GetSortComparer(int sortByIndex)
        {
            if (sortByIndex == (int)InventorySortBy.None) { return m_ItemDefaultComparer; }
            if (sortByIndex == (int)InventorySortBy.Name) { return m_ItemNameComparer; }
            if (sortByIndex == (int)InventorySortBy.CategoryName) { return m_ItemCategoryNameComparer; }

            return Comparer<ItemInfo>.Create((i1, i2) => 0);
        }

        /// <summary>
        /// Is the next page available.
        /// </summary>
        /// <returns>True if available.</returns>
        public bool IsNextPageAvailable()
        {
            if (m_PageCount > m_PageIndex + 1) { return true; }

            if (IsItemCategoryTabValid == false) { return false; }

            return m_ItemCategoryTabControl.IsNextTabAvailable();
        }

        /// <summary>
        /// Is the previous page available.
        /// </summary>
        /// <returns>True is available.</returns>
        public bool IsPreviousPageAvailable()
        {
            if (m_PageIndex > 0) { return true; }

            if (IsItemCategoryTabValid == false) { return false; }

            return m_ItemCategoryTabControl.IsPreviousTabAvailable();
        }

        /// <summary>
        /// Go to the next page by shifting the index.
        /// </summary>
        public void NextPage()
        {
            if (!IsNextPageAvailable()) { return; }

            if (IsItemCategoryTabValid == false) {
                m_PageIndex++;
            } else if (m_ItemCategoryTabControl.PageCount <= m_PageIndex + 1) {
                m_ItemCategoryTabControl.NextTab();
                m_PageIndex = 0;
            } else {
                m_PageIndex++;
            }

            Draw();

            m_GridEventSystem.SelectRowButton(false);
        }

        /// <summary>
        /// Go to the previous page by shifting the index.
        /// </summary>
        public void PreviousPage()
        {
            if (!IsPreviousPageAvailable()) { return; }

            if (IsItemCategoryTabValid == false) {
                m_PageIndex--;
            } else if (m_PageIndex <= 0) {
                m_ItemCategoryTabControl.PreviousTab();
                m_PageIndex = m_ItemCategoryTabControl.TabToggles[CategoryPage].PageCount - 1;
            } else {
                m_PageIndex--;
            }

            Draw();

            m_GridEventSystem.SelectRowButton(true);
        }

        /// <summary>
        /// Check if the object contained by this component are part of the database.
        /// </summary>
        /// <param name="database">The database.</param>
        /// <returns>True if all the objects in the component are part of that database.</returns>
        bool IDatabaseSwitcher.IsComponentValidForDatabase(InventorySystemDatabase database)
        {
            if (database == null) { return false; }

            return database.Contains(m_DefaultCategory) && database.Contains(m_HideCategory);
        }

        /// <summary>
        /// Replace any object that is not in the database by an equivalent object in the specified database.
        /// </summary>
        /// <param name="database">The database.</param>
        /// <returns>The objects that have been changed.</returns>
        ModifiedObjectWithDatabaseObjects IDatabaseSwitcher.ReplaceInventoryObjectsBySelectedDatabaseEquivalents(InventorySystemDatabase database)
        {
            if (database == null) { return null; }

            m_DefaultCategory = database.FindSimilar(m_DefaultCategory);
            m_HideCategory = database.FindSimilar(m_HideCategory);

            return null;
        }
    }
}
