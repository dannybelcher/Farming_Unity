/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI
{
    using Opsive.Shared.Events;
    using Opsive.UltimateInventorySystem.Core;
    using Opsive.UltimateInventorySystem.Core.InventoryCollections;
    using Opsive.UltimateInventorySystem.UI.Panels;
    using UnityEngine;

    /// <summary>
    /// The UI menu panel.
    /// </summary>
    public abstract class DisplayMenuPanel : DisplayPanel
    {
        [Tooltip("If false this menu can be nested into another menu.")]
        [SerializeField] private bool m_IsStandaloneMenu = true;

        protected Inventory m_ClientInventory;

        public bool IsStandaloneMenu => m_IsStandaloneMenu;
        public Inventory ClientInventory => m_ClientInventory;

        /// <summary>
        /// Set the inventory.
        /// </summary>
        /// <param name="inventory">The inventory.</param>
        public virtual void SetClientInventory(Inventory inventory)
        {
            m_ClientInventory = inventory;
        }

        /// <summary>
        /// Send an event that the menu was opened.
        /// </summary>
        protected override void OpenInternal()
        {
            base.OpenInternal();
            if (m_IsStandaloneMenu == false) { return; }
            EventHandler.ExecuteEvent<DisplayMenuPanel, bool>(m_Manager.PanelOwner, EventNames.c_GameObject_OnOpen_UIMenuPanel_Bool, this, true);
        }

        /// <summary>
        /// Send an event that the menu was closed.
        /// </summary>
        /// <param name="selectPrevious">Should the previous selectable be selected.</param>
        public override void Close(bool selectPrevious = true)
        {
            base.Close(selectPrevious);
            if (m_IsStandaloneMenu == false) { return; }
            EventHandler.ExecuteEvent<DisplayMenuPanel, bool>(m_Manager.PanelOwner, EventNames.c_GameObject_OnOpen_UIMenuPanel_Bool, this, false);
        }
    }
}