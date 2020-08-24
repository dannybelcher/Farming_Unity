/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Demo.UI.Menus.Upgrade
{
    using Opsive.UltimateInventorySystem.Core;
    using Opsive.UltimateInventorySystem.Core.DataStructures;
    using Opsive.UltimateInventorySystem.Core.InventoryCollections;
    using Opsive.UltimateInventorySystem.Demo.CharacterControl;
    using Opsive.UltimateInventorySystem.Demo.CharacterControl.Player;
    using Opsive.UltimateInventorySystem.UI;
    using Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid;
    using Opsive.UltimateInventorySystem.UI.Panels;
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>
    /// The upgrade menu used in the demo to upgrade items.
    /// </summary>
    public class UpgradeMenu : DisplayMenuPanel
    {

        [Tooltip("The upgradable items inventory grid.")]
        [SerializeField] protected InventoryGrid m_UpgradableItemsInventoryGrid;
        [Tooltip("The item upgrade panel.")]
        [SerializeField] protected ItemUpgradePanel m_ItemUpgradePanel;

        [Tooltip("The upgrade items inventory grid panel.")]
        [SerializeField] protected InventoryGridDisplayPanel m_UpgradesInventoryGridDisplayPanel;
        [Tooltip("The upgradable item description.")]
        [SerializeField] protected ItemDescriptionPanel m_ItemDescriptionPanel;
        [Tooltip("The upgradable item description preview.")]
        [SerializeField] protected ItemDescriptionPanel m_ItemPreviewDescriptionPanel;

        protected ItemInfo m_SelectedUpgradableItemInfo;
        protected int m_SelectedUpgradeSlot;
        protected CharacterStats m_CharacterStats;

        /// <summary>
        /// Set up the panel.
        /// </summary>
        public override void Setup(DisplayPanelManager manager)
        {
            if (m_IsSetup) { return; }
            base.Setup(manager);

            m_UpgradableItemsInventoryGrid.SetParentPanel(this);
            m_UpgradableItemsInventoryGrid.OnItemClicked += OnItemClicked;
            m_ItemUpgradePanel.OnUpgradeSlotClicked += OnUpgradeSlotClicked;
            m_UpgradesInventoryGridDisplayPanel.InventoryGrid.OnItemClicked += OnUpgradeItemClicked;
            m_UpgradesInventoryGridDisplayPanel.InventoryGrid.OnItemSelected += OnUpgradeItemSelected;
            m_UpgradesInventoryGridDisplayPanel.OnClose += ClosingUpgradeableInventory;

            m_ItemUpgradePanel.OnClose += () => m_ItemDescriptionPanel.Close();
            m_ItemUpgradePanel.OnItemChanged += UpgradeItemChanged;

            m_ItemDescriptionPanel.Close();
            m_ItemDescriptionPanel.ItemDescriptionDisplay.Clear();

            m_ItemPreviewDescriptionPanel.Close();
            m_ItemPreviewDescriptionPanel.ItemDescriptionDisplay.Clear();
        }

        /// <summary>
        /// Upgrade item has changed.
        /// </summary>
        private void UpgradeItemChanged()
        {
            m_ItemDescriptionPanel.ItemDescriptionDisplay.Draw();
            m_UpgradableItemsInventoryGrid.Draw();
        }

        /// <summary>
        /// Set the client inventory.
        /// </summary>
        /// <param name="inventory">The inventory.</param>
        public override void SetClientInventory(Inventory inventory)
        {
            base.SetClientInventory(inventory);

            m_CharacterStats = inventory.GetComponent<PlayerCharacter>().CharacterStats;
            m_UpgradableItemsInventoryGrid.Initialize();
            m_UpgradableItemsInventoryGrid.SetInventory(m_ClientInventory);
            m_UpgradesInventoryGridDisplayPanel.InventoryGrid.Initialize();
            m_UpgradesInventoryGridDisplayPanel.InventoryGrid.SetInventory(m_ClientInventory);
            m_ItemUpgradePanel.UpgradeItemsInventory = inventory;
        }

        /// <summary>
        /// Open the panel.
        /// </summary>
        /// <param name="previousPanel">The previous panel.</param>
        /// <param name="previousSelectable">The previous selected.</param>
        /// <param name="selectDefault">Select the default.</param>
        public override void Open(DisplayPanel previousPanel = null, Selectable previousSelectable = null,
            bool selectDefault = true)
        {
            base.Open(previousPanel, previousSelectable, selectDefault);

            m_UpgradableItemsInventoryGrid.Draw();
            m_UpgradableItemsInventoryGrid.SelectButton(0);
        }

        /// <summary>
        /// An upgradable item was clicked.
        /// </summary>
        /// <param name="inventoryGrid">The inventory grid.</param>
        /// <param name="itemInfo">The item info.</param>
        /// <param name="index">The index.</param>
        protected virtual void OnItemClicked(ItemInfo itemInfo, int index)
        {
            m_SelectedUpgradableItemInfo = itemInfo;
            m_ItemUpgradePanel.SetUpgradeableItemInfo(itemInfo);
            m_ItemUpgradePanel.Open(this, m_UpgradableItemsInventoryGrid.GetButton(index));
            m_ItemDescriptionPanel.Open();
            m_ItemDescriptionPanel.ItemDescriptionDisplay.SetItem(m_SelectedUpgradableItemInfo);
            m_ItemDescriptionPanel.ItemDescriptionDisplay.Draw();
        }

        /// <summary>
        /// A upgrade slot was clicked.
        /// </summary>
        /// <param name="item">The item in the slot.</param>
        /// <param name="index">The index.</param>
        private void OnUpgradeSlotClicked(Item item, int index)
        {
            m_SelectedUpgradeSlot = index;

            m_UpgradesInventoryGridDisplayPanel.Open(m_ItemUpgradePanel, m_ItemUpgradePanel.GetSlotButton(index));
            m_UpgradesInventoryGridDisplayPanel.InventoryGrid.Draw();
            m_UpgradesInventoryGridDisplayPanel.InventoryGrid.SelectButton(0);

            m_ItemPreviewDescriptionPanel.Open();
        }

        /// <summary>
        /// Closing the inner panel.
        /// </summary>
        private void ClosingUpgradeableInventory()
        {
            m_ItemPreviewDescriptionPanel.Close();
            m_ItemUpgradePanel.ResetFromPreview(m_SelectedUpgradeSlot);
        }

        /// <summary>
        /// Upgrade item was clicked.
        /// </summary>
        /// <param name="inventoryGrid">The inventory grid.</param>
        /// <param name="itemInfo">The item info.</param>
        /// <param name="index">The index.</param>
        private void OnUpgradeItemClicked(ItemInfo itemInfo, int index)
        {
            m_UpgradesInventoryGridDisplayPanel.Close();
            m_ItemUpgradePanel.SetUpgradeInSlot(itemInfo.Item, m_SelectedUpgradeSlot);
        }

        /// <summary>
        /// Upgrade item was selected.
        /// </summary>
        /// <param name="inventoryGrid">The inventory grid.</param>
        /// <param name="itemInfo">The item info.</param>
        /// <param name="index">The index.</param>
        private void OnUpgradeItemSelected(ItemInfo itemInfo, int index)
        {
            //Set the upgrade to get a preview
            if (itemInfo.Item == null) { return; }
            m_ItemUpgradePanel.SetUpgradePreviewInSlot(itemInfo.Item, m_SelectedUpgradeSlot);
            m_ItemPreviewDescriptionPanel.ItemDescriptionDisplay.SetItem(m_SelectedUpgradableItemInfo);
            m_ItemPreviewDescriptionPanel.ItemDescriptionDisplay.Draw();
        }

        /// <summary>
        /// Close the panel.
        /// </summary>
        /// <param name="selectPrevious">Select the previous selectable.</param>
        public override void Close(bool selectPrevious = true)
        {
            base.Close(selectPrevious);
            m_CharacterStats.UpdateStats();
        }
    }
}
