/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Demo.CharacterControl.Equiping
{
    using ItemObjectActions;
    using UnityEngine;

    /// <summary>
    /// The character equipper component, used to equip items and animate the character when using items.
    /// </summary>
    [RequireComponent(typeof(Character))]
    public class CharacterEquipper : VisualCharacterEquipper
    {
        protected IItemObjectHandler m_ItemObjectHandler;
        protected Character m_Character;

        public Character Character => m_Character;
        public IItemObjectHandler ItemObjectHandler => m_ItemObjectHandler;

        /// <summary>
        /// Initialize the component.
        /// </summary>
        protected override void Awake()
        {
            m_Character = GetComponent<Character>();
            base.Awake();
        }

        /// <summary>
        /// Create the Item User.
        /// </summary>
        protected override void Start()
        {
            base.Start();
            m_ItemObjectHandler = new CharacterEquipmentItemObjectHandler(this, m_Character);
        }

        /// <summary>
        /// Initialize the animator.
        /// </summary>
        protected override void InitializeCharacterAnimator()
        {
            m_CharacterAnimator = m_Character.CharacterAnimator;
        }

        /// <summary>
        /// Tick the usable items.
        /// </summary>
        protected virtual void Update()
        {
            if (Time.timeScale == 0) { return; }

            for (int i = 0; i < m_Slots.Length; i++) {

                var usableItemObject = m_Slots[i].ItemObject as IUsableItemObject;

                m_ItemObjectHandler.TickUse(usableItemObject);
            }
        }
    }
}