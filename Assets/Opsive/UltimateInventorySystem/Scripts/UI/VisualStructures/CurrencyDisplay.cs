/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.VisualStructures
{
    using Opsive.UltimateInventorySystem.Core;
    using Opsive.UltimateInventorySystem.Exchange;
    using Opsive.UltimateInventorySystem.Storage;
    using UnityEngine;

    /// <summary>
    /// Currency UI used to display currency amounts.
    /// </summary>
    public class CurrencyDisplay : MonoBehaviour, IDatabaseSwitcher
    {
        [Tooltip("The currency amount UIs.")]
        [SerializeField] protected CurrencyAmountDisplay[] m_CurrencyAmountUIs;

        /// <summary>
        /// Draw currency amounts.
        /// </summary>
        /// <param name="currencyCollection">A currency Collection.</param>
        public void DrawCurrency(CurrencyCollection currencyCollection)
        {
            for (int i = 0; i < m_CurrencyAmountUIs.Length; i++) {
                m_CurrencyAmountUIs[i].SetAmount(currencyCollection);
            }
        }

        /// <summary>
        /// Draw currency amounts.
        /// </summary>
        /// <param name="currencyAmounts">Amounts of currency.</param>
        public void DrawCurrency(Exchange.CurrencyAmount[] currencyAmounts)
        {
            for (int i = 0; i < m_CurrencyAmountUIs.Length; i++) {
                m_CurrencyAmountUIs[i].SetAmount(currencyAmounts);
            }
        }

        /// <summary>
        /// Draw Empty.
        /// </summary>
        public void DrawEmptyCurrency()
        {
            for (int i = 0; i < m_CurrencyAmountUIs.Length; i++) {
                m_CurrencyAmountUIs[i].SetUnKnown();
            }
        }

        /// <summary>
        /// Set the text color.
        /// </summary>
        /// <param name="color">The color to set.</param>
        public void SetTextColor(Color color)
        {
            for (int i = 0; i < m_CurrencyAmountUIs.Length; i++) {
                m_CurrencyAmountUIs[i].Text.SetColor(color);
            }
        }

        /// <summary>
        /// Get the text color of the first currency text. 
        /// </summary>
        /// <returns>The text color.</returns>
        public Color GetTextColor()
        {
            return m_CurrencyAmountUIs[0].Text.color;
        }

        /// <summary>
        /// Check if the object contained by this component are part of the database.
        /// </summary>
        /// <param name="database">The database.</param>
        /// <returns>True if all the objects in the component are part of that database.</returns>
        bool IDatabaseSwitcher.IsComponentValidForDatabase(InventorySystemDatabase database)
        {
            if (database == null) { return false; }

            for (int i = 0; i < m_CurrencyAmountUIs.Length; i++) {
                if (database.Contains(m_CurrencyAmountUIs[i].Currency)) { continue; }

                return false;
            }

            return true;
        }

        /// <summary>
        /// Replace any object that is not in the database by an equivalent object in the specified database.
        /// </summary>
        /// <param name="database">The database.</param>
        /// <returns>The objects that have been changed.</returns>
        ModifiedObjectWithDatabaseObjects IDatabaseSwitcher.ReplaceInventoryObjectsBySelectedDatabaseEquivalents(InventorySystemDatabase database)
        {
            if (database == null) { return null; }

            for (int i = 0; i < m_CurrencyAmountUIs.Length; i++) {
                if (database.Contains(m_CurrencyAmountUIs[i].Currency)) { continue; }

                m_CurrencyAmountUIs[i] = new CurrencyAmountDisplay(
                    database.FindSimilar(m_CurrencyAmountUIs[i].Currency),
                    m_CurrencyAmountUIs[i]);
            }

            return null;
        }
    }
}