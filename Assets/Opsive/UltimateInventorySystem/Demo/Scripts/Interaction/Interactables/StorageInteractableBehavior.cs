/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Demo.Interaction.Interactables
{
    using Opsive.UltimateInventorySystem.Core.InventoryCollections;
    using Opsive.UltimateInventorySystem.Demo.UI.Menus.Storage;
    using Opsive.UltimateInventorySystem.Interactions;
    using UnityEngine;

    /// <summary>
    /// Storage interactable behavior.
    /// </summary>
    [RequireComponent(typeof(Interactable))]
    public class StorageInteractableBehavior : MenuInteractableBehavior
    {
        [Tooltip("The storage menu.")]
        [SerializeField] protected StorageMenu m_StorageMenu;
        [Tooltip("The storage inventory.")]
        [SerializeField] protected Inventory m_Inventory;

        /// <summary>
        /// Open the menu on interaction.
        /// </summary>
        /// <param name="interactor">The interactor.</param>
        protected override void OnInteractInternal(IInteractor interactor)
        {
            if (!(interactor is IInteractorWithInventory interactorWithInventory)) { return; }

            m_StorageMenu.SetClientInventory(interactorWithInventory.Inventory);
            m_StorageMenu.SetStorageInventory(m_Inventory);
            m_PanelManager.OpenMenu(m_StorageMenu);
        }
    }
}