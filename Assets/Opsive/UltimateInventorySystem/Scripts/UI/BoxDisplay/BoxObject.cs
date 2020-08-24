/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay
{
    using Opsive.UltimateInventorySystem.Utility;
    using System;
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>
    /// The base class for box uis.
    /// </summary>
    public abstract class BoxObject : MonoBehaviour
    {
        [Tooltip("The target graphic for the item box.")]
        [SerializeField] protected Graphic m_TargetGraphic;
        [Tooltip("The canvas group used to fade in/out the entire box.")]
        [SerializeField] protected CanvasGroup m_CanvasGroup;

        [Tooltip("The box UI components. This field is set automatically on validate.")]
        [SerializeField] protected BoxModule[] m_Modules;

        protected bool m_Initialized = false;
        protected bool m_IsSet = false;
        protected bool m_IsSelected = false;

        public bool IsSet => m_IsSet;
        public bool IsSelected => m_IsSelected;
        public Graphic TargetGraphic => m_TargetGraphic;
        public RectTransform RectTransform => (RectTransform)transform;
        public CanvasGroup CanvasGroup => m_CanvasGroup;
        public BoxModule[] Modules => m_Modules;

        /// <summary>
        /// Validate the box by referencing the box components.
        /// </summary>
        protected virtual void OnValidate()
        {
            if (OnValidateUtility.IsPrefab(this)) { return; }
            Initialize(true);
        }

        /// <summary>
        /// Initialize the box modules array.
        /// </summary>
        private void Awake()
        {
            Initialize(false);
        }

        /// <summary>
        /// Initialize the box modules array.
        /// </summary>
        /// <param name="force">Force the initialization.</param>
        protected virtual void Initialize(bool force)
        {
            if (!force && m_Initialized) { return; }

            var itemBoxUIComponents = GetComponents<BoxModule>();

            for (int i = 0; i < itemBoxUIComponents.Length; i++) {
                var foundMatch = false;

                if (m_Modules == null) { return; }

                for (int j = 0; j < m_Modules.Length; j++) {
                    if (itemBoxUIComponents[i] != m_Modules[j]) { continue; }

                    foundMatch = true;
                    break;
                }

                if (foundMatch) { continue; }

                Array.Resize(ref m_Modules, m_Modules.Length + 1);
                m_Modules[m_Modules.Length - 1] = itemBoxUIComponents[i];
            }

            m_Initialized = true;
        }

        /// <summary>
        /// Select the box.
        /// </summary>
        /// <param name="select">Select or Deselect.</param>
        public virtual void Select(bool select)
        {
            Initialize(false);
            m_IsSelected = select;

            for (int i = 0; i < m_Modules.Length; i++) {
                if (m_Modules[i] is IBoxSelectable selectComponent) {
                    selectComponent.Select(m_IsSelected);
                }
            }
        }

        /// <summary>
        /// Click the box.
        /// </summary>
        public virtual void Click()
        {
            Initialize(false);
            for (int i = 0; i < m_Modules.Length; i++) {
                if (m_Modules[i] is IBoxClickable clickComponent) {
                    clickComponent.Click();
                }
            }
        }

        /// <summary>
        /// Clear the box.
        /// </summary>
        public virtual void Clear()
        {
            Initialize(false);
            for (int i = 0; i < m_Modules.Length; i++) {
                if (m_Modules[i] == null) { continue; }
                m_Modules[i].Clear();
            }
            m_IsSet = false;
        }
    }

    /// <summary>
    /// Generic abstract class for box UIs.
    /// </summary>
    /// <typeparam name="T">The box UI value type.</typeparam>
    public abstract class BoxObject<T> : BoxObject
    {
        protected T m_CurrentValue;

        public T CurrentValue => m_CurrentValue;

        /// <summary>
        /// Set the value of the box.
        /// </summary>
        /// <param name="newValue">The new value.</param>
        public virtual void SetValue(T newValue)
        {
            for (int i = 0; i < m_Modules.Length; i++) {
                if (m_Modules[i] is BoxModule<T> tcomponent) {
                    tcomponent.SetValue(newValue);
                }
            }
            m_IsSet = true;
            m_CurrentValue = newValue;
        }

        /// <summary>
        /// Refresh the box.
        /// </summary>
        public void Refresh()
        {
            SetValue(m_CurrentValue);
        }

        /// <summary>
        /// Clear the box.
        /// </summary>
        public override void Clear()
        {
            base.Clear();
            m_CurrentValue = default(T);
        }
    }
}