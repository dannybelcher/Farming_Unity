/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI
{
    using Opsive.UltimateInventorySystem.Core.InventoryCollections;
    using Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid;
    using Opsive.UltimateInventorySystem.UI.Panels;
    using UnityEngine;

    /// <summary>
    /// The inventory Menu component.
    /// </summary>
    public class InventoryMenu : DisplayPanel
    {

        [Tooltip("The inventory grid.")]
        [SerializeField] public InventoryGrid m_InventoryGrid;
        [Tooltip("The inventory to monitor.")]
        [SerializeField] protected Inventory m_Inventory;

        public Inventory Inventory {
            get => m_Inventory;
            internal set => m_Inventory = value;
        }

        /// <summary>
        /// Open the menu.
        /// </summary>
        protected override void OpenInternal()
        {
            base.OpenInternal();

            if (m_Inventory == null) {
                m_Inventory = GameObject.FindWithTag("Player")?.GetComponent<Inventory>();
                if (m_Inventory == null) {
                    Debug.LogWarning("Inventory is missing in inventory Menu.");
                    return;
                }
            }

            if (!m_InventoryGrid.IsInitialized) {
                m_InventoryGrid.Initialize();
            }

            m_InventoryGrid.SetParentPanel(this);

            m_InventoryGrid.CloseItemAction(false);

            m_InventoryGrid.SetInventory(m_Inventory);

            m_InventoryGrid.Draw();

            m_InventoryGrid.SelectButton(0);
        }
    }
}
