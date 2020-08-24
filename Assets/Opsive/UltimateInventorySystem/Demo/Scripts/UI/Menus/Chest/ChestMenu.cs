/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Demo.UI.Menus.Chest
{
    using Opsive.UltimateInventorySystem.Core;
    using Opsive.UltimateInventorySystem.Core.DataStructures;
    using Opsive.UltimateInventorySystem.Demo.UI.VisualStructures;
    using Opsive.UltimateInventorySystem.UI;
    using Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid;
    using Opsive.UltimateInventorySystem.UI.Panels;
    using System.Threading.Tasks;
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>
    /// The Chest menu is used to display and retrieve items from a chest. 
    /// </summary>
    public class ChestMenu : DisplayMenuPanel
    {

        [Tooltip("The inventory Grid.")]
        [SerializeField] protected InventoryGrid m_InventoryGrid;
        [Tooltip("The Item Description panel.")]
        [SerializeField] protected ItemDescriptionPanel m_ItemDescriptionPanel;
        [Tooltip("The take all button.")]
        [SerializeField] protected Button m_TakeAllButton;
        [Tooltip("The cancel button.")]
        [SerializeField] protected Button m_CancelButton;
        [Tooltip("The Quantity picker panel.")]
        [SerializeField] protected QuantityPickerPanel m_QuantityPickerPanel;

        protected IChest m_Chest;

        /// <summary>
        /// Setup the component.
        /// </summary>
        public override void Setup(DisplayPanelManager manager)
        {
            base.Setup(manager);

            m_InventoryGrid.Initialize();
            m_InventoryGrid.SetParentPanel(this);
            m_InventoryGrid.OnElementClicked += ItemClicked;
            m_InventoryGrid.OnElementSelected += ItemSelected;
            m_InventoryGrid.OnEmptySelected += (x) => m_ItemDescriptionPanel.Close();

            m_TakeAllButton.onClick.AddListener(TakeAll);
            m_CancelButton.onClick.AddListener(() => Close());

            FindAndBindChests();
        }

        /// <summary>
        /// Find and reference all the chests in the scene.
        /// </summary>
        protected virtual void FindAndBindChests()
        {
            var allChests = FindObjectsOfType<Chest>();
            for (int i = 0; i < allChests.Length; i++) { allChests[i].ChestMenu = this; }
        }

        /// <summary>
        /// An Item amount is selected.
        /// </summary>
        /// <param name="itemInfo">The item info.</param>
        /// <param name="index">The index.</param>
        private void ItemSelected(ItemInfo itemInfo, int index)
        {
            if (!m_ItemDescriptionPanel.IsOpen) { m_ItemDescriptionPanel.Open(); }
            m_ItemDescriptionPanel.ItemDescriptionDisplay.SetItem(itemInfo);
        }

        /// <summary>
        /// Take all the items from the chest.
        /// </summary>
        private void TakeAll()
        {
            m_Chest.Inventory.MainItemCollection.GiveAllItems(
                m_ClientInventory.MainItemCollection, null);
            Close();
        }

        /// <summary>
        /// Open the UI interanally.
        /// </summary>
        protected override void OpenInternal()
        {
            base.OpenInternal();

            if (m_ItemDescriptionPanel.ItemDescriptionDisplay is FullItemDescriptionDisplay fullItemDescriptionUI) {
                fullItemDescriptionUI.SetInventory(m_ClientInventory);
            }

            m_QuantityPickerPanel.Close(false);

            m_InventoryGrid.SetInventory(m_Chest.Inventory);
            m_InventoryGrid.Draw();
            m_InventoryGrid.SelectButton(0);
        }

        /// <summary>
        /// Set the chest.
        /// </summary>
        /// <param name="chest">The chest.</param>
        public void SetChest(IChest chest)
        {
            m_Chest = chest;
        }

        /// <summary>
        /// Click an item amount.
        /// </summary>
        /// <param name="itemInfo">The item info.</param>
        /// <param name="index">The index.</param>
        private void ItemClicked(ItemInfo itemInfo, int index)
        {
            m_QuantityPickerPanel.Open(this, m_InventoryGrid.GetButton(index));

            m_QuantityPickerPanel.QuantityPicker.MinQuantity = 0;
            m_QuantityPickerPanel.QuantityPicker.MaxQuantity = itemInfo.Amount;

            m_QuantityPickerPanel.ConfirmCancelPanel.SetConfirmText("Take");
            m_QuantityPickerPanel.QuantityPicker.SetQuantity(itemInfo.Amount);

#pragma warning disable 4014
            WaitForQuantityDecision(itemInfo.Item);
#pragma warning restore 4014
        }

        /// <summary>
        /// Wait for the quantity picker to return an amount.
        /// </summary>
        /// <param name="item">The item.</param>
        /// <returns>The task to await.</returns>
        private async Task WaitForQuantityDecision(Item item)
        {
            var quantity = await m_QuantityPickerPanel.WaitForQuantity();

            if (quantity < 1) { return; }

            m_Chest.Inventory.MainItemCollection.GiveItem(
                (ItemInfo)(item, quantity),
                m_ClientInventory.MainItemCollection,
                null);

            m_InventoryGrid.Draw();
        }

        /// <summary>
        /// Close the UI panel.
        /// </summary>
        /// <param name="selectPrevious">Select the previous selectable.</param>
        public override void Close(bool selectPrevious = true)
        {
            base.Close(selectPrevious);

            if (m_Chest.Inventory.MainItemCollection.GetAllItemStacks().Count != 0) {
                m_Chest.Close();
            }

            m_ItemDescriptionPanel.Close();
        }
    }
}
