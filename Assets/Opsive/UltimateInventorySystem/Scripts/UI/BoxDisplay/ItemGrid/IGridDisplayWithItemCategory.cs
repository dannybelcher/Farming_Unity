/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid
{
    using Opsive.UltimateInventorySystem.Core;

    /// <summary>
    /// A grid display with an ItemCategory.
    /// </summary>
    public interface IGridDisplayWithItemCategory : IGridDisplay
    {
        /// <summary>
        /// The itemCategory.
        /// </summary>
        ItemCategory ItemCategoryDisplay { get; }

        /// <summary>
        /// Set the item Category.
        /// </summary>
        /// <param name="itemCategory">The itemCategory.</param>
        void SetItemCategoryDisplay(ItemCategory itemCategory);
    }
}