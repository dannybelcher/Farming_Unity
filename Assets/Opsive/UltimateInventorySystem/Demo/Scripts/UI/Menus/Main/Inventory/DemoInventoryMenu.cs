/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Demo.UI.Menus.Main.Inventory
{
    using Opsive.UltimateInventorySystem.UI;
    using UnityEngine;

    /// <summary>
    /// The demo inventory used to draw the character stats.
    /// </summary>
    public class DemoInventoryMenu : InventoryMenu
    {

        [Tooltip("The character stats UI.")]
        [SerializeField] protected CharacterStatsDisplay m_CharacterStatsDisplay;

        /// <summary>
        /// Open the menu.
        /// </summary>
        protected override void OpenInternal()
        {
            base.OpenInternal();

            m_CharacterStatsDisplay.Draw();
            m_InventoryGrid.SelectButton(0);
        }
    }
}