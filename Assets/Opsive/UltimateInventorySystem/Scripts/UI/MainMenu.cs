/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI
{
    using Opsive.UltimateInventorySystem.UI.Interactables;
    using Opsive.UltimateInventorySystem.UI.Panels;
    using System;
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>
    /// A struct of a panel and a button.
    /// </summary>
    [Serializable]
    public struct PanelButton
    {
        [Tooltip("The panel.")]
        public DisplayPanel Panel;
        [Tooltip("The action button.")]
        public ActionButton Button;
    }

    /// <summary>
    /// The main menu panel.
    /// </summary>
    public class MainMenu : DisplayMenuPanel
    {
        [Tooltip("The button mapped to open panels.")]
        [SerializeField] private PanelButton[] m_Panels;
        [Tooltip("The button used to close the menu.")]
        [SerializeField] protected ActionButton m_CloseButton;
        [Tooltip("The button used to quit the application.")]
        [SerializeField] protected ActionButton m_QuitButton;
        [Tooltip("The menu content transform.")]
        [SerializeField] protected Transform m_Content;
        [Tooltip("The menu tabs transform.")]
        [SerializeField] protected Transform m_MenuTabs;

        [NonSerialized] protected bool m_IsInitialized = false;

        public PanelButton[] Panels {
            get => m_Panels;
            set => m_Panels = value;
        }

        public Transform Content => m_Content;
        public Transform MenuTabs => m_MenuTabs;

        /// <summary>
        /// Set up the panel.
        /// </summary>
        public override void Setup(DisplayPanelManager manager)
        {
            if (m_IsSetup) { return; }
            base.Setup(manager);

            for (int i = 0; i < m_Panels.Length; i++) {
                var localI = i;
                m_Panels[i].Button.OnSubmitE += () => OpenMenu(localI);
            }

            if (m_CloseButton != null) {
                m_CloseButton.OnSubmitE += () => Close(true);
            }

            if (m_QuitButton != null) { m_QuitButton.OnSubmitE += Application.Quit; }
        }

        /// <summary>
        /// Initialize the panel.
        /// </summary>
        private void Initialize()
        {
            if (m_IsInitialized) { return; }
            for (int i = 0; i < m_Panels.Length; i++) {
                m_Panels[i].Panel.Setup(m_Manager);
            }

            OpenMenu(0);

            m_IsInitialized = true;
        }

        /// <summary>
        /// Open the panel.
        /// </summary>
        /// <param name="previousPanel">The previous panel.</param>
        /// <param name="previousSelectable">The previous selectable.</param>
        /// <param name="selectDefault">The default selected panel.</param>
        public override void Open(DisplayPanel previousPanel = null, Selectable previousSelectable = null,
            bool selectDefault = true)
        {
            base.Open(previousPanel, previousSelectable, selectDefault);

            Initialize();

            OpenMenu(0);
        }

        /// <summary>
        /// Open the menu.
        /// </summary>
        /// <param name="index">The menu index.</param>
        private void OpenMenu(int index)
        {
            for (int i = 0; i < m_Panels.Length; i++) {
                if (i == index) { continue; }

                m_Panels[i].Panel.Close(false);
                m_Panels[i].Panel.gameObject.SetActive(false);
            }

            //Important to do this after the loop because the close function selects the previous button
            m_Panels[index].Panel.Open(this, m_Panels[index].Button);
        }
    }
}
