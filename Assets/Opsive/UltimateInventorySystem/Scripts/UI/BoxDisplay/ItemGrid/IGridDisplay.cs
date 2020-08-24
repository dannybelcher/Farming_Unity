/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid
{
    /// <summary>
    /// A grid display.
    /// </summary>
    public interface IGridDisplay
    {
        /// <summary>
        /// The number of elements in the grid.
        /// </summary>
        int ElementsCount { get; }

        /// <summary>
        /// The grid component.
        /// </summary>
        GridBase GridBase { get; }
    }
}