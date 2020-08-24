/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Demo.UI.Menus.Welcome
{
    using Opsive.UltimateInventorySystem.UI;
    using UnityEngine;

    /// <summary>
    /// The Welcome menu is used in the demo to display a little message explaining the demo scene. 
    /// </summary>
    public class WelcomeMenu : DisplayMenuPanel
    {
        [SerializeField] protected bool m_OpenOnStart;

        /// <summary>
        /// Open the menu on start.
        /// </summary>
        private void Start()
        {
            if (m_OpenOnStart) {
                m_Manager.OpenMenu(this);
            }
        }
    }
}
