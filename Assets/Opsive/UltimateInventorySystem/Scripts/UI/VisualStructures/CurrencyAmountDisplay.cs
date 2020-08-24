/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.VisualStructures
{
    using Opsive.UltimateInventorySystem.Exchange;
    using System;
    using UnityEngine;

    /// <summary>
    /// The currency UI.
    /// </summary>
    [Serializable]
    public class CurrencyAmountDisplay : ImageAndText
    {
        [Tooltip("Hide the component is the currency amount is zero.")]
        [SerializeField] protected bool m_HideIfZero;
        [Tooltip("The currency to display.")]
        [SerializeField] protected Currency m_Currency;

        public Currency Currency => m_Currency;

        /// <summary>
        /// Default constructor
        /// </summary>
        public CurrencyAmountDisplay()
        {
        }

        /// <summary>
        /// Constructor to change currency.
        /// </summary>
        /// <param name="currency">The currency.</param>
        /// <param name="other">The other object.</param>
        public CurrencyAmountDisplay(Currency currency, CurrencyAmountDisplay other = null)
        {
            m_HideIfZero = other?.m_HideIfZero ?? false;
            m_Currency = currency;
            m_Image = other?.Image;
            m_Text = other?.Text ?? new Text();
        }

        /// <summary>
        /// Set the amount of currency to display.
        /// </summary>
        /// <param name="currencyCollection">A currency collection.</param>
        public void SetAmount(CurrencyCollection currencyCollection)
        {
            SetAmount(currencyCollection.GetAmountOf(m_Currency));
        }

        /// <summary>
        /// Set the amount of currency to display.
        /// </summary>
        /// <param name="currencyAmounts">A currency amounts to display.</param>
        public void SetAmount(Exchange.CurrencyAmount[] currencyAmounts)
        {
            if (currencyAmounts == null) {
                SetAmount(0);
                return;
            }

            for (int i = 0; i < currencyAmounts.Length; i++) {
                if (currencyAmounts[i].Currency != m_Currency) { continue; }
                SetAmount(currencyAmounts[i].Amount);
                return;
            }

            SetAmount(0);
        }

        /// <summary>
        /// Set an amount to display.
        /// </summary>
        /// <param name="amount">The amount to display.</param>
        protected virtual void SetAmount(int amount)
        {
            if (m_HideIfZero) {
                m_Image.gameObject.SetActive(amount != 0);
                m_Text.gameObject.SetActive(amount != 0);
            }

            SetIconAndText(m_Currency?.Icon, amount.ToString());
        }

        /// <summary>
        /// Set an unknown amount of currency.
        /// </summary>
        public void SetUnKnown()
        {
            SetIconAndText(m_Currency?.Icon, "???");
        }
    }
}