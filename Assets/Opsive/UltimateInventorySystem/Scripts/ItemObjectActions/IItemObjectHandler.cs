/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.ItemObjectActions
{
    using Opsive.UltimateInventorySystem.ItemActions;

    /// <summary>
    /// The item Object user interface.
    /// </summary>
    public interface IItemObjectHandler
    {
        ItemUser ItemUser { get; }

        /// <summary>
        /// Update tick use every frame.
        /// </summary>
        /// <param name="usableItemObject">The usable item object.</param>
        void TickUse(IUsableItemObject usableItemObject);

        /// <summary>
        /// Use an item directly without using input.
        /// </summary>
        /// <param name="usableItemObject">The usable item object to use.</param>
        /// <param name="itemActionIndex">The item action index to use.</param>
        void UseItem(IUsableItemObject usableItemObject, int itemActionIndex);
    }
}