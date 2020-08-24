/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.ItemActions
{
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>
    /// The component that is used as the Item User.
    /// </summary>
    public class ItemUser : MonoBehaviour
    {
        protected Dictionary<ItemAction, object> m_ItemActionsData;

        /// <summary>
        /// Initialize the component.
        /// </summary>
        protected virtual void Awake()
        {
            m_ItemActionsData = new Dictionary<ItemAction, object>();
        }

        /// <summary>
        /// Try getting the data for an item action.
        /// </summary>
        /// <param name="itemAction">The item action.</param>
        /// <param name="data">The stored data for that item action.</param>
        /// <returns>True if the item action data exists.</returns>
        public bool TryGetItemActionData(ItemAction itemAction, out object data)
        {
            return m_ItemActionsData.TryGetValue(itemAction, out data);
        }

        /// <summary>
        /// Set the item action data.
        /// </summary>
        /// <param name="itemAction">The item action.</param>
        /// <param name="data">The data for the item action.</param>
        public void SetItemActionData(ItemAction itemAction, object data)
        {
            m_ItemActionsData[itemAction] = data;
        }
    }
}