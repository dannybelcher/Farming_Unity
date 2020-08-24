/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Demo.UI.VisualStructures
{
    using CharacterControl.Player;
    using Opsive.UltimateInventorySystem.Core.InventoryCollections;
    using Opsive.UltimateInventorySystem.Exchange;
    using UltimateInventorySystem.UI.VisualStructures;
    using UnityEngine;
    using UnityEngine.UI;
    using Text = Opsive.UltimateInventorySystem.UI.Text;

    /// <summary>
    /// An extended version of the itemDescription that shows buy/sell price and the amount in the inventory.
    /// </summary>
    public class FullItemDescriptionDisplay : ItemDescriptionDisplay
    {
        [Tooltip("The item icon image.")]
        [SerializeField] protected Image m_ItemIcon;
        [Tooltip("The buy price currency UI.")]
        [SerializeField] protected CurrencyDisplay m_BuyPrice;
        [Tooltip("The buy price attribute name for a currencyAmounts type.")]
        [SerializeField] protected string m_BuyPriceAttributeName = "BuyPrice";
        [Tooltip("The sell price currency UI.")]
        [SerializeField] protected CurrencyDisplay m_SellPrice;
        [Tooltip("The sell attribute name for a currencyAmounts type.")]
        [SerializeField] protected string m_SellPriceAttributeName = "SellPrice";
        [Tooltip("The item amount within the inventory.")]
        [SerializeField] protected Text m_InventoryAmount;

        protected Inventory m_Inventory;
        protected CurrencyCollection m_TemporaryCollection;

        /// <summary>
        /// Set the inventory to get the item amount.
        /// </summary>
        /// <param name="inventory">The inventory.</param>
        public void SetInventory(Inventory inventory)
        {
            m_Inventory = inventory;
        }

        /// <summary>
        /// Initialize the component.
        /// </summary>
        public override void Initialize()
        {
            if (m_IsInitialized) { return; }
            base.Initialize();

            m_Inventory = GameObject.FindWithTag("Player")?.GetComponent<Inventory>();
            m_TemporaryCollection = new CurrencyCollection();
        }

        /// <summary>
        /// Update the UI.
        /// </summary>
        protected override void UpdateAttributeUIs()
        {
            base.UpdateAttributeUIs();

            if (m_ItemInfo.Item.TryGetAttributeValue("Icon", out Sprite icon)) {
                m_ItemIcon.sprite = icon;
            }

            if (m_ItemInfo.Item.TryGetAttributeValue(m_BuyPriceAttributeName, out CurrencyAmounts buyPrice)) {
                m_TemporaryCollection.SetCurrency(buyPrice);
                m_BuyPrice.DrawCurrency(m_TemporaryCollection);
            }

            if (m_ItemInfo.Item.TryGetAttributeValue(m_SellPriceAttributeName, out CurrencyAmounts sellPrice)) {
                m_TemporaryCollection.SetCurrency(sellPrice);
                m_SellPrice.DrawCurrency(m_TemporaryCollection);
            }

            Inventory inventory = m_Inventory;

            if (inventory == null) {
                inventory = m_Inventory = FindObjectOfType<PlayerCharacter>().Inventory;
                if (inventory == null) { inventory = m_ItemInfo.Inventory as Inventory; }
            }

            if (inventory == null) {
                Debug.LogWarning("The inventory for full description is null.");
                return;
            }

            var inventoryAmount = inventory.GetItemAmount(m_ItemInfo.Item.ItemDefinition, false, false);

            m_InventoryAmount.text = inventoryAmount.ToString();
        }

        /// <summary>
        /// Draw the empty description.
        /// </summary>
        protected override void DrawEmptyInternal()
        {
            base.DrawEmptyInternal();
            m_ItemIcon.sprite = null;
            m_BuyPrice.DrawEmptyCurrency();
            m_SellPrice.DrawEmptyCurrency();
            m_InventoryAmount.text = "0";
        }
    }
}