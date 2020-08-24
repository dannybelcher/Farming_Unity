/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid
{
    using Opsive.UltimateInventorySystem.Core.DataStructures;
    using Opsive.UltimateInventorySystem.ItemActions;
    using Opsive.UltimateInventorySystem.UI.Panels;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>
    /// The item action panel.
    /// </summary>
    public class ItemActionPanel : ActionPanel<ItemAction>
    {
        [SerializeField] protected GameObject m_ItemUserObject;

        protected List<ItemAction> m_ItemActionsForItem;
        protected ItemUser m_ItemUser;

        /// <summary>
        /// Set up the panel.
        /// </summary>
        /// <param name="manager">The panel manager.</param>
        public override void Setup(DisplayPanelManager manager)
        {
            base.Setup(manager);
            if (m_ItemUserObject != null) {
                m_ItemUser = m_ItemUserObject.GetComponent<ItemUser>();
            }

        }

        /// <summary>
        /// Set the itemUser.
        /// </summary>
        /// <param name="itemUser">The item user.</param>
        public void SetItemUser(ItemUser itemUser)
        {
            m_ItemUser = itemUser;
        }

        /// <summary>
        /// Assign a list of item actions.
        /// </summary>
        /// <param name="itemActionsForItem">The item actions.</param>
        /// <param name="itemInfo">The item.</param>
        /// <param name="itemUser">The item user.</param>
        public void AssignActions(IList<ItemAction> itemActionsForItem, ItemInfo itemInfo, ItemUser itemUser)
        {
            if (itemActionsForItem == null) { return; }
            if (m_ItemActionsForItem == null) { m_ItemActionsForItem = new List<ItemAction>(); }

            m_ItemActionsForItem.Clear();
            m_ItemActionsForItem.AddRange(itemActionsForItem);

            for (int i = 0; i < m_ItemActionsForItem.Count; i++) {
                m_ItemActionsForItem[i].Setup(itemInfo, itemUser);
            }
            AssignActions(m_ItemActionsForItem);
        }

        /// <summary>
        /// Assign a range of the item actions.
        /// </summary>
        /// <param name="itemActionsForItem">The item actions.</param>
        /// <param name="startIndex">The start index.</param>
        /// <param name="endIndex">The end index.</param>
        /// <param name="itemInfo">The item.</param>
        /// <param name="itemUser">The item user.</param>
        public void AssignActions(IList<ItemAction> itemActionsForItem, int startIndex, int endIndex, ItemInfo itemInfo, ItemUser itemUser)
        {
            if (itemActionsForItem == null) { return; }
            if (m_ItemActionsForItem == null) { m_ItemActionsForItem = new List<ItemAction>(); }

            m_ItemActionsForItem.Clear();
            for (int i = startIndex; i < endIndex; i++) {
                m_ItemActionsForItem.Add(itemActionsForItem[i]);
                m_ItemActionsForItem[i].Setup(itemInfo, itemUser);
            }

            AssignActions(m_ItemActionsForItem);
        }

    }
}