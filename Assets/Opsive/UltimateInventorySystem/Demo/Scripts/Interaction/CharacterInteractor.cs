/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Demo.Interaction
{
    using Opsive.Shared.Utility;
    using Opsive.UltimateInventorySystem.Core.InventoryCollections;
    using Opsive.UltimateInventorySystem.Demo.CharacterControl;
    using Opsive.UltimateInventorySystem.Interactions;
    using UnityEngine;

    /// <summary>
    /// Character interactor lets a character interact with interactable components. 
    /// </summary>
    public class CharacterInteractor : MonoBehaviour, IInteractorWithInventory
    {
        [Tooltip("The character that will be set as an interactor.")]
        [SerializeField] protected Character m_Character;
        [Tooltip("The interactable indicator is enable when the character can interact with something.")]
        [SerializeField] protected GameObject m_InteractableIndicator;

        protected ICharacterInput m_CharacterInput;
        protected ResizableArray<IInteractable> m_Interactables;

        protected IInteractable m_SelectedInteractable;

        public Character Character => m_Character;
        public Inventory Inventory => m_Character.Inventory;

        /// <summary>
        /// Set the interactables.
        /// </summary>
        private void Start()
        {
            m_Interactables = new ResizableArray<IInteractable>();
            m_CharacterInput = m_Character.CharacterInput;
            m_InteractableIndicator.SetActive(false);
        }

        /// <summary>
        /// Add an interactable.
        /// </summary>
        /// <param name="interactable">An interactable.</param>
        public void AddInteractable(IInteractable interactable)
        {
            m_Interactables.Add(interactable);
            if (m_Interactables.Count > 0) {
                m_InteractableIndicator.SetActive(true);
            }

            if (m_SelectedInteractable == null) { SetSelectedInteractable(interactable); }
        }

        /// <summary>
        /// Remove an interactable.
        /// </summary>
        /// <param name="interactable">The interactable.</param>
        public void RemoveInteractable(IInteractable interactable)
        {
            m_Interactables.Remove(interactable);
            if (m_Interactables.Count == 0) {
                m_InteractableIndicator.SetActive(false);
            }

            if (m_SelectedInteractable == interactable) { RemoveSelectedInteractable(); }
        }

        /// <summary>
        /// Update to interact with an interactable.
        /// </summary>
        public void Update()
        {
            if (m_CharacterInput.Interact && m_Interactables.Count > 0) { InteractWith(m_Interactables[0]); }
        }

        /// <summary>
        /// Interact with the interactable.
        /// </summary>
        /// <param name="interactable">The interacable.</param>
        protected virtual void InteractWith(IInteractable interactable)
        {
            interactable.Interact(this);
            m_Character.CharacterAnimator.Interact();
        }

        /// <summary>
        /// Set the selected interactable.
        /// </summary>
        /// <param name="interactable">The interactable.</param>
        protected void SetSelectedInteractable(IInteractable interactable)
        {
            m_SelectedInteractable = interactable;
            interactable.Select(this);
        }

        /// <summary>
        /// Remove the selected interactable.
        /// </summary>
        protected void RemoveSelectedInteractable()
        {
            m_SelectedInteractable.Deselect(this);

            if (m_Interactables.Count != 0) {
                SetSelectedInteractable(m_Interactables[0]);
            } else {
                m_SelectedInteractable = null;
            }

        }
    }
}
