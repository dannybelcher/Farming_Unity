/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid
{
    using Opsive.UltimateInventorySystem.UI.Interactables;
    using UnityEngine;

    /// <summary>
    /// Inventory list UI adds a scrollbar to an inventory grid ui.
    /// </summary>
    public class InventoryList : InventoryGrid
    {
        [Tooltip("The scroll bar.")]
        [SerializeField] protected ScrollbarWithButtons m_Scrollbar;

        protected int m_ScrollIndex;

        protected override int StartIndex
            => m_ScrollIndex;
        protected override int EndIndex
            => m_ScrollIndex + m_GridSize.y;

        /// <summary>
        /// Initialize the component.
        /// </summary>
        public override void Initialize()
        {
            base.Initialize();

            m_ScrollIndex = 0;

            m_GridEventSystem.OnUnavailableNavigationDown += ScrollDown;
            m_GridEventSystem.OnUnavailableNavigationUp += ScrollUp;

            m_Scrollbar.OnScrollValueChanged += ScrollValueChanged;
        }

        /// <summary>
        /// Scroll up.
        /// </summary>
        protected virtual void ScrollUp()
        {
            m_Scrollbar.NegativePressed();
        }

        /// <summary>
        /// Scroll Down.
        /// </summary>
        protected virtual void ScrollDown()
        {
            m_Scrollbar.PositivePressed();
        }

        /// <summary>
        /// Change the scroll value.
        /// </summary>
        /// <param name="index">The new index.</param>
        protected virtual void ScrollValueChanged(int index)
        {
            m_ScrollIndex = index;
            ScrollValueChangedInternal();
        }

        /// <summary>
        /// Draw the list.
        /// </summary>
        protected virtual void ScrollValueChangedInternal()
        {
            Draw();
        }

        /// <summary>
        /// Set the category page counts.
        /// </summary>
        protected override void SetCategoryPageCounts()
        {
            m_Scrollbar.SetScrollStep(m_ScrollIndex);

            var listSlice = GetFilteredAndSortedItemAmounts(ref m_ItemAmounts, CategoryPage, -1);

            m_Scrollbar.SetupScrollbar(listSlice.Count - m_GridSize.y);

            if (m_ItemCategoryTabControl == null) { return; }

            for (int i = 0; i < m_ItemCategoryTabControl.TabObjects.Count; i++) {
                var category = m_ItemCategoryTabControl.TabObjects[i];

                m_ItemCategoryTabControl.SetPageCountForTab(category, 1);
            }
        }

    }
}