/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid
{
    using Opsive.UltimateInventorySystem.Utility;
    using System;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>
    /// The interface for a tab controller.
    /// </summary>
    public interface ITabControl
    {
        /// <summary>
        /// Select a tab toggle.
        /// </summary>
        /// <param name="tabToggle">The tab toggle to select.</param>
        void SelectTab(TabToggle tabToggle);
    }

    /// <summary>
    /// A tab control.
    /// </summary>
    /// <typeparam name="T">The tab element type.</typeparam>
    public abstract class TabControl<T> : MonoBehaviour, ITabControl where T : class
    {
        public event Action<T> OnTabChange;
        public event Action OnPageChange;

        [Tooltip("The toggle prefab.")]
        [SerializeField] protected TabToggle m_TogglePrefab;
        [Tooltip("The tab objects.")]
        [SerializeField] public T[] m_TabObjects;
        [Tooltip("The maximum number of pages per tab.")]
        [SerializeField] protected int m_MaxPageCountPerTab = 5;
        [Tooltip("The previous button.")]
        [SerializeField] protected Button m_PreviousButton;
        [Tooltip("The next button.")]
        [SerializeField] protected Button m_NextButton;

        protected Dictionary<T, TabToggle> m_TabToggles;

        protected int m_TabIndex = 0;
        protected int m_PageIndex = 0;
        protected int m_PageCount = 0;
        private bool m_Initialized = false;

        public IReadOnlyDictionary<T, TabToggle> TabToggles => m_TabToggles;
        public virtual IReadOnlyList<T> TabObjects => m_TabObjects;

        public int TabIndex => m_TabIndex;
        public int PageIndex => m_PageIndex;
        public int PageCount => m_PageCount;

        public T CurrentTab => (m_TabIndex < 0 || m_TabIndex >= m_TabObjects.Length) ? default : m_TabObjects[m_TabIndex];

        internal T[] TabObjectArray {
            get => m_TabObjects;
            set => m_TabObjects = value;
        }

        /// <summary>
        /// Validate the tabs.
        /// </summary>
        protected virtual void OnValidate()
        {
            if (OnValidateUtility.IsPrefab(this)) { return; }
            if (m_TogglePrefab == null) { return; }

            var tabObjectList = new List<T>();
            for (int i = 0; i < m_TabObjects.Length; i++) {
                if (m_TabObjects[i] == null) { continue; }

                tabObjectList.Add(m_TabObjects[i]);

                if (i >= transform.childCount) { Instantiate(m_TogglePrefab, transform); }

                var categoryTabToggle = transform.GetChild(i).GetComponent<TabToggle>();

                if (categoryTabToggle == null) {
                    Debug.LogWarning("Not enough tab toggles are available for the number of tabs.");
                    return;
                }

                categoryTabToggle.gameObject.SetActive(true);
                DrawTabToggle(categoryTabToggle, m_TabObjects[i]);

                if (i == 0) {
                    categoryTabToggle.ToggleOn();
                } else {
                    categoryTabToggle.ToggleOff();
                }
            }

            m_TabObjects = tabObjectList.ToArray();

            for (int i = m_TabObjects.Length; i < transform.childCount; i++) {
                transform.GetChild(i).gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// Initialize the component.
        /// </summary>
        public virtual void Initialize()
        {
            if (m_Initialized) { return; }

            m_TabToggles = new Dictionary<T, TabToggle>();

            for (int i = 0; i < m_TabObjects.Length; i++) {
                var child = transform.GetChild(i);
                if (child == null) { continue; }
                var categoryTabToggle = transform.GetChild(i).GetComponent<TabToggle>();
                if (categoryTabToggle == null) { continue; }
                if (m_TabObjects[i] == null) { continue; }

                categoryTabToggle.SetControl(this, i);
                DrawTabToggle(categoryTabToggle, m_TabObjects[i]);
                categoryTabToggle.ToggleOff();

                if (m_TabToggles.ContainsKey(m_TabObjects[i])) { continue; }
                m_TabToggles.Add(m_TabObjects[i], categoryTabToggle);
            }

            if (m_PreviousButton != null) {
                m_PreviousButton.onClick.AddListener(PreviousPage);
            }

            if (m_NextButton != null) {
                m_NextButton.onClick.AddListener(NextPage);
            }

            m_TabIndex = 0;
            m_PageIndex = 0;
            m_PageCount = 0;
            SetTabOn(m_TabIndex);

            m_Initialized = true;
        }

        /// <summary>
        /// Draw the tab toggle.
        /// </summary>
        /// <param name="tabToggle">The tab toggle.</param>
        /// <param name="element">The element of the tab.</param>
        protected abstract void DrawTabToggle(TabToggle tabToggle, T element);

        /// <summary>
        /// Is the next tab available.
        /// </summary>
        /// <returns>True if it exists.</returns>
        public bool IsNextTabAvailable()
        {
            return m_TabIndex + 1 < m_TabObjects.Length;
        }

        /// <summary>
        /// Is the previous tab available.
        /// </summary>
        /// <returns>True if it exists.</returns>
        public bool IsPreviousTabAvailable()
        {
            return m_TabIndex > 0;
        }

        /// <summary>
        /// Got to the next tab.
        /// </summary>
        /// <returns>The new tab element.</returns>
        public T NextTab()
        {
            if (!IsNextTabAvailable()) {
                return m_TabObjects[m_TabIndex];
            }

            m_TabIndex++;
            m_PageCount = CurrentTab == null ? m_PageCount : m_TabToggles[CurrentTab].PageCount;
            m_PageIndex = 0;

            SetTabOn(m_TabIndex);

            return m_TabObjects[m_TabIndex];
        }

        /// <summary>
        /// Go to the previous tab.
        /// </summary>
        /// <returns>The previous tab element.</returns>
        public T PreviousTab()
        {
            if (!IsPreviousTabAvailable()) {
                return m_TabObjects[m_TabIndex];
            }

            m_TabIndex--;
            m_PageIndex = TabToggles[CurrentTab].PageCount - 1;
            SetTabOn(m_TabIndex);

            return m_TabObjects[m_TabIndex];
        }

        /// <summary>
        /// Set the selected tab
        /// </summary>
        /// <param name="tabToggle">The tab to toggle.</param>
        public void SelectTab(TabToggle tabToggle)
        {
            var newIndex = -1;
            for (int i = 0; i < m_TabObjects.Length; i++) {
                if (m_TabToggles.ContainsKey(m_TabObjects[i]) == false) { continue; }
                if (m_TabToggles[m_TabObjects[i]] != tabToggle) { continue; }

                newIndex = i;
                break;
            }

            if (newIndex == -1) { return; }

            m_TabIndex = newIndex;
            m_PageCount = CurrentTab == null ? m_PageCount : m_TabToggles[CurrentTab].PageCount;
            m_PageIndex = 0;

            SetTabOn(m_TabIndex);
        }

        /// <summary>
        /// Set the tab on.
        /// </summary>
        /// <param name="index">The tab index.</param>
        protected void SetTabOn(int index)
        {
            if (index < 0 || index > m_TabObjects.Length) { return; }

            for (int i = 0; i < m_TabObjects.Length; i++) {
                if (m_TabObjects[i] == null || m_TabToggles.ContainsKey(m_TabObjects[i]) == false) { continue; }
                if (index == i) {
                    m_TabToggles[m_TabObjects[i]].ToggleOn();
                } else {
                    m_TabToggles[m_TabObjects[i]].ToggleOff();
                }
            }

            m_PageIndex = Mathf.Max(0, m_PageIndex);
            m_TabIndex = Mathf.Max(0, m_TabIndex);

            PageChangedInternal();
            OnTabChange?.Invoke(CurrentTab);
        }

        /// <summary>
        /// Set the page count for a particular tab.
        /// </summary>
        /// <param name="element">The tab element.</param>
        /// <param name="pageCount">The page count.</param>
        public void SetPageCountForTab(T element, int pageCount)
        {
            if (element == CurrentTab) {
                m_PageCount = pageCount;
                RefreshArrows();
            }
            if (element == null) { return; }

            pageCount = Mathf.Min(m_MaxPageCountPerTab, pageCount);
            if (m_TabToggles.ContainsKey(element) == false) { return; }
            m_TabToggles[element].SetPageCount(pageCount);
        }

        /// <summary>
        /// Set the page index for a tab element.
        /// </summary>
        /// <param name="element">The tab element.</param>
        /// <param name="pageIndex">The page index.</param>
        public void SetPageIndexForTab(T element, int pageIndex)
        {
            if (pageIndex < 0) {
                Debug.LogWarning($"The page index should not be negative {pageIndex}");
                pageIndex = 0;
            }

            if (element == CurrentTab) {
                m_PageIndex = pageIndex;
                RefreshArrows();
            }

            if (element == null || m_TabToggles.ContainsKey(element) == false) { return; }
            m_TabToggles[element].SetPageIndex(pageIndex);
            m_PageIndex = m_TabToggles[element].SelectedPageIndex;
        }

        /// <summary>
        /// Is the next page available.
        /// </summary>
        /// <returns>True if it is.</returns>
        public bool IsNextPageAvailable()
        {
            return m_PageCount > m_PageIndex + 1
                   || IsNextTabAvailable();
        }

        /// <summary>
        /// Is the previous page available.
        /// </summary>
        /// <returns>True if it is.</returns>
        public bool IsPreviousPageAvailable()
        {
            return m_PageIndex > 0
                   || IsPreviousTabAvailable();
        }

        /// <summary>
        /// Go to the next page.
        /// </summary>
        public void NextPage()
        {
            if (!IsNextPageAvailable()) { return; }

            if (m_PageCount <= m_PageIndex + 1) {

                NextTab();
            } else {
                m_PageIndex++;
            }

            PageChangedInternal();
        }

        /// <summary>
        /// Go to the previous page.
        /// </summary>
        public void PreviousPage()
        {
            if (!IsPreviousPageAvailable()) { return; }

            if (m_PageIndex <= 0) {

                PreviousTab();
            } else {
                m_PageIndex--;
            }

            PageChangedInternal();

        }

        /// <summary>
        /// Refresh the arrows, hide if unavailable.
        /// </summary>
        public void RefreshArrows()
        {
            if (m_PreviousButton != null) { m_PreviousButton.gameObject.SetActive(IsPreviousPageAvailable()); }

            if (m_NextButton != null) { m_NextButton.gameObject.SetActive(IsNextPageAvailable()); }
        }

        /// <summary>
        /// Send an event that the page changed.
        /// </summary>
        protected void PageChangedInternal()
        {
            SetPageIndexForTab(CurrentTab, m_PageIndex);

            RefreshArrows();

            OnPageChange?.Invoke();
        }
    }
}