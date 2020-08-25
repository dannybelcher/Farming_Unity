/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Demo.CharacterControl
{
    using Opsive.UltimateInventorySystem.ItemObjectActions;
    using System;
    using UnityEngine;

    /// <summary>
    /// Hot bar input.
    /// </summary>
    [Serializable]
    public struct HotbarInput
    {
        public int HotbarIndex;
        public KeyStringInput KeyStringInputCode;

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="hotbarIndex">The hot bar slot index affected by this input.</param>
        /// <param name="keyStringInput">The input that use the item in the hotbar.</param>
        public HotbarInput(int hotbarIndex, KeyStringInput keyStringInput)
        {
            HotbarIndex = hotbarIndex;
            KeyStringInputCode = keyStringInput;
        }
    }

    /// <summary>
    /// The character Input.
    /// </summary>
    public class CharacterInput : MonoBehaviour, ICharacterInput
    {
        [SerializeField] protected string m_HorizontalInput = "Horizontal";
        [SerializeField] protected string m_VerticalInput = "Vertical";
        [SerializeField] protected KeyStringInput m_InteractInput = new KeyStringInput("Fire3", KeyCode.E, InputType.Down);
        [SerializeField]
        protected KeyStringInput[] m_ItemObjectActionInput =
            new KeyStringInput[] { new KeyStringInput("Fire1", KeyCode.None, InputType.Down) };
        [SerializeField]
        protected HotbarInput[] m_QuickItemInput =
            new HotbarInput[]
            {
                new HotbarInput(0,new KeyStringInput(null,KeyCode.JoystickButton1,InputType.Down)),
                new HotbarInput(1,new KeyStringInput(null,KeyCode.JoystickButton4,InputType.Down)),
                new HotbarInput(2,new KeyStringInput(null,KeyCode.JoystickButton5,InputType.Down)),
                new HotbarInput(3,new KeyStringInput(null,KeyCode.JoystickButton6,InputType.Down)),
                new HotbarInput(0,new KeyStringInput(null,KeyCode.Alpha1,InputType.Down)),
                new HotbarInput(1,new KeyStringInput(null,KeyCode.Alpha2,InputType.Down)),
                new HotbarInput(2,new KeyStringInput(null,KeyCode.Alpha3,InputType.Down)),
                new HotbarInput(3,new KeyStringInput(null,KeyCode.Alpha4,InputType.Down)),
                new HotbarInput(4,new KeyStringInput(null,KeyCode.Alpha5,InputType.Down)),
                new HotbarInput(5,new KeyStringInput(null,KeyCode.Alpha6,InputType.Down)),
                new HotbarInput(6,new KeyStringInput(null,KeyCode.Alpha7,InputType.Down)),
                new HotbarInput(7,new KeyStringInput(null,KeyCode.Alpha8,InputType.Down)),
                new HotbarInput(8,new KeyStringInput(null,KeyCode.Alpha9,InputType.Down)),
            };

        /// <summary>
        /// Do nothing.
        /// </summary>
        public void Tick()
        {
            //Do nothing.
        }

        public float Horizontal => Input.GetAxis(m_HorizontalInput);
        public float Vertical => Input.GetAxis(m_VerticalInput);
        public bool Interact => m_InteractInput.GetInput();

        /// <summary>
        /// The input for the quick item at the index provided.
        /// </summary>
        /// <param name="index">The item index.</param>
        /// <returns>True if the input is valid.</returns>
        public bool QuickItem(int index)
        {
            for (int i = 0; i < m_QuickItemInput.Length; i++) {
                if (m_QuickItemInput[i].HotbarIndex == index) {
                    if (m_QuickItemInput[i].KeyStringInputCode.GetInput()) {
                        return true; }
                }
            }
            return false;
        }

        /// <summary>
        /// The input to use an item action.
        /// </summary>
        /// <param name="usableItemObject">The usable ItemObject.</param>
        /// <param name="actionIndex">The action index.</param>
        /// <returns>True if the input is valid.</returns>
        public bool UseItemObjectInput(IUsableItemObject usableItemObject, int actionIndex)
        {
            if (usableItemObject == null || usableItemObject.ItemObject == null) { return false; }

            if (usableItemObject.ItemObject.Item == null) { return false; }

            if (actionIndex < 0 || actionIndex >= m_ItemObjectActionInput.Length) { return false; }

            return m_ItemObjectActionInput[actionIndex].GetInput();
        }
    }
}