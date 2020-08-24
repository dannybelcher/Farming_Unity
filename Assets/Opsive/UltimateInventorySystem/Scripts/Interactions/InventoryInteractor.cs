namespace Opsive.UltimateInventorySystem.Interactions
{
    using Opsive.Shared.Utility;
    using Opsive.UltimateInventorySystem.Core.InventoryCollections;
    using UnityEngine;

    /// <summary>
    /// Character interactor lets a character interact with interactable components. 
    /// </summary>
    public class InventoryInteractor : MonoBehaviour, IInteractorWithInventory
    {
        [Tooltip("The inventory that will be set as an interactor.")]
        [SerializeField] protected Inventory m_Inventory;
        [Tooltip("The interactable indicator is enable when the character can interact with something.")]
        [SerializeField] protected GameObject m_InteractableIndicator;
        [Tooltip("The name of the button that triggers the interaction, if empty the interactable will be interacted with automatically.")]
        [SerializeField] protected string m_InputButton;

        protected ResizableArray<IInteractable> m_Interactables;

        protected IInteractable m_SelectedInteractable;

        protected virtual bool AutoInteract => string.IsNullOrWhiteSpace(m_InputButton);

        public Inventory Inventory => m_Inventory;

        /// <summary>
        /// Set the interactables.
        /// </summary>
        private void Start()
        {
            if (m_Inventory == null) { m_Inventory = GetComponent<Inventory>(); }

            m_Interactables = new ResizableArray<IInteractable>();
            if (m_InteractableIndicator != null) {
                m_InteractableIndicator.SetActive(false);
            }

        }

        /// <summary>
        /// Add an interactable.
        /// </summary>
        /// <param name="interactable">An interactable.</param>
        public void AddInteractable(IInteractable interactable)
        {
            m_Interactables.Add(interactable);

            if (AutoInteract) {
                InteractWith(interactable);
                return;
            }

            if (m_Interactables.Count > 0) {
                if (m_InteractableIndicator != null) {
                    m_InteractableIndicator.SetActive(true);
                }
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
                if (m_InteractableIndicator != null) {
                    m_InteractableIndicator.SetActive(false);
                }
            }

            if (m_SelectedInteractable == interactable) { RemoveSelectedInteractable(); }
        }

        /// <summary>
        /// Update to interact with an interactable.
        /// </summary>
        public void Update()
        {
            if (AutoInteract) { return; }

            if (m_Interactables.Count > 0 && Input.GetButtonDown(m_InputButton)) {
                InteractWith(m_Interactables[0]);
            }

        }

        /// <summary>
        /// Interact with the interactable.
        /// </summary>
        /// <param name="interactable">The interacable.</param>
        protected virtual void InteractWith(IInteractable interactable)
        {
            interactable.Interact(this);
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