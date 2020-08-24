/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Demo.UI.Menus.Shop
{
    using Core.DataStructures;
    using Core.InventoryCollections;
    using Exchange;
    using Exchange.Shops;
    using Opsive.UltimateInventorySystem.UI.BoxDisplay;
    using Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid;
    using Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid.ItemBoxes;
    using UltimateInventorySystem.UI.Panels;
    using UltimateInventorySystem.UI.VisualStructures;
    using UnityEngine;

    /// <summary>
    /// Shop panel is used to interact with a shop component.
    /// </summary>
    public class ShopPanel : DisplayPanel
    {

        [Tooltip("The inventory grid UI.")]
        [SerializeField] protected InventoryGrid m_InventoryGrid;
        [Tooltip("The quantity picker panel.")]
        [SerializeField] protected QuantityPickerPanel m_QuantityPickerPanel;
        [Tooltip("The currency UI displaying the total price.")]
        [SerializeField] protected CurrencyDisplay m_TotalPrice;

        protected ShopBase m_Shop;

        protected bool m_Buying;

        protected CurrencyCollection m_TempCurrencyCollection;
        protected Inventory m_ShopperClientInventory;
        private ICurrencyOwner<CurrencyCollection> m_ShopperClientCurrencyOwner;

        protected ItemInfo m_SelectedItemInfo;

        /// <summary>
        /// Set up the panel.
        /// </summary>
        ///  <param name="manager">The display panel manager.</param>
        public override void Setup(DisplayPanelManager manager)
        {
            if (m_IsSetup) { return; }
            base.Setup(manager);

            m_TempCurrencyCollection = new CurrencyCollection();

            m_InventoryGrid.Initialize();
            m_InventoryGrid.SetParentPanel(this);

            m_InventoryGrid.BoxDrawer.AfterDrawing += DrawBuySellPrice;

            m_InventoryGrid.OnItemClicked += OnItemClicked;
            m_InventoryGrid.OnItemSelected += OnItemSelected;

            m_QuantityPickerPanel.OnAmountChanged += QuantityPickerAmountChanged;
            m_QuantityPickerPanel.ConfirmCancelPanel.OnConfirm += BuySellItem;
        }

        /// <summary>
        /// Set the shop.
        /// </summary>
        /// <param name="shop">The shop.</param>
        public virtual void SetShop(ShopBase shop)
        {
            if (shop == null) { return; }
            if (m_Shop == shop) { return; }

            if ((shop is ShopCurrencyCollection shopCurrencyCollection) == false) {
                Debug.LogWarning("The shop menu only accepts Currency Collection shops.");
                return;
            }

            m_Shop = shop;

            m_InventoryGrid.SetInventory(m_Shop.Inventory);
        }

        /// <summary>
        /// Set the client.
        /// </summary>
        /// <param name="inventory">The inventory.</param>
        public void SetShopperClientInventory(Inventory inventory)
        {
            m_ShopperClientInventory = inventory;
            m_ShopperClientCurrencyOwner = m_ShopperClientInventory.GetCurrencyComponent<CurrencyCollection>();
        }

        /// <summary>
        /// Open buy.
        /// </summary>
        public void OpenBuy()
        {
            m_Buying = true;
            m_InventoryGrid.SetInventory(m_Shop.Inventory);
            m_InventoryGrid.Draw();
            m_InventoryGrid.SelectButton(0);
        }

        /// <summary>
        /// Open sell.
        /// </summary>
        public void OpenSell()
        {
            m_Buying = false;
            m_InventoryGrid.SetInventory(m_ShopperClientInventory);
            m_InventoryGrid.Draw();
            m_InventoryGrid.SelectButton(0);
        }

        /// <summary>
        /// Get the price of an item amount.
        /// </summary>
        /// <param name="itemInfo">The item.</param>
        /// <returns>The currency collection.</returns>
        protected CurrencyCollection GetPrice(ItemInfo itemInfo)
        {
            if (itemInfo.Item == null) { return null; }
            var shop = (ShopCurrencyCollection)m_Shop;

            if (m_Buying) {
                if (shop.TryGetBuyValueForBuyer(m_ShopperClientInventory, itemInfo, ref m_TempCurrencyCollection)) {
                    return m_TempCurrencyCollection;
                }
            } else {
                if (shop.TryGetSellValueForSeller(m_ShopperClientInventory, itemInfo, ref m_TempCurrencyCollection)) {
                    return m_TempCurrencyCollection;
                }
            }

            return null;
        }

        /// <summary>
        /// Draw the price for an item.
        /// </summary>
        /// <param name="item">The item.</param>
        /// <param name="currencyDisplay">The currency UI.</param>
        protected void DrawPriceTo(ItemInfo itemInfo, CurrencyDisplay currencyDisplay)
        {
            var price = GetPrice(itemInfo);

            if (price == null) {
                currencyDisplay.DrawEmptyCurrency();
                return;

            }
            currencyDisplay.DrawCurrency(m_TempCurrencyCollection);
        }

        /// <summary>
        /// The quantity picker changed value.
        /// </summary>
        /// <param name="quantity">The quantity.</param>
        protected void QuantityPickerAmountChanged(int quantity)
        {
            DrawPriceTo((quantity, m_SelectedItemInfo), m_TotalPrice);
        }

        /// <summary>
        /// Draw buy or sell price.
        /// </summary>
        /// <param name="itemBoxObject">The item box ui.</param>
        /// <param name="itemInfo">The item info.</param>
        protected virtual void DrawBuySellPrice(BoxObject<ItemInfo> itemBoxObject, ItemInfo itemInfo)
        {
            if (m_Buying) {
                DrawBuyPrice(itemBoxObject, itemInfo);
            } else {
                DrawSellPrice(itemBoxObject, itemInfo);
            }
        }

        /// <summary>
        /// Draw the buy price.
        /// </summary>
        /// <param name="itemBoxObject">The item box ui.</param>
        /// <param name="itemInfo">The item info.</param>
        protected virtual void DrawBuyPrice(BoxObject<ItemInfo> itemBoxObject, ItemInfo itemInfo)
        {
            var currencyUI = FindItemCurrencyUI(itemBoxObject);
            if (currencyUI == null) { return; }

            DrawPriceTo((1, itemInfo), currencyUI);
        }

        /// <summary>
        /// Draw the sell price.
        /// </summary>
        /// <param name="itemBoxObject">The item box ui.</param>
        /// <param name="itemInfo">The item info.</param>
        protected virtual void DrawSellPrice(BoxObject<ItemInfo> itemBoxObject, ItemInfo itemInfo)
        {
            var currencyUI = FindItemCurrencyUI(itemBoxObject);
            if (currencyUI == null) { return; }

            DrawPriceTo((1, itemInfo), currencyUI);
        }

        /// <summary>
        /// Find the currency UI on the item box.
        /// </summary>
        /// <param name="itemBoxObject">The item box UI.</param>
        /// <returns>The currency UI.</returns>
        protected virtual CurrencyDisplay FindItemCurrencyUI(BoxObject<ItemInfo> itemBoxObject)
        {
            for (int i = 0; i < itemBoxObject.Modules.Length; i++) {
                if (itemBoxObject.Modules[i] is CurrencyItemBox currencyComponent) {
                    return currencyComponent.CurrencyDisplay;
                }
            }

            return null;
        }

        /// <summary>
        /// The event when selecting an item.
        /// </summary>
        /// <param name="inventoryGrid">The inventory grid UI.</param>
        /// <param name="itemInfo">The item info.</param>
        /// <param name="index">The index.</param>
        protected virtual void OnItemSelected(ItemInfo itemInfo, int index)
        {
            if (m_QuantityPickerPanel.IsOpen == false) { return; }
            if (m_SelectedItemInfo.Item == itemInfo.Item) { return; }

            m_SelectedItemInfo = itemInfo;
            m_QuantityPickerPanel.SetPreviousSelectable(m_InventoryGrid.GetButton(index));

            m_QuantityPickerPanel.QuantityPicker.MinQuantity = 1;

            if (m_Buying) {
                var price = GetPrice((1, itemInfo));
                var quotient = m_ShopperClientCurrencyOwner.PotentialQuotientFor(price);

                m_QuantityPickerPanel.QuantityPicker.MaxQuantity = Mathf.Max(quotient, 1);

                m_QuantityPickerPanel.ConfirmCancelPanel.EnableConfirm(quotient > 0);
            } else {
                m_QuantityPickerPanel.QuantityPicker.MaxQuantity = itemInfo.Amount;
            }

            m_QuantityPickerPanel.QuantityPicker.SetQuantity(1);

            var quantity = m_QuantityPickerPanel.QuantityPicker.Quantity;

            DrawPriceTo((quantity, m_SelectedItemInfo), m_TotalPrice);
        }

        /// <summary>
        /// The event when clicking an item.
        /// </summary>
        /// <param name="inventoryGrid">The inventory grid UI.</param>
        /// <param name="itemInfo">The item info.</param>
        /// <param name="index">The index.</param>
        protected virtual void OnItemClicked(ItemInfo itemInfo, int index)
        {
            m_SelectedItemInfo = itemInfo;
            m_QuantityPickerPanel.Open(this, m_InventoryGrid.GetButton(index));

            m_QuantityPickerPanel.QuantityPicker.MinQuantity = 1;
            if (m_Buying) {
                var price = GetPrice((1, itemInfo));
                var quotient = m_ShopperClientCurrencyOwner.PotentialQuotientFor(price);

                m_QuantityPickerPanel.QuantityPicker.MaxQuantity = Mathf.Max(quotient, 1);

                m_QuantityPickerPanel.ConfirmCancelPanel.EnableConfirm(quotient > 0);
                m_QuantityPickerPanel.ConfirmCancelPanel.SetConfirmText("Buy");
            } else {
                m_QuantityPickerPanel.QuantityPicker.MaxQuantity = itemInfo.Amount;

                m_QuantityPickerPanel.ConfirmCancelPanel.EnableConfirm(true);
                m_QuantityPickerPanel.ConfirmCancelPanel.SetConfirmText("Sell");
            }

            m_QuantityPickerPanel.QuantityPicker.SetQuantity(1);

            var quantity = m_QuantityPickerPanel.QuantityPicker.Quantity;

            DrawPriceTo((quantity, m_SelectedItemInfo), m_TotalPrice);
        }

        /// <summary>
        /// Buy or sell an item once the player confirmed the quantity. 
        /// </summary>
        private void BuySellItem()
        {
            var quantity = m_QuantityPickerPanel.QuantityPicker.Quantity;

            if (quantity < 1) { return; }

            if (m_Buying) {
                m_Shop.BuyItem(m_ShopperClientInventory, m_ShopperClientCurrencyOwner, (quantity, m_SelectedItemInfo));
            } else {
                m_Shop.SellItem(m_ShopperClientInventory, m_ShopperClientCurrencyOwner, (quantity, m_SelectedItemInfo));
            }

            m_InventoryGrid.Draw();
        }
    }
}