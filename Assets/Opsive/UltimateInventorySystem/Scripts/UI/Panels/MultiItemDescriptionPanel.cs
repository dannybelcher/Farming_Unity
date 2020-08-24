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
    /// A panel used to show multiple item description at a time.
    /// </summary>
    public class MultiItemDescriptionPanel : DisplayPanel
    {
        [Tooltip("The item description UIs.")]
        [SerializeField] protected ItemDescriptionDisplayBase[] m_ItemDescriptionUIs;

        public ItemDescriptionDisplayBase[] ItemDescriptionUIs => m_ItemDescriptionUIs;

        /// <summary>
        /// Set up the panel.
        /// </summary>
        public override void Setup(DisplayPanelManager manager)
        {
            base.Setup(manager);

            for (int i = 0; i < m_ItemDescriptionUIs.Length; i++) {
                if (m_ItemDescriptionUIs[i] == null) { continue; }
                m_ItemDescriptionUIs[i].Initialize();
            }

        }
    }
}