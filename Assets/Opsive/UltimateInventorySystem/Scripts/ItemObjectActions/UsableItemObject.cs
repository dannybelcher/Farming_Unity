/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.ItemObjectActions
{
    using Opsive.UltimateInventorySystem.Core;
    using System;
    using UnityEngine;

    /// <summary>
    /// A usable Item object.
    /// </summary>
    public class UsableItemObject : ItemObject, IUsableItemObject
    {
        /// <summary>
        /// Struct with the item object use action data.
        /// </summary>
        [Serializable]
        public struct UseAction : IItemObjectUseAction
        {
            [Tooltip("The ItemObjectAction for this use action.")]
            [SerializeField] private ItemObjectAction m_ItemObjectAction;

            /// <summary>
            /// Constructor.
            /// </summary>
            /// <param name="itemObjectAction">The item object action.</param>
            public UseAction(ItemObjectAction itemObjectAction)
            {
                m_ItemObjectAction = itemObjectAction;
            }

            public bool UseInput => false;
            public ItemObjectAction TargetAction => m_ItemObjectAction;
        }

        [Tooltip("The actions for the usable item object.")]
        [SerializeField] protected UseAction[] m_Actions = new UseAction[0];

        protected IItemObjectUseAction[] m_IActions;

        /// <summary>
        /// Populate the Item Object Use Actions.
        /// </summary>
        protected override void Awake()
        {
            base.Awake();
            m_IActions = new IItemObjectUseAction[m_Actions.Length];
            for (int i = 0; i < m_Actions.Length; i++) { m_IActions[i] = m_Actions[i]; }
        }

        public IItemObjectUseAction[] Actions => m_IActions;
        public ItemObject ItemObject => this;
    }
}