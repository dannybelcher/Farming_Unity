/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.Hotbar
{
    using Opsive.UltimateInventorySystem.Core;
    using Opsive.UltimateInventorySystem.Core.DataStructures;
    using Opsive.UltimateInventorySystem.Core.InventoryCollections;
    using Opsive.UltimateInventorySystem.ItemActions;
    using Opsive.UltimateInventorySystem.UI.DataContainers;
    using Opsive.UltimateInventorySystem.Utility;
    using UnityEngine;
    using UnityEngine.Serialization;
    using EventHandler = Opsive.Shared.Events.EventHandler;

    /// <summary>
    /// The hot item bar component allows you to use an item action for an item that was added to the hot bar.
    /// </summary>
    public class ItemHotbar : MonoBehaviour
    {
        [Tooltip("The inventory.")]
        [SerializeField] protected Inventory m_Inventory;

        [Tooltip("The item User (if null the inventory item user will be used).")]
        [SerializeField] protected ItemUser m_ItemUser;

        [FormerlySerializedAs("m_HotItemSlotUIs")]
        [Tooltip("The item bar slots.")]
        [SerializeField] protected HotbarItemSlotBox[] m_ItemHotbarSlots;

        [FormerlySerializedAs("m_HotItemActions")]
        [Tooltip("The item actions that the hot bar can use.")]
        [SerializeField] internal CategoryItemActionSet m_HotItemActionSet;

        protected ItemAction[] m_ItemActions;


        public int SlotCount => m_ItemHotbarSlots.Length;
        public Inventory Inventory => m_Inventory;
        public ItemUser ItemUser {
            get => m_ItemUser;
            set => m_ItemUser = value;
        }

        /// <summary>
        /// Listen to the inventory updates.
        /// </summary>
        protected virtual void OnEnable()
        {
            if (m_Inventory == null) {
                Debug.Log("Error: An Inventory component is required by the Hotbar.");
                return;
            }

            if (m_ItemUser == null) {
                m_ItemUser = m_Inventory.ItemUser;
            }

            EventHandler.RegisterEvent(m_Inventory, EventNames.c_Inventory_OnUpdate, OnInventoryChange);
            OnInventoryChange();
        }

        /// <summary>
        /// Validate the Quick item slots.
        /// </summary>
        protected virtual void OnValidate()
        {
            if (OnValidateUtility.IsPrefab(this)) { return; }

            if (m_Inventory == null) { m_Inventory = GameObject.FindGameObjectWithTag("Player")?.GetComponent<Inventory>(); }

            m_ItemHotbarSlots = GetComponentsInChildren<HotbarItemSlotBox>();

            for (int i = 0; i < m_ItemHotbarSlots.Length; i++) {
                m_ItemHotbarSlots[i].AssignIndex(i);
            }
        }

        /// <summary>
        /// Set up the item hot bar slots
        /// </summary>
        private void Awake()
        {
            for (int i = 0; i < m_ItemHotbarSlots.Length; i++) {
                m_ItemHotbarSlots[i].Setup(this, i);
            }
        }

        /// <summary>
        /// Assign an item to a slot.
        /// </summary>
        /// <param name="itemInfo">The item.</param>
        /// <param name="slot">The item slot.</param>
        public virtual void AssignItemToSlot(ItemInfo itemInfo, int slot)
        {
            m_ItemHotbarSlots[slot].SetItemInfo(itemInfo);
        }

        /// <summary>
        /// Update the hot bar when the inventory changes.
        /// </summary>
        protected void OnInventoryChange()
        {
            for (int i = 0; i < m_ItemHotbarSlots.Length; i++) {
                var itemInfo = m_ItemHotbarSlots[i].ItemInfo;

                if (itemInfo.Item == null) { continue; }

                var amount = itemInfo.ItemCollection?.GetItemAmount(itemInfo.Item) ?? 0;

                ItemInfo newItemInfo;
                if (amount == 0) {
                    var result = itemInfo.Inventory?.GetItemInfo(itemInfo.Item);

                    if (result.HasValue) { newItemInfo = result.Value; } else {
                        newItemInfo = (0, itemInfo);
                    }
                } else { newItemInfo = (itemInfo.Item, amount, itemInfo.ItemCollection); }

                m_ItemHotbarSlots[i].SetItemInfo(newItemInfo);
            }
        }

        /// <summary>
        /// Use an item from the hot bar.
        /// </summary>
        /// <param name="itemSlotIndex">The item slot index of the item to use.</param>
        /// <param name="itemUser">The item user.</param>
        public virtual void UseItem(int itemSlotIndex)
        {
            if (itemSlotIndex < 0 && itemSlotIndex >= m_ItemHotbarSlots.Length) { return; }

            UseItem(m_ItemHotbarSlots[itemSlotIndex].ItemInfo);
        }

        /// <summary>
        /// Use an item from the hot bar.
        /// </summary>
        /// <param name="itemInfo">The item Info.</param>
        /// <param name="itemUser">The item user.</param>
        public virtual void UseItem(ItemInfo itemInfo)
        {
            if (itemInfo.Item == null || itemInfo.Amount <= 0) { return; }

            var itemActionsCount = m_HotItemActionSet.GetItemActionsForItem(itemInfo.Item, ref m_ItemActions);

            for (int i = 0; i < itemActionsCount; i++) {
                m_ItemActions[i].Initialize(false);
                m_ItemActions[i].InvokeAction(itemInfo, m_ItemUser);
            }
        }

        /// <summary>
        /// Stop listening. 
        /// </summary>
        protected virtual void OnDisable()
        {
            EventHandler.UnregisterEvent(m_Inventory, EventNames.c_Inventory_OnUpdate, OnInventoryChange);
        }

        /// <summary>
        /// Reset the items in the hot bar when destroyed (Use for domain reload disabled)
        /// </summary>
        private void OnDestroy()
        {
            for (int i = 0; i < m_ItemHotbarSlots.Length; i++) {
                m_ItemHotbarSlots[i].SetItemInfo(new ItemInfo());
            }
        }
    }
}
