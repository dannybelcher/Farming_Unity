/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Demo.CharacterControl
{
    using Opsive.UltimateInventorySystem.ItemObjectActions;

    /// <summary>
    /// Interface for the character input.
    /// </summary>
    public interface ICharacterInput : IUsableItemObjectInput
    {
        /// <summary>
        /// Update every frame.
        /// </summary>
        void Tick();

        /// <summary>
        /// The horizontal input.
        /// </summary>
        float Horizontal { get; }

        /// <summary>
        /// The vertical input.
        /// </summary>
        float Vertical { get; }

        /// <summary>
        /// The interact input.
        /// </summary>
        bool Interact { get; }

        /// <summary>
        /// The input for the quick item at the index provided.
        /// </summary>
        /// <param name="index">The index.</param>
        /// <returns>True if the input is valid.</returns>
        bool QuickItem(int index);

    }
}