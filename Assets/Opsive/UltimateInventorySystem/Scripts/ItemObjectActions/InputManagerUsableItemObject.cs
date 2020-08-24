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
    public class InputManagerUsableItemObject : ItemObject, IUsableItemObject
    {
        /// <summary>
        /// Struct with the item object use action data.
        /// </summary>
        [Serializable]
        public struct UseAction : IItemObjectUseAction
        {
            [Tooltip("The ItemObjectAction for this use action.")]
            [SerializeField] private ItemObjectAction m_ItemObjectAction;
            [Tooltip("The button input that triggers the action.")]
            [SerializeField] private KeyStringInput m_KeyStringInput;

            /// <summary>
            /// Constructor.
            /// </summary>
            /// <param name="itemObjectAction">The item object action.</param>
            /// <param name="buttonInput">The button input.</param>
            /// <param name="keyCodeInput">The key code input.</param>
            public UseAction(ItemObjectAction itemObjectAction, KeyStringInput keyStringInput)
            {
                m_ItemObjectAction = itemObjectAction;
                m_KeyStringInput = keyStringInput;
            }

            public bool UseInput => m_KeyStringInput.GetInput();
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