/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Demo.Interaction.Interactables
{
    using Opsive.UltimateInventorySystem.Interactions;
    using Opsive.UltimateInventorySystem.UI;
    using UnityEngine;

    /// <summary>
    /// Open a menu when interacting with the component.
    /// </summary>
    [RequireComponent(typeof(Interactable))]
    public class OpenMenuInteractableBehavior : MenuInteractableBehavior
    {
        [Tooltip("The menu panel to open when interacted with.")]
        [SerializeField] protected DisplayMenuPanel m_MenuPanel;

        /// <summary>
        /// Open a menu on interact.
        /// </summary>
        protected override void OnInteractInternal(IInteractor interactor)
        {
            if (!(interactor is IInteractorWithInventory interactorWithInventory)) { return; }

            if (m_MenuPanel == null) {
                Debug.LogWarning("Menu Panel is Missing");
                return;
            }

            m_MenuPanel.SetClientInventory(interactorWithInventory.Inventory);
            m_PanelManager.OpenMenu(m_MenuPanel);
        }
    }
}