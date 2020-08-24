/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.Hotbar
{
    using UnityEngine;

    /// <summary>
    /// The owner of an item hot bar. It should be placed as a neighbour of your IItemUser.
    /// </summary>
    public class ItemHotbarOwner : MonoBehaviour, IItemHotbarOwner
    {
        [Tooltip("The item hot bar.")]
        [SerializeField] protected ItemHotbar m_ItemHotbar;

        public ItemHotbar ItemHotbar {
            get => m_ItemHotbar;
            set => m_ItemHotbar = value;
        }

        /// <summary>
        /// Find any item hotbar if it is null.
        /// </summary>
        protected virtual void Start()
        {
            if (m_ItemHotbar == null) { m_ItemHotbar = FindObjectOfType<ItemHotbar>(); }
        }
    }
}