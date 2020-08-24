/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.ItemObjectActions
{
    using Opsive.UltimateInventorySystem.Core;

    /// <summary>
    /// Interface for a usable item object.
    /// </summary>
    public interface IUsableItemObject
    {
        /// <summary>
        /// The item object use actions.
        /// </summary>
        IItemObjectUseAction[] Actions { get; }

        /// <summary>
        /// The item object.
        /// </summary>
        ItemObject ItemObject { get; }
    }
}