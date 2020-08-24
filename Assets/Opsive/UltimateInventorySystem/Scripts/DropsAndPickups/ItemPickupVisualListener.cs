/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.DropsAndPickups
{
    using Opsive.Shared.Game;
    using Opsive.UltimateInventorySystem.Core;
    using Opsive.UltimateInventorySystem.Interactions;
    using UnityEngine;

    /// <summary>
    /// The Item pickup visual listener will swap out the ItemPickup mesh gameObject by one specified on the item.
    /// </summary>
    [RequireComponent(typeof(Interactable))]
    [RequireComponent(typeof(ItemPickup))]
    public class ItemPickupVisualListener : MonoBehaviour
    {
        [Tooltip("The attribute name for the items visual prefab.")]
        [SerializeField] private string m_PrefabAttributeName;
        [Tooltip("The parent that will hold the item object once spawned.")]
        [SerializeField] protected Transform m_ItemObjectParent;
        [Tooltip("Default visual prefab.")]
        [SerializeField] protected GameObject m_DefaultVisualPrefab;

        protected ItemPickup m_ItemPickup;

        /// <summary>
        /// Initialize in awake.
        /// </summary>
        protected void Awake()
        {
            if (string.IsNullOrEmpty(m_PrefabAttributeName)) { m_PrefabAttributeName = "PickupPrefab"; }

            m_ItemPickup = GetComponent<ItemPickup>();
            m_ItemPickup.OnStateChange += UpdateState;
        }

        /// <summary>
        /// The item pickup item object has changed.
        /// </summary>
        protected void UpdateState()
        {
            if (m_ItemPickup.ItemObject == null || !m_ItemPickup.Interactable.IsInteractable) {
                RemoveVisualInternal();
                return;
            }

            SetVisualInternal(m_ItemPickup.ItemObject.Item);
        }

        /// <summary>
        /// Remove the game object that holds the item object visuals
        /// </summary>
        protected virtual void RemoveVisualInternal()
        {
            if (m_ItemObjectParent.childCount == 0) { return; }

            var child = m_ItemObjectParent.GetChild(m_ItemObjectParent.childCount - 1);
            if (child != null) {
                if (ObjectPool.IsPooledObject(child.gameObject)) {
                    ObjectPool.Destroy(child.gameObject);
                } else {
                    Destroy(child.gameObject);
                }

            }
        }

        /// <summary>
        /// Set the item pickup visual from the item attribute.
        /// </summary>
        /// <param name="item">The item.</param>
        protected virtual void SetVisualInternal(Item item)
        {
            RemoveVisualInternal();

            if (item == null) { return; }

            if (item.ItemDefinition == null) { return; }

            if (!item.TryGetAttributeValue<GameObject>(m_PrefabAttributeName, out var prefab)) {
                prefab = m_DefaultVisualPrefab;
            }

            if (prefab == null) {
                Debug.LogError($"The Prefab attribute value is null, please assign a default value or " +
                               $"in the attribute, make sure the item {item} has a non-null value " +
                               $"for attribute: {m_PrefabAttributeName}.");
                return;
            }

            var instance = ObjectPool.Instantiate(prefab, m_ItemObjectParent);
        }
    }
}