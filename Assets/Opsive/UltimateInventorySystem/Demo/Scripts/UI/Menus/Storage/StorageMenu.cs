/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Demo.UI.Menus.Storage
{
    using Opsive.UltimateInventorySystem.Core.InventoryCollections;
    using Opsive.UltimateInventorySystem.UI;
    using Opsive.UltimateInventorySystem.UI.Panels;
    using UnityEngine;
    using UnityEngine.UI;
    using Text = Opsive.UltimateInventorySystem.UI.Text;

    /// <summary>
    /// Storage menu is used to exchange items between to inventories.
    /// </summary>
    public class StorageMenu : DisplayMenuPanel
    {
        [Tooltip("The menu title text.")]
        [SerializeField] protected Text m_MenuTitle;
        [Tooltip("The storage panel.")]
        [SerializeField] protected StoragePanel m_StoragePanel;
        [Tooltip("The store button.")]
        [SerializeField] protected Button m_StoreButton;
        [Tooltip("The retrieve button.")]
        [SerializeField] protected Button m_RetrieveButton;
        [Tooltip("The close menu button.")]
        [SerializeField] protected Button m_CloseButton;

        /// <summary>
        /// Set up the panel.
        /// </summary>
        public override void Setup(DisplayPanelManager manager)
        {
            if (m_IsSetup) { return; }
            base.Setup(manager);

            m_StoreButton.onClick.RemoveAllListeners();
            m_StoreButton.onClick.AddListener(StoreClicked);

            m_RetrieveButton.onClick.RemoveAllListeners();
            m_RetrieveButton.onClick.AddListener(RetrieveClicked);

            m_CloseButton.onClick.RemoveAllListeners();
            m_CloseButton.onClick.AddListener(() => Close(true));
        }

        /// <summary>
        /// Set the client inventory.
        /// </summary>
        /// <param name="inventory">The client inventory.</param>
        public override void SetClientInventory(Inventory inventory)
        {
            base.SetClientInventory(inventory);
            m_StoragePanel.SetClientInventory(inventory);
        }

        /// <summary>
        /// Set the storage inventory.
        /// </summary>
        /// <param name="inventory">The inventory.</param>
        public void SetStorageInventory(Inventory inventory)
        {
            m_StoragePanel.SetStorageInventory(inventory);
        }

        /// <summary>
        /// Open the panel.
        /// </summary>
        /// <param name="previousPanel">The previous panel.</param>
        /// <param name="previousSelectable">The previous selected.</param>
        /// <param name="selectDefault">Select the default selectable.</param>
        public override void Open(DisplayPanel previousPanel = null, Selectable previousSelectable = null,
            bool selectDefault = true)
        {
            base.Open(previousPanel, previousSelectable, selectDefault);

            StoreClicked();
        }

        /// <summary>
        /// Open the store sub panel.
        /// </summary>
        private void StoreClicked()
        {
            m_MenuTitle.text = "Storage - Store";
            m_StoragePanel.Open(this, m_StoreButton);
            m_StoragePanel.OpenStore();
        }

        /// <summary>
        /// Open the retrieve sub panel.
        /// </summary>
        private void RetrieveClicked()
        {
            m_MenuTitle.text = "Storage - Retrieve";
            m_StoragePanel.Open(this, m_RetrieveButton);
            m_StoragePanel.OpenRetrieve();
        }

    }
}
