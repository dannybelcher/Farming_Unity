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
    /// Abstract class for a display binding.
    /// </summary>
    public abstract class DisplayBinding : MonoBehaviour
    {
        protected DisplayPanel m_Display;

        /// <summary>
        /// Initialize the display binding.
        /// </summary>
        /// <param name="display">The display to bind to.</param>
        public virtual void Initialize(DisplayPanel display)
        {
            m_Display = display;
        }
    }
}