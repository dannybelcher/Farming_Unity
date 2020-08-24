/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Demo.UI.Menus.Storage
{
    using Opsive.UltimateInventorySystem.Core.DataStructures;
    using Opsive.UltimateInventorySystem.Core.InventoryCollections;
    using Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid;
    using Opsive.UltimateInventorySystem.UI.Panels;
    using System.Threading.Tasks;
    using UnityEngine;

    /// <summary>
    /// The storage panel. Used to exchange item between two inventories.
    /// </summary>
    public class StoragePanel : DisplayPanel
    {

        [Tooltip("The client inventory Grid.")]
        [SerializeField] protected InventoryGrid m_ClientInventoryGrid;

        [Tooltip("The storage inventory Grid.")]
        [SerializeField] protected InventoryGrid m_StorageInventoryGrid;
        [Tooltip("The quantity picker panel.")]
        [SerializeField] protected QuantityPickerPanel m_QuantityPickerPanel;

        protected Inventory m_ClientInventory;
        protected Inventory m_StorageInventory;
        protected ItemInfo m_SelectedItemInfo;

        /// <summary>
        /// Set up the panel.
        /// </summary>
        public override void Setup(DisplayPanelManager manager)
        {
            if (m_IsSetup) { return; }
            base.Setup(manager);

            m_ClientInventoryGrid.Initialize();
            m_ClientInventoryGrid.SetParentPanel(this);
            m_StorageInventoryGrid.Initialize();
            m_StorageInventoryGrid.SetParentPanel(this);

            m_ClientInventoryGrid.OnItemClicked += ClientItemClicked;
            m_StorageInventoryGrid.OnItemClicked += StorageItemClicked;
        }

        /// <summary>
        /// Set the client inventory.
        /// </summary>
        /// <param name="inventory">The client inventory.</param>
        public void SetClientInventory(Inventory inventory)
        {
            m_ClientInventory = inventory;
            m_ClientInventoryGrid.SetInventory(inventory);
        }

        /// <summary>
        /// Set the storage inventory.
        /// </summary>
        /// <param name="inventory">The storage inventory.</param>
        public void SetStorageInventory(Inventory inventory)
        {
            m_StorageInventory = inventory;
            m_StorageInventoryGrid.SetInventory(m_StorageInventory);
        }

        /// <summary>
        /// Opent the retrieve sub panel.
        /// </summary>
        public void OpenRetrieve()
        {
            DrawInventories();
            m_StorageInventoryGrid.SelectButton(0);
        }

        /// <summary>
        /// Open the stor sub panel.
        /// </summary>
        public void OpenStore()
        {
            DrawInventories();
            m_ClientInventoryGrid.SelectButton(0);
        }

        /// <summary>
        /// Draw both inventories.
        /// </summary>
        private void DrawInventories()
        {
            m_ClientInventoryGrid.Draw();
            m_StorageInventoryGrid.Draw();
        }

        /// <summary>
        /// An item in the storage was clicked.
        /// </summary>
        /// <param name="inventoryGrid">The inventory grid UI.</param>
        /// <param name="itemInfo">The item info.</param>
        /// <param name="index">The index.</param>
        private void StorageItemClicked(ItemInfo itemInfo, int index)
        {
            m_SelectedItemInfo = itemInfo;
            m_QuantityPickerPanel.Open(this, m_StorageInventoryGrid.GetButton(index));

            m_QuantityPickerPanel.QuantityPicker.MinQuantity = 0;
            m_QuantityPickerPanel.QuantityPicker.MaxQuantity = itemInfo.Amount;

            m_QuantityPickerPanel.ConfirmCancelPanel.SetConfirmText("Retrieve");
            m_QuantityPickerPanel.QuantityPicker.SetQuantity(1);

#pragma warning disable 4014
            WaitForQuantityDecision(false);
#pragma warning restore 4014
        }

        /// <summary>
        /// The clients item was clicked.
        /// </summary>
        /// <param name="inventoryGrid">The inventory grid ui.</param>
        /// <param name="itemInfo">The item info.</param>
        /// <param name="index">The index.</param>
        private void ClientItemClicked(ItemInfo itemInfo, int index)
        {
            m_SelectedItemInfo = itemInfo;
            m_QuantityPickerPanel.Open(this, m_ClientInventoryGrid.GetButton(index));

            m_QuantityPickerPanel.QuantityPicker.MinQuantity = 0;
            m_QuantityPickerPanel.QuantityPicker.MaxQuantity = itemInfo.Amount;

            m_QuantityPickerPanel.ConfirmCancelPanel.SetConfirmText("Store");
            m_QuantityPickerPanel.QuantityPicker.SetQuantity(1);

#pragma warning disable 4014
            WaitForQuantityDecision(true);
#pragma warning restore 4014
        }

        /// <summary>
        /// Wait for the player to choose a quantity.
        /// </summary>
        /// <param name="store">Store or Retrieve.</param>
        /// <returns>The task.</returns>
        private async Task WaitForQuantityDecision(bool store)
        {
            var quantity = await m_QuantityPickerPanel.WaitForQuantity();

            if (quantity < 1) { return; }

            if (store) {
                var clientItemCollection = m_SelectedItemInfo.Inventory == (IInventory)m_ClientInventory
                    ? m_SelectedItemInfo.ItemCollection
                    : m_ClientInventory.MainItemCollection;

                clientItemCollection.GiveItem(
                    (quantity, m_SelectedItemInfo),
                    m_StorageInventory.MainItemCollection,
                    (info => clientItemCollection.AddItem(info, info.ItemStack)));
            } else {
                m_StorageInventory.MainItemCollection.GiveItem(
                    (quantity, m_SelectedItemInfo),
                    m_ClientInventory.MainItemCollection,
                    (info => m_StorageInventory.MainItemCollection.AddItem(info, info.ItemStack)));
            }

            m_StorageInventoryGrid.Draw();
            m_ClientInventoryGrid.Draw();
        }
    }
}