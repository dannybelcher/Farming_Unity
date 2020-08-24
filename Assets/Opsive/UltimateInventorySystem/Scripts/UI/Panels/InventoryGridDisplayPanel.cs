/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.Panels
{
    using Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid;
    using UnityEngine;

    /// <summary>
    /// The inventory gridUi panel.
    /// </summary>
    public class InventoryGridDisplayPanel : DisplayPanel
    {

        [Tooltip("The inventory grid.")]
        [SerializeField] protected InventoryGrid m_InventoryGrid;

        public InventoryGrid InventoryGrid => m_InventoryGrid;

        /// <summary>
        /// Set up the panel.
        /// </summary>
        public override void Setup(DisplayPanelManager manager)
        {
            base.Setup(manager);
            m_InventoryGrid.SetParentPanel(this);
            m_InventoryGrid.Initialize();
        }
    }
}