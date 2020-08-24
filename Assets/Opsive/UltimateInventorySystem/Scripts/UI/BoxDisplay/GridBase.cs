/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay
{
    using Opsive.UltimateInventorySystem.UI.Interactables;
    using Opsive.UltimateInventorySystem.UI.Panels;
    using Opsive.UltimateInventorySystem.Utility;
    using System;
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>
    /// The bas class for a grid.
    /// </summary>
    public abstract class GridBase : MonoBehaviour
    {
        public event Action OnElementsChanged;
        public event Action OnBeforeDraw;
        public event Action OnAfterDraw;

        [Tooltip("The grid size.")]
        [SerializeField] protected Vector2Int m_GridSize = new Vector2Int(5, 4);
        [Tooltip("The box drawer.")]
        [SerializeField] protected BoxDrawerBase m_BoxDrawerBase;
        [Tooltip("The grid event system.")]
        [SerializeField] protected GridEventSystem m_GridEventSystem;

        protected DisplayPanel m_ParentPanel;
        protected bool m_IsInitialized;

        protected int m_GridSizeCount;
        protected int m_StartIndex;
        protected int m_EndIndex;

        protected virtual int StartIndex => m_StartIndex;
        protected virtual int EndIndex => m_EndIndex;
        public abstract int ElementCount { get; }

        public Vector2Int GridSize => m_GridSize;
        public int GridSizeCount => m_GridSizeCount;
        public GridEventSystem GridEventSystem => m_GridEventSystem;

        public bool IsInitialized => m_IsInitialized;

        /// <summary>
        /// Set the grid buttons when changing the grid size.
        /// </summary>
        protected virtual void OnValidate()
        {
            if (OnValidateUtility.IsPrefab(this)) { return; }

            if (m_GridEventSystem == null) { return; }

            var gridLayout = m_GridEventSystem.GetComponent<GridLayoutGroup>();
            if (gridLayout != null) {
                if (gridLayout.constraintCount != m_GridSize.x) { gridLayout.constraintCount = m_GridSize.x; }
            }

            if (m_GridEventSystem.transform.childCount != m_GridSize.x * m_GridSize.y) {
                m_GridEventSystem.SpawnButtons(m_GridSize);
            }
        }

        /// <summary>
        /// Initialize the grid.
        /// </summary>
        public virtual void Initialize()
        {
            if (m_IsInitialized) { return; }

            m_GridSizeCount = m_GridSize.x * m_GridSize.y;

            m_GridEventSystem.Initialize(m_GridSize);
            m_GridEventSystem.SelectButton(0);

            m_GridEventSystem.OnGridElementClickE += BoxClicked;
            m_GridEventSystem.OnGridElementSelectedE += BoxSelected;

            m_IsInitialized = true;
        }

        /// <summary>
        /// Refreshes the grid.
        /// </summary>
        protected virtual void OnEnable()
        {
            if (m_IsInitialized == false) { Initialize(); }

            Draw();
        }

        /// <summary>
        /// Set the parent panel.
        /// </summary>
        /// <param name="parentPanel">The parent panel.</param>
        public void SetParentPanel(DisplayPanel parentPanel)
        {
            m_ParentPanel = parentPanel;
            if (m_IsInitialized == false) {
                Initialize();
            }
        }

        /// <summary>
        /// Set the index.
        /// </summary>
        /// <param name="start">The start index.</param>
        public virtual void SetIndex(int start)
        {
            m_StartIndex = start;
            m_EndIndex = start + m_GridSizeCount;
        }

        /// <summary>
        /// Select a box.
        /// </summary>
        /// <param name="index">The index.</param>
        protected abstract void BoxSelected(int index);

        /// <summary>
        /// Click a box.
        /// </summary>
        /// <param name="index">The index.</param>
        protected abstract void BoxClicked(int index);

        /// <summary>
        /// Select a button.
        /// </summary>
        /// <param name="index">The index.</param>
        public virtual void SelectButton(int index)
        {
            m_GridEventSystem.SelectButton(index);
        }

        /// <summary>
        /// Get the selected button.
        /// </summary>
        /// <returns>The selected button.</returns>
        public virtual ActionButton GetSelectedButton()
        {
            return m_GridEventSystem.GetSelectedButton();
        }

        /// <summary>
        /// Get the button.
        /// </summary>
        /// <param name="index">The index.</param>
        /// <returns>The button at the index.</returns>
        public virtual ActionButton GetButton(int index)
        {
            return m_GridEventSystem.GetButton(index);
        }

        /// <summary>
        /// Draw the grid.
        /// </summary>
        protected abstract void DrawInternal();

        /// <summary>
        /// Draw the grid, send events before and after. 
        /// </summary>
        public virtual void Draw()
        {
            if (!m_IsInitialized) { return; }

            OnBeforeDraw?.Invoke();
            DrawInternal();
            OnAfterDraw?.Invoke();
        }

        /// <summary>
        /// Send event that the elements were changed.
        /// </summary>
        protected virtual void ElementsUpdated()
        {
            OnElementsChanged?.Invoke();
        }
    }
}