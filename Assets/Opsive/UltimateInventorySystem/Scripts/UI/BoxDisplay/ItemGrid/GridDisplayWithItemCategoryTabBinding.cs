/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid
{
    using Opsive.UltimateInventorySystem.UI.Panels;
    using UnityEngine;

    /// <summary>
    /// A grid display with an item category tab binding.
    /// </summary>
    public class GridDisplayWithItemCategoryTabBinding : DisplayBinding
    {
        [Tooltip("The category tab control.")]
        [SerializeField] protected ItemCategoryTabControl m_CategoryTabControl;

        protected IGridDisplayWithItemCategory m_GridDisplayWithItemCategory;

        /// <summary>
        /// Initialize the display binding.
        /// </summary>
        /// <param name="display">The display.</param>
        public override void Initialize(DisplayPanel display)
        {
            base.Initialize(display);

            m_GridDisplayWithItemCategory = display as IGridDisplayWithItemCategory;
            if (m_GridDisplayWithItemCategory == null) { return; }

            m_CategoryTabControl.Initialize();
            m_CategoryTabControl.OnPageChange += PageChanged;

            m_GridDisplayWithItemCategory.GridBase.GridEventSystem.OnUnavailableNavigationLeft +=
                () => m_CategoryTabControl.PreviousPage();
            m_GridDisplayWithItemCategory.GridBase.GridEventSystem.OnUnavailableNavigationRight +=
                () => m_CategoryTabControl.NextPage();
            m_GridDisplayWithItemCategory.GridBase.OnBeforeDraw += BeforeDrawing;

            m_GridDisplayWithItemCategory.SetItemCategoryDisplay(m_CategoryTabControl.CurrentTab);
        }

        /// <summary>
        /// Send events before drawing.
        /// </summary>
        private void BeforeDrawing()
        {
            SetCategoryPageCounts();

            var newIndex = m_CategoryTabControl.PageIndex * m_GridDisplayWithItemCategory.GridBase.GridSizeCount;
            m_GridDisplayWithItemCategory.GridBase.SetIndex(newIndex);
        }

        /// <summary>
        /// Draw the grid when the page changes.
        /// </summary>
        private void PageChanged()
        {
            m_GridDisplayWithItemCategory.SetItemCategoryDisplay(m_CategoryTabControl.CurrentTab);

            m_GridDisplayWithItemCategory.GridBase.Draw();

            m_GridDisplayWithItemCategory.GridBase.GridEventSystem.SelectRowButton(true);
        }

        /// <summary>
        /// Set the category page counts.
        /// </summary>
        protected virtual void SetCategoryPageCounts()
        {
            var count = m_GridDisplayWithItemCategory.ElementsCount;
            var category = m_GridDisplayWithItemCategory.ItemCategoryDisplay;

            var pageCount = 1 + ((count - 1) / m_GridDisplayWithItemCategory.GridBase.GridSizeCount);
            m_CategoryTabControl.SetPageCountForTab(category, pageCount);

        }
    }
}