/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay
{
    using Opsive.UltimateInventorySystem.UI.Interactables;
    using UnityEngine;

    /// <summary>
    /// A list Ui allows you to control a grid UI as if it was a list. 
    /// </summary>
    public class GridToList : MonoBehaviour
    {
        [Tooltip("The scroll bar.")]
        [SerializeField] protected ScrollbarWithButtons m_Scrollbar;

        [Tooltip("The grid.")]
        [SerializeField] protected GridBase m_GridBase;

        protected int m_ScrollIndex;

        /// <summary>
        /// Cache components and Initialize.
        /// </summary>
        private void Awake()
        {
            if (m_GridBase == null) {
                m_GridBase = GetComponent<GridBase>();
                if (m_GridBase == null) {
                    Debug.LogWarning("Grid Base is missing in the GridToList component.");
                }
            }

            Initialize();
        }

        /// <summary>
        /// Initialize the component.
        /// </summary>
        public virtual void Initialize()
        {

            m_GridBase.Initialize();

            m_ScrollIndex = 0;

            m_GridBase.OnElementsChanged += UpdateScrollSize;
            m_GridBase.GridEventSystem.OnUnavailableNavigationDown += ScrollDown;
            m_GridBase.GridEventSystem.OnUnavailableNavigationUp += ScrollUp;

            m_Scrollbar.OnScrollValueChanged += ScrollValueChanged;

            ScrollValueChanged(0);
        }

        /// <summary>
        /// Update the scroll size.
        /// </summary>
        private void UpdateScrollSize()
        {
            m_Scrollbar.SetupScrollbar(m_GridBase.ElementCount - m_GridBase.GridSize.y);
        }

        /// <summary>
        /// Scroll up.
        /// </summary>
        protected virtual void ScrollUp()
        {
            m_Scrollbar.NegativePressed();
        }

        /// <summary>
        /// Scroll down.
        /// </summary>
        protected virtual void ScrollDown()
        {
            m_Scrollbar.PositivePressed();
        }

        /// <summary>
        /// Update the list when the scroll value changes.
        /// </summary>
        /// <param name="index">The index.</param>
        protected virtual void ScrollValueChanged(int index)
        {
            m_ScrollIndex = index;
            m_GridBase.SetIndex(m_ScrollIndex);
            ScrollValueChangedInternal();
        }

        /// <summary>
        /// Update the list when the scroll value changes.
        /// </summary>
        protected virtual void ScrollValueChangedInternal()
        {
            m_GridBase.Draw();
        }
    }
}