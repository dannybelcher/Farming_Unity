/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.Hotbar
{
    /// <summary>
    /// An interface used to get an item hot bar.
    /// </summary>
    public interface IItemHotbarOwner
    {
        ItemHotbar ItemHotbar { get; }
    }
}