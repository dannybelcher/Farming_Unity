/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.Panels
{
    using Core;
    using Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid;
    using System;
    using UnityEngine;
    using UnityEngine.UI;
    using EventHandler = Shared.Events.EventHandler;

    /// <summary>
    /// The base class for UI panels.
    /// </summary>
    public class DisplayPanel : MonoBehaviour
    {
        public event Action OnClose;

        [Tooltip("If true the panel manager won't select this window when it is opened.")]
        [SerializeField] protected bool m_NonSelectablePanel = false;
        [Tooltip("If true the panel will start enabled.")]
        [SerializeField] protected bool m_StartEnabled = false;
        [Tooltip("If true the panel will be set active when it is opened.")]
        [SerializeField] protected bool m_SetActiveOnOpen = true;
        [Tooltip("If true the panel will bet disabled when closed.")]
        [SerializeField] protected bool m_SetDisableOnClose = true;
        [Tooltip("The selectable which should be selected when the panel is opened.")]
        [SerializeField] protected Selectable m_SelectableOnOpen;
        [Tooltip("The display bindings.")]
        [SerializeField] protected DisplayBinding[] m_Bindings;

        protected DisplayPanelManager m_Manager;
        protected Selectable m_PreviousSelectable;
        protected DisplayPanel m_PreviousPanel;

        protected bool m_IsOpen;
        protected bool m_IsSetup;

        public bool IsOpen => m_IsOpen;
        public bool IsSetup => m_IsSetup;
        public DisplayPanelManager Manager => m_Manager;

        public bool NonSelectablePanel => m_NonSelectablePanel;

        /// <summary>
        /// The constructor.
        /// </summary>
        public DisplayPanel()
        {
            //Called at awake even if object is disabled
            m_IsOpen = m_StartEnabled;
        }

        /// <summary>
        /// Set up the the UI.
        /// </summary>
        public virtual void Setup(DisplayPanelManager manager)
        {
            if (m_IsSetup && manager != null) { return; }
            m_Manager = manager;
            gameObject.SetActive(m_StartEnabled);
            m_IsOpen = m_StartEnabled;
            m_IsSetup = true;
        }

        /// <summary>
        /// Set the previous panel, which is opened when this panel is closed.
        /// </summary>
        /// <param name="previousPanel">The previous panel.</param>
        public virtual void SetPreviousPanel(DisplayPanel previousPanel)
        {
            m_PreviousPanel = previousPanel;
        }

        /// <summary>
        /// Set the previous selectable, which is selected when the panel is closed.
        /// </summary>
        /// <param name="previousSelectable">The previous selectable.</param>
        public virtual void SetPreviousSelectable(Selectable previousSelectable)
        {
            m_PreviousSelectable = previousSelectable;
        }

        /// <summary>
        /// Toggle the panel open, close.
        /// </summary>
        /// <param name="previousPanel">The previous panel.</param>
        /// <param name="previousSelectable">The previous selectable.</param>
        /// <param name="selectDefault">Select the default selectable.</param>
        /// <param name="selectPrevious">Select the previous window.</param>
        public void ToggleOpenClose(DisplayPanel previousPanel = null, Selectable previousSelectable = null,
            bool selectDefault = true, bool selectPrevious = true)
        {
            if (m_IsOpen) {
                Close(selectPrevious);
            } else {
                Open(previousPanel, previousSelectable, selectDefault);
            }
        }

        /// <summary>
        /// Open the panel.
        /// </summary>
        public virtual void Open()
        {
            Open(null, null, true);
        }

        /// <summary>
        /// Open the panel.
        /// </summary>
        /// <param name="previousPanel">The previous panel.</param>
        /// <param name="previousSelectable">The previous selectable.</param>
        /// <param name="selectDefault">Select the default selectable.</param>
        public virtual void Open(DisplayPanel previousPanel, Selectable previousSelectable = null,
            bool selectDefault = true)
        {
            //This is required even if it is done in OpenInternal,
            //because the selectable needs to be active before getting selected.
            if (m_SetActiveOnOpen) { gameObject.SetActive(true); }

            m_PreviousSelectable = previousSelectable;
            m_PreviousPanel = previousPanel;
            if (selectDefault && m_SelectableOnOpen != null) {
                m_SelectableOnOpen.Select();
            }

            OpenInternal();
        }

        /// <summary>
        /// Open Back, does not change the state of previous selectable or the like.
        /// </summary>
        public virtual void OpenBack()
        {
            OpenInternal();
        }

        /// <summary>
        /// Open the panel.
        /// </summary>
        protected virtual void OpenInternal()
        {
            if (m_SetActiveOnOpen) {
                gameObject.SetActive(true);
            }

            m_IsOpen = true;
            if (m_Manager == null) { return; }
            EventHandler.ExecuteEvent<DisplayPanel, bool>(m_Manager.PanelOwner, EventNames.c_GameObject_OnOpen_UIPanel_Bool, this, true);
        }

        /// <summary>
        /// Close the panel.
        /// </summary>
        /// <param name="selectPrevious">Select the previous selectable.</param>
        public virtual void Close(bool selectPrevious = true)
        {
            m_IsOpen = false;

            if (selectPrevious) {
                if (m_PreviousPanel != null) {
                    m_PreviousPanel.OpenBack();
                }

                if (m_PreviousSelectable != null) {
                    m_PreviousSelectable.Select();
                }
            }

            if (m_SetDisableOnClose) {
                gameObject.SetActive(false);
            }

            OnClose?.Invoke();

            if (m_Manager == null) { return; }
            EventHandler.ExecuteEvent<DisplayPanel, bool>(m_Manager.PanelOwner, EventNames.c_GameObject_OnOpen_UIPanel_Bool, this, false);
        }
    }
}
