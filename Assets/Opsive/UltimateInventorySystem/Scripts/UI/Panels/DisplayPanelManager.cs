/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.Panels
{
    using Core;
    using UnityEngine;
    using EventHandler = Opsive.Shared.Events.EventHandler;

    /// <summary>
    /// The UI panel manager is used to keep track of panels being opened and closed.
    /// </summary>
    public class DisplayPanelManager : MonoBehaviour
    {
        [Tooltip("The panel owner will be the target of panel events such as open and close.")]
        [SerializeField] protected GameObject m_PanelOwner;
        [Tooltip("A reference to the panel used for gameplay.")]
        [UnityEngine.Serialization.FormerlySerializedAs("m_GamePlayPanel")]
        [SerializeField] protected DisplayPanel m_GameplayPanel;
        [Tooltip("A reference to the panel used for the inventory menu.")]
        [SerializeField] protected MainMenu m_MainMenu;
        [Tooltip("Whenever a menu is opened, should the time scale be set to zero?")]
        [SerializeField] protected bool m_SetTimeScaleToZeroWhenMenuIsOpened;

        protected DisplayPanel m_SelectedDisplayPanel;
        protected DisplayMenuPanel m_SelectedDisplayMenu;

        public DisplayPanel GameplayPanel {
            get { return m_GameplayPanel; }
            internal set => m_GameplayPanel = value;
        }

        public MainMenu MainMenu {
            get => m_MainMenu;
            set => m_MainMenu = value;
        }

        public DisplayPanel SelectedDisplayPanel => m_SelectedDisplayPanel;
        public DisplayMenuPanel SelectedDisplayMenu => m_SelectedDisplayMenu;
        public GameObject PanelOwner => m_PanelOwner;

        protected DisplayPanel[] m_AllUIPanels;

        /// <summary>
        /// Initialize the listener and set up all the panels.
        /// </summary>
        private void Awake()
        {
            if (m_PanelOwner == null) { m_PanelOwner = gameObject; }

            EventHandler.RegisterEvent<DisplayPanel, bool>(m_PanelOwner, EventNames.c_GameObject_OnOpen_UIPanel_Bool, NewPanelOpened);
            EventHandler.RegisterEvent<DisplayMenuPanel, bool>(m_PanelOwner, EventNames.c_GameObject_OnOpen_UIMenuPanel_Bool, MenuWasOpened);

            m_AllUIPanels = GetComponentsInChildren<DisplayPanel>(true);
            for (int i = 0; i < m_AllUIPanels.Length; i++) {
                m_AllUIPanels[i].Setup(this);
            }
        }

        /// <summary>
        /// Initialize the component.
        /// </summary>
        private void Start()
        {
            if (m_GameplayPanel == null) { return; }

            if (m_GameplayPanel.IsOpen) { m_SelectedDisplayPanel = m_GameplayPanel; }
        }

        /// <summary>
        /// Set a new panel owner which will be the target of the menu panel events.
        /// </summary>
        /// <param name="panelOwner">The new panel owner.</param>
        public void SetPanelOwner(GameObject panelOwner)
        {
            if (panelOwner == m_PanelOwner) { return; }

            if (m_PanelOwner != null) {
                EventHandler.UnregisterEvent<DisplayPanel, bool>(m_PanelOwner, EventNames.c_GameObject_OnOpen_UIPanel_Bool, NewPanelOpened);
                EventHandler.UnregisterEvent<DisplayMenuPanel, bool>(m_PanelOwner, EventNames.c_GameObject_OnOpen_UIMenuPanel_Bool, MenuWasOpened);
            }

            m_PanelOwner = panelOwner ?? gameObject;

            EventHandler.RegisterEvent<DisplayPanel, bool>(m_PanelOwner, EventNames.c_GameObject_OnOpen_UIPanel_Bool, NewPanelOpened);
            EventHandler.RegisterEvent<DisplayMenuPanel, bool>(m_PanelOwner, EventNames.c_GameObject_OnOpen_UIMenuPanel_Bool, MenuWasOpened);
        }

        /// <summary>
        /// A new Panel was opened.
        /// </summary>
        /// <param name="newPanel">The new Panel.</param>
        /// <param name="open">Was the panel opened or closed.</param>
        private void NewPanelOpened(DisplayPanel newPanel, bool open)
        {
            if (open == false) { return; }
            if (newPanel.NonSelectablePanel) { return; }

            m_SelectedDisplayPanel = newPanel;
        }

        /// <summary>
        /// Set the time scale when a menu is opened and closed.
        /// </summary>
        /// <param name="menu">The menu.</param>
        /// <param name="open">Was the menu opened or closed.</param>
        protected virtual void MenuWasOpened(DisplayMenuPanel menu, bool open)
        {
            if (menu.IsStandaloneMenu == false) { return; }

            if (open) {
                m_SelectedDisplayMenu = menu;
                if (m_SetTimeScaleToZeroWhenMenuIsOpened) { Time.timeScale = 0; }
            } else {
                if (m_SelectedDisplayMenu == menu) { m_SelectedDisplayMenu = null; }
                if (m_SetTimeScaleToZeroWhenMenuIsOpened) { Time.timeScale = 1; }
            }
        }

        /// <summary>
        /// Open the menu specified.
        /// </summary>
        /// <param name="menu">The menu panel.</param>
        public void OpenMenu(DisplayMenuPanel menu)
        {
            if (menu.IsStandaloneMenu == false) {
                menu.Open(m_SelectedDisplayPanel, null);
                return;
            }

            if (m_SelectedDisplayMenu != null) { return; }

            if (m_GameplayPanel != null && m_SelectedDisplayPanel == m_GameplayPanel) {
                m_GameplayPanel.Close();
            }

            menu.Open(m_SelectedDisplayPanel, null);
        }

        /// <summary>
        /// Open the main menu.
        /// </summary>
        public void OpenMainMenu()
        {
            OpenMenu(m_MainMenu);
        }

        /// <summary>
        /// Close the main menu.
        /// </summary>
        public void CloseMainMenu()
        {
            m_MainMenu.Close();
        }

        /// <summary>
        /// Toggle the main menu.
        /// </summary>
        public void ToggleMainMenu()
        {
            if (m_MainMenu.IsOpen) {
                CloseMainMenu();
            } else {
                OpenMainMenu();
            }
        }

        /// <summary>
        /// Close the panel if the input is pressed.
        /// </summary>
        public void CloseSelectedPanel()
        {
            if (m_SelectedDisplayPanel == null || !m_SelectedDisplayPanel.IsOpen) { return; }

            if (m_SelectedDisplayPanel == m_GameplayPanel) { return; }

            m_SelectedDisplayPanel.Close();
        }

        /// <summary>
        /// Stop listening.
        /// </summary>
        private void OnDestroy()
        {
            EventHandler.UnregisterEvent<DisplayPanel, bool>(m_PanelOwner, EventNames.c_GameObject_OnOpen_UIPanel_Bool, NewPanelOpened);
            EventHandler.UnregisterEvent<DisplayMenuPanel, bool>(m_PanelOwner, EventNames.c_GameObject_OnOpen_UIMenuPanel_Bool, MenuWasOpened);
        }
    }
}
