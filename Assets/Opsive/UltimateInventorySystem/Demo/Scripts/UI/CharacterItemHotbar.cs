/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Demo.UI
{
    using Opsive.UltimateInventorySystem.Demo.CharacterControl.Player;
    using Opsive.UltimateInventorySystem.ItemActions;
    using Opsive.UltimateInventorySystem.UI.Hotbar;
    using Opsive.UltimateInventorySystem.Utility;
    using UnityEngine;

    /// <summary>
    /// An hot item bar used by the character.
    /// </summary>
    public class CharacterItemHotbar : ItemHotbar
    {
        [Tooltip("The character that owns the hot item bar.")]
        [SerializeField] protected CharacterControl.Character m_Character;

        /// <summary>
        /// Validate the hot bar.
        /// </summary>
        protected override void OnValidate()
        {
            if (OnValidateUtility.IsPrefab(this)) { return; }
            if (m_Character == null) { m_Character = FindObjectOfType<PlayerCharacter>(); }

            m_ItemUser = m_Character.GetComponent<ItemUser>();
            if (m_Inventory == null) { m_Inventory = m_Character?.Inventory; }
            base.OnValidate();

        }

        /// <summary>
        /// Listen to the inventory updates.
        /// </summary>
        protected override void OnEnable()
        {
            m_ItemUser = m_Character.GetComponent<ItemUser>();
            if (m_Inventory == null) { m_Inventory = m_Character?.Inventory; }
            base.OnEnable();
        }

        /// <summary>
        /// Use items with input.
        /// </summary>
        void Update()
        {
            for (int i = 0; i < m_ItemHotbarSlots.Length; i++) {
                if (!m_Character.CharacterInput.QuickItem(i)) { continue; }

                UseItem(m_ItemHotbarSlots[i].ItemInfo);
            }
        }
    }
}