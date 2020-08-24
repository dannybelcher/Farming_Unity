/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay
{
    /// <summary>
    /// A box select.
    /// </summary>
    public interface IBoxSelectable
    {
        /// <summary>
        /// Select or unselect the box.
        /// </summary>
        /// <param name="select">select or unselect.</param>
        void Select(bool select);
    }

    /// <summary>
    /// A box which is clickable.
    /// </summary>
    public interface IBoxClickable
    {
        /// <summary>
        /// Click the box.
        /// </summary>
        void Click();
    }
}