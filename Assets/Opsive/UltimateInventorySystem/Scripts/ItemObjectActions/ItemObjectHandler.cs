/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.ItemObjectActions
{
    using Opsive.UltimateInventorySystem.ItemActions;
    using UnityEngine;

    /// <summary>
    /// Item Object User allows the item user to use item objects.
    /// </summary>
    public class ItemObjectHandler : IItemObjectHandler
    {
        protected ItemUser m_ItemUser;
        protected IUsableItemObjectInput m_UsableItemObjectInput;

        public ItemUser ItemUser => m_ItemUser;

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="itemUser">The item user.</param>
        /// <param name="usableItemObjectInput">A usable Item Object Input.</param>
        public ItemObjectHandler(ItemUser itemUser, IUsableItemObjectInput usableItemObjectInput)
        {
            m_ItemUser = itemUser;
            m_UsableItemObjectInput = usableItemObjectInput;
        }

        /// <summary>
        /// TickUse needs to run every frame, it uses an item object if the corresponding input was pressed.
        /// </summary>
        /// <param name="usableItemObject">The usable item object.</param>
        public virtual void TickUse(IUsableItemObject usableItemObject)
        {
            if (usableItemObject == null || usableItemObject.Actions == null) { return; }

            for (var i = 0; i < usableItemObject.Actions.Length; i++) {
                var useAction = usableItemObject.Actions[i];

                if (useAction?.TargetAction == null) {
                    Debug.LogWarning($"An action component is null for {usableItemObject}.");
                    continue;
                }

                if (useAction.TargetAction.CanUse &&
                    (useAction.UseInput || (m_UsableItemObjectInput?.UseItemObjectInput(usableItemObject, i) ?? false))) {
                    useAction.TargetAction.Use(usableItemObject.ItemObject, this);
                }
            }
        }

        /// <summary>
        /// Use an item directly without using input.
        /// </summary>
        /// <param name="usableItemObject">The usable item object to use.</param>
        /// <param name="itemActionIndex">The item action index to use.</param>
        public virtual void UseItem(IUsableItemObject usableItemObject, int itemActionIndex)
        {
            if (usableItemObject == null || usableItemObject.Actions == null) { return; }
            if (itemActionIndex < 0 || itemActionIndex >= usableItemObject.Actions.Length) { return; }

            var useAction = usableItemObject.Actions[itemActionIndex];

            if (useAction?.TargetAction == null) {
                Debug.LogWarning($"An action component is null for {usableItemObject}.");
                return;
            }

            if (useAction.TargetAction.CanUse) {
                useAction.TargetAction.Use(usableItemObject.ItemObject, this);
            }
        }
    }

    /// <summary>
    /// Interface for a usable Item object input.
    /// </summary>
    public interface IUsableItemObjectInput
    {
        /// <summary>
        /// Check if the input is active for the use item object.
        /// </summary>
        /// <param name="usableItemObject">The usable item object.</param>
        /// <param name="actionIndex">The action index.</param>
        /// <returns>True if the input is active.</returns>
        bool UseItemObjectInput(IUsableItemObject usableItemObject, int actionIndex);
    }
}