/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.Save
{
    using Opsive.UltimateInventorySystem.UI.Panels;
    using UnityEngine;

    /// <summary>
    /// The save menu panel.
    /// </summary>
    public class SaveMenu : DisplayPanel
    {

        [Tooltip("The save grid.")]
        [SerializeField] protected SaveGrid m_SaveGrid;

        public SaveGrid SaveGrid => m_SaveGrid;

        /// <summary>
        /// Open the panel.
        /// </summary>
        protected override void OpenInternal()
        {
            base.OpenInternal();

            if (!m_SaveGrid.IsInitialized) {
                m_SaveGrid.Initialize();
            }

            m_SaveGrid.SetParentPanel(this);
            m_SaveGrid.Refresh();

            m_SaveGrid.SelectButton(0);
        }
    }
}
