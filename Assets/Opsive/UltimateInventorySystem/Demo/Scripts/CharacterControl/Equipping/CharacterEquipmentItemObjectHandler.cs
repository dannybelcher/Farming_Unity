/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Demo.CharacterControl.Equiping
{
    using ItemObjectActions;
    using Opsive.UltimateInventorySystem.Equipping;

    /// <summary>
    /// The item user with a reference to the equipper.
    /// </summary>
    public class CharacterEquipmentItemObjectHandler : ItemObjectHandler
    {
        protected Equipper m_Equipper;
        protected Character m_Character;

        public Equipper Equipper => m_Equipper;
        public Character Character => m_Character;

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="equipper">The equipper.</param>
        /// <param name="character">The character.</param>
        public CharacterEquipmentItemObjectHandler(Equipper equipper, Character character) : base(character.ItemUser, character.CharacterInput)
        {
            m_Equipper = equipper;
            m_Character = character;
        }
    }
}