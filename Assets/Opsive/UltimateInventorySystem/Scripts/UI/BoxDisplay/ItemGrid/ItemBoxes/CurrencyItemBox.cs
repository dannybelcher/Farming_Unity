/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid.ItemBoxes
{
    using Opsive.UltimateInventorySystem.Core.DataStructures;
    using Opsive.UltimateInventorySystem.Exchange;
    using Opsive.UltimateInventorySystem.UI.VisualStructures;
    using UnityEngine;

    /// <summary>
    /// An item box UI component that shows currency.
    /// </summary>
    public class CurrencyItemBox : ItemBox
    {

        [Tooltip("The currency UI.")]
        [SerializeField] protected CurrencyDisplay m_CurrencyDisplay;
        [Tooltip("The currency attribute name.")]
        [SerializeField] protected string m_CurrencyAttributeName;

        public CurrencyDisplay CurrencyDisplay => m_CurrencyDisplay;

        /// <summary>
        /// Set the value.
        /// </summary>
        /// <param name="info">The item info.</param>
        public override void SetValue(ItemInfo info)
        {
            if (info.Item == null) {
                Clear();
                return;
            }

            if (info.Item.TryGetAttributeValue(m_CurrencyAttributeName,
                out CurrencyAmounts currencyAttributeValue)) {
                m_CurrencyDisplay.DrawCurrency(currencyAttributeValue);
                return;
            }

            Clear();
        }

        /// <summary>
        /// Clear the value.
        /// </summary>
        public override void Clear()
        {
            m_CurrencyDisplay.DrawEmptyCurrency();
        }
    }
}