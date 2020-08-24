/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Demo.Interaction.Interactables
{
    using Exchange.Shops;
    using Opsive.UltimateInventorySystem.Demo.UI.Menus.Shop;
    using Opsive.UltimateInventorySystem.Interactions;
    using UnityEngine;

    /// <summary>
    /// Shop interactable behavior.
    /// </summary>
    [RequireComponent(typeof(Interactable))]
    public class ShopInteractableBehavior : MenuInteractableBehavior
    {
        [Tooltip("The shop menu.")]
        [SerializeField] protected ShopMenu m_ShopMenu;
        [Tooltip("The shop.")]
        [SerializeField] protected ShopBase m_Shop;

        /// <summary>
        /// Open the menu on interaction.
        /// </summary>
        /// <param name="interactor">The interactor.</param>
        protected override void OnInteractInternal(IInteractor interactor)
        {
            if (!(interactor is IInteractorWithInventory interactorWithInventory)) { return; }

            m_ShopMenu.SetClientInventory(interactorWithInventory.Inventory);
            m_ShopMenu.SetShop(m_Shop);
            m_PanelManager.OpenMenu(m_ShopMenu);
        }
    }
}