/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Demo.Interaction.Interactables
{
    using Opsive.UltimateInventorySystem.Interactions;
    using Opsive.UltimateInventorySystem.UI.Panels;
    using Opsive.UltimateInventorySystem.Utility;
    using UnityEngine;

    /// <summary>
    /// Base class of interactables that open menus.
    /// </summary>
    public abstract class MenuInteractableBehavior : InteractableBehavior
    {
        [Tooltip("The panel manager.")]
        [SerializeField] protected DisplayPanelManager m_PanelManager;

        /// <summary>
        /// Validate the menu manager.
        /// </summary>
        protected virtual void OnValidate()
        {
            if (OnValidateUtility.IsPrefab(this)) { return; }
            if (m_PanelManager == null) {
                m_PanelManager = FindObjectOfType<DisplayPanelManager>();
            }
        }
    }
}