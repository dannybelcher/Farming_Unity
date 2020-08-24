/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Demo.UI.Menus.Shop
{
    using Opsive.UltimateInventorySystem.Core.InventoryCollections;
    using Opsive.UltimateInventorySystem.Exchange.Shops;
    using Opsive.UltimateInventorySystem.UI;
    using UltimateInventorySystem.UI.Panels;
    using UnityEngine;
    using UnityEngine.UI;
    using Text = Opsive.UltimateInventorySystem.UI.Text;

    /// <summary>
    /// Shop menu, used to display and interact with a shop component
    /// </summary>
    public class ShopMenu : DisplayMenuPanel
    {
        [Tooltip("The buy modifier text.")]
        [SerializeField] protected Text m_BuyModifierText;
        [Tooltip("The sell modifier text.")]
        [SerializeField] protected Text m_SellModifierText;
        [Tooltip("The menu title text.")]
        [SerializeField] protected Text m_MenuTitle;
        [Tooltip("The shop panel.")]
        [SerializeField] protected ShopPanel m_ShopPanel;
        [Tooltip("The buy button.")]
        [SerializeField] protected Button m_BuyButton;
        [Tooltip("The sell button.")]
        [SerializeField] protected Button m_SellButton;
        [Tooltip("The close menu button.")]
        [SerializeField] protected Button m_CloseButton;

        protected ShopBase m_Shop;

        /// <summary>
        /// Set up the panel.
        /// </summary>
        public override void Setup(DisplayPanelManager manager)
        {
            if (m_IsSetup) { return; }
            base.Setup(manager);

            m_BuyButton.onClick.RemoveAllListeners();
            m_BuyButton.onClick.AddListener(OpenBuy);

            m_SellButton.onClick.RemoveAllListeners();
            m_SellButton.onClick.AddListener(OpenSell);

            m_CloseButton.onClick.RemoveAllListeners();
            m_CloseButton.onClick.AddListener(() => Close(true));
        }

        /// <summary>
        /// Set the shop.
        /// </summary>
        /// <param name="shop">The shop.</param>
        public virtual void SetShop(ShopBase shop)
        {
            if (shop == null) { return; }
            if (m_Shop == shop) { return; }

            m_Shop = shop;
            m_ShopPanel.SetShop(m_Shop);

            SetModifierUIs();
        }

        /// <summary>
        /// Set the client inventory.
        /// </summary>
        /// <param name="inventory">The inventory.</param>
        public override void SetClientInventory(Inventory inventory)
        {
            base.SetClientInventory(inventory);
            m_ShopPanel.SetShopperClientInventory(m_ClientInventory);
            SetModifierUIs();
        }

        /// <summary>
        /// Display the modifier values
        /// </summary>
        private void SetModifierUIs()
        {
            if (m_Shop == null || m_ClientInventory == null) {
                return;
            }

            var buyModifier = m_Shop.GetBuyModifierForBuyer(m_ClientInventory);
            var sellModifier = m_Shop.GetSellModifierForSeller(m_ClientInventory);

            var buyPecDiff = Mathf.RoundToInt((buyModifier - 1) * 100);
            var sellPecDiff = Mathf.RoundToInt((sellModifier - 1) * 100);

            var buySign = buyPecDiff <= 0 ? "" : "+";
            var sellSign = sellPecDiff <= 0 ? "" : "+";

            m_BuyModifierText.text = $"Buy Modifer: {buySign}{buyPecDiff}%";
            m_SellModifierText.text = $"Sell Modifer: {sellSign}{sellPecDiff}%";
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

            OpenBuy();
        }

        /// <summary>
        /// Open the buy sub menu.
        /// </summary>
        private void OpenBuy()
        {
            m_MenuTitle.text = "Shop - Buy";
            m_ShopPanel.Open(this, m_BuyButton);
            m_ShopPanel.OpenBuy();
        }

        /// <summary>
        /// Open the sell sub menu.
        /// </summary>
        private void OpenSell()
        {
            m_MenuTitle.text = "Shop - Sell";
            m_ShopPanel.Open(this, m_SellButton);
            m_ShopPanel.OpenSell();
        }
    }
}
