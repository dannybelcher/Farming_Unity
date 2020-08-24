/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.ItemObjectActions
{
    /// <summary>
    /// An interface for an item object use action.
    /// </summary>
    public interface IItemObjectUseAction
    {
        /// <summary>
        /// The use input.
        /// </summary>
        bool UseInput { get; }

        /// <summary>
        /// The target action component.
        /// </summary>
        ItemObjectAction TargetAction { get; }
    }
}