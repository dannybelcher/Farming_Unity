/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.Interactables
{
    using System;
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>
    /// Scrollbar with buttons to increment the scroll bar index.
    /// </summary>
    public class ScrollbarWithButtons : MonoBehaviour
    {
        public event Action<int> OnScrollValueChanged;

        [Tooltip("The scrollbar.")]
        [SerializeField] protected Scrollbar m_Scrollbar;
        [Tooltip("The button to scroll up.")]
        [SerializeField] protected Button m_PositiveButton;
        [Tooltip("The button to scroll down.")]
        [SerializeField] protected Button m_NegativeButton;

        protected int m_CurrentIndex;
        protected int m_MaxIndex;

        [System.NonSerialized] protected bool m_Initialized = false;

        /// <summary>
        /// Initialize the component.
        /// </summary>
        private void OnEnable()
        {
            if (m_Initialized) { return; }

            m_PositiveButton.onClick.AddListener(PositivePressed);
            m_NegativeButton.onClick.AddListener(NegativePressed);
            m_Scrollbar.onValueChanged.AddListener(ScrollValueChanged);

            m_Initialized = true;
        }

        /// <summary>
        /// The positive button was pressed.
        /// </summary>
        public void PositivePressed()
        {
            ScrollValueChangedInternal(m_CurrentIndex + 1);
        }

        /// <summary>
        /// The negative button was pressed.
        /// </summary>
        public void NegativePressed()
        {
            ScrollValueChangedInternal(m_CurrentIndex - 1);
        }

        /// <summary>
        /// The scroll value changed.
        /// </summary>
        /// <param name="newValue">The new value.</param>
        private void ScrollValueChanged(float newValue)
        {
            var step = newValue * m_Scrollbar.numberOfSteps;
            ScrollValueChangedInternal((int)step);
        }

        /// <summary>
        /// The scroll value changed.
        /// </summary>
        /// <param name="newValue">The new scroll value.</param>
        protected void ScrollValueChangedInternal(int newValue)
        {
            var previousValue = m_CurrentIndex;
            m_CurrentIndex = Mathf.Clamp(newValue, 0, m_MaxIndex);

            var normalizedStep = m_MaxIndex == 0 ? 0 : (float)m_CurrentIndex / m_MaxIndex;
            m_Scrollbar.SetValueWithoutNotify(normalizedStep);

            if (m_CurrentIndex == previousValue) {
                return;
            }

            OnScrollValueChanged?.Invoke(m_CurrentIndex);
        }

        /// <summary>
        /// Set the scroll step.
        /// </summary>
        /// <param name="step">The scroll step.</param>
        public void SetScrollStep(int step)
        {
            ScrollValueChangedInternal(step);
        }

        /// <summary>
        /// Set the max number of steps for the scrollbar.
        /// </summary>
        /// <param name="maxSize">The max size.</param>
        public void SetupScrollbar(int maxSize)
        {
            if (maxSize <= 0) { maxSize = 0; }

            m_MaxIndex = maxSize;
            m_Scrollbar.numberOfSteps = maxSize + 1;
            m_Scrollbar.size = 1f / m_Scrollbar.numberOfSteps;
        }
    }
}
