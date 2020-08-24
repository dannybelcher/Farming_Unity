/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Demo.UI.Menus.Chest
{
    using Opsive.UltimateInventorySystem.Core;
    using Opsive.UltimateInventorySystem.Core.InventoryCollections;
    using Opsive.UltimateInventorySystem.Storage;
    using Opsive.UltimateInventorySystem.Utility;
    using UnityEngine;

    public class LockedChest : Chest, IDatabaseSwitcher
    {
        [Tooltip("The chest key item definition.")]
        [SerializeField] protected ItemDefinition m_ChestKey;
        [Tooltip("If true the chest key item will be removed from its inventory when the chest is unlocked.")]
        [SerializeField] protected bool m_RemoveKeyOnUnlock;
        [Tooltip("The text panel where the text below will be displayed.")]
        [SerializeField] protected TextPanel m_TextPanel;
        [Tooltip("The text that will be displayed when the interactor does not have the key.")]
        [SerializeField] protected string m_TextIfNoKey;
        [Tooltip("The text that will be displayed when the interactor does have the key.")]
        [SerializeField] protected string m_TextHasKey;
        [Tooltip("The amount of second the text will hte displayed for.")]
        [SerializeField] protected float m_TextDisplayTime;
        [Tooltip("The amount of second the text will hte displayed for.")]
        [SerializeField] protected GameObject[] m_DisableWhenUnlocked;

        protected bool m_Unlocked = false;

        protected override void OnValidate()
        {
            base.OnValidate();
            if (OnValidateUtility.IsPrefab(this)) { return; }
            if (m_TextPanel == null) { m_TextPanel = FindObjectOfType<TextPanel>(); }
        }

        /// <summary>
        /// Use the interactor to reference its inventory in the chest menu.
        /// </summary>
        /// <param name="interactor">The interactor.</param>
        public override void Open(Inventory clientInventory)
        {
            if (!m_Unlocked) {
                var chestKeyItem = clientInventory.GetItemInfo(m_ChestKey, false);
                if (chestKeyItem.HasValue) {

                    if (m_RemoveKeyOnUnlock) {
                        clientInventory.RemoveItem((1, chestKeyItem.Value));
                    }

                    m_Unlocked = true;

                    for (int i = 0; i < m_DisableWhenUnlocked.Length; i++) {
                        m_DisableWhenUnlocked[i].SetActive(false);
                    }

                    if (m_TextPanel != null) {
                        m_TextPanel.DisplayText(m_TextHasKey, m_TextDisplayTime);
                    }
                } else {
                    if (m_TextPanel != null) {
                        m_TextPanel.DisplayText(m_TextIfNoKey, m_TextDisplayTime);
                    }
                }
            }

            if (m_Unlocked) {
                base.Open(clientInventory);
            }
        }

        /// <summary>
        /// Check if the object contained by this component are part of the database.
        /// </summary>
        /// <param name="database">The database.</param>
        /// <returns>True if all the objects in the component are part of that database.</returns>
        bool IDatabaseSwitcher.IsComponentValidForDatabase(InventorySystemDatabase database)
        {
            if (database == null) { return false; }

            return database.Contains(m_ChestKey);
        }

        /// <summary>
        /// Replace any object that is not in the database by an equivalent object in the specified database.
        /// </summary>
        /// <param name="database">The database.</param>
        /// <returns>The objects that have been changed.</returns>
        ModifiedObjectWithDatabaseObjects IDatabaseSwitcher.ReplaceInventoryObjectsBySelectedDatabaseEquivalents(InventorySystemDatabase database)
        {
            if (database == null) { return null; }

            m_ChestKey = database.FindSimilar(m_ChestKey);

            return null;
        }
    }
}