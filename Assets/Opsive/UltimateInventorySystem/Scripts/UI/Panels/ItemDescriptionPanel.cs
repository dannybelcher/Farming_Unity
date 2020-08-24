/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.Panels
{
    using Opsive.UltimateInventorySystem.UI.VisualStructures;
    using UnityEngine;

    /// <summary>
    /// The item description panel.
    /// </summary>
    public class ItemDescriptionPanel : DisplayPanel
    {

        [Tooltip("The item description UI.")]
        [SerializeField] protected ItemDescriptionDisplayBase m_ItemDescriptionDisplay;

        public ItemDescriptionDisplayBase ItemDescriptionDisplay => m_ItemDescriptionDisplay;

        /// <summary>
        /// Set up the panel.
        /// </summary>
        public override void Setup(DisplayPanelManager manager)
        {
            base.Setup(manager);
            if (m_ItemDescriptionDisplay == null) { return; }
            m_ItemDescriptionDisplay.Initialize();
        }
    }
}