/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Demo.UI.ItemUI
{
    using Opsive.UltimateInventorySystem.Core.DataStructures;
    using Opsive.UltimateInventorySystem.Demo.UI.Menus.Upgrade;
    using Opsive.UltimateInventorySystem.UI.VisualStructures;
    using UnityEngine;

    /// <summary>
    /// Upgradable item description.
    /// </summary>
    public class UpgradableItemDescription : ItemDescriptionDisplay
    {
        [Tooltip("The item upgrade panel.")]
        [SerializeField] protected ItemUpgradePanel m_ItemUpgradePanel;
        [Tooltip("The item upgrades description UI.")]
        [SerializeField] protected ItemDescriptionDisplayBase[] m_UpgradesDescription;

        /// <summary>
        /// Draw an empty description.
        /// </summary>
        protected override void DrawEmptyInternal()
        {
            base.DrawEmptyInternal();
            for (int i = 0; i < m_UpgradesDescription.Length; i++) {
                m_UpgradesDescription[i].Hide(true);
            }
        }

        /// <summary>
        /// Draw the item description.
        /// </summary>
        protected override void DrawInternal()
        {
            base.DrawInternal();

            for (int i = 0; i < m_UpgradesDescription.Length; i++) {
                if (i < m_ItemUpgradePanel.Slots.Count) {
                    var upgradeItemAmount = m_ItemUpgradePanel.Slots[i];
                    m_UpgradesDescription[i].Hide(upgradeItemAmount.Item == null);
                    m_UpgradesDescription[i].SetItem((ItemInfo)upgradeItemAmount);
                    m_UpgradesDescription[i].Draw();
                    continue;
                }
                m_UpgradesDescription[i].Hide(true);
            }
        }
    }
}
