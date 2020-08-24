/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid
{
    using Opsive.UltimateInventorySystem.ItemActions;
    using Opsive.UltimateInventorySystem.UI.Interactables;
    using Opsive.UltimateInventorySystem.UI.Panels;
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>
    /// Action panel is used to easily assign actions to a list of buttons in a panel.
    /// </summary>
    /// <typeparam name="T">The type of the Actions.</typeparam>
    public class ActionPanel<T> : DisplayPanel where T : ActionElement
    {
        public event Action OnBeforeAnyItemActionInvoke;
        public event Action OnAfterAnyItemActionInvoke;

        [Tooltip("The action button prefab.")]
        [SerializeField] protected GameObject m_ActionButtonPrefab;
        [Tooltip("The buttons container transform.")]
        [SerializeField] protected Transform m_ButtonsParent;

        protected List<ActionButton> m_ItemActionButtons = new List<ActionButton>();
        protected UILayoutGroupNavigation m_LayoutNavigation;
        protected IList<T> m_ItemActions;

        /// <summary>
        /// Assign the actions that the buttons should have.
        /// </summary>
        /// <param name="actions">The actions.</param>
        public void AssignActions(IList<T> actions)
        {
            m_ItemActions = actions;
        }

        /// <summary>
        /// Setup the buttons each time the panel is opened.
        /// </summary>
        protected override void OpenInternal()
        {
            base.OpenInternal();

            if (m_ButtonsParent == null) { m_ButtonsParent = transform; }

            if (m_LayoutNavigation == null) {
                m_LayoutNavigation = m_ButtonsParent.GetComponent<UILayoutGroupNavigation>();
            }

            var count = m_ItemActions.Count + 1;

            for (int i = 0; i < count; i++) {
                if (m_ButtonsParent.childCount <= i) {
                    Instantiate(m_ActionButtonPrefab, m_ButtonsParent);
                }

                if (m_ItemActionButtons.Count <= i) {
                    m_ItemActionButtons.Add(m_ButtonsParent.GetChild(i).GetComponent<ActionButton>());
                }

                m_ItemActionButtons[i].gameObject.SetActive(true);

                var localIndex = i;
                if (i == count - 1) {
                    m_ItemActionButtons[i].SetButtonName("Cancel");
                    m_ItemActionButtons[i].SetButtonAction(() => Close());
                } else {

                    m_ItemActions[i].Initialize(false);
                    m_ItemActionButtons[i].interactable = m_ItemActions[i].CanInvoke();

                    m_ItemActionButtons[i].SetButtonName(m_ItemActions[i].Name);
                    m_ItemActionButtons[i].SetButtonAction(() =>
                    {
                        var itemAction = m_ItemActions[localIndex];

                        OnBeforeAnyItemActionInvoke?.Invoke();

                        itemAction.Initialize(false);
                        if (itemAction is IItemActionWithPanel itemActionWithPanel) {
                            Close(false);
                            itemActionWithPanel.SetParentPanel(m_PreviousPanel, m_PreviousSelectable, transform.parent);
                        }

                        //Close before action is invoked in case a panel needs to be selected in the action.
                        if (itemAction.CloseOnInvoke) {
                            Close();
                        }

                        itemAction.InvokeAction();

                        OnAfterAnyItemActionInvoke?.Invoke();
                    });
                }
            }

            for (int i = count; i < m_ButtonsParent.childCount; i++) {
                m_ButtonsParent.GetChild(i).gameObject.SetActive(false);
            }

            m_ItemActionButtons[0].Select();

            if (m_LayoutNavigation != null) {
                m_LayoutNavigation.RefreshNavigation();
            } else {
                Debug.LogWarning("The action panel is missing a UILayoutGroupNavigation component on the buttons parent.");
            }
        }
    }
}