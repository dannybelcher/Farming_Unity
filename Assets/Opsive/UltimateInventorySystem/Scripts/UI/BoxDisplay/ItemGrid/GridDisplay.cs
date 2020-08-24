/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid
{
    using Opsive.Shared.Utility;
    using Opsive.UltimateInventorySystem.UI.Panels;
    using UnityEngine;

    /// <summary>
    /// A grid display is similar to a gridUI but it is a panel.
    /// </summary>
    /// <typeparam name="T">The grid element type.</typeparam>
    public abstract class GridDisplay<T> : DisplayPanel, IGridDisplay
    {
        [Tooltip("The grid.")]
        [SerializeField] protected GridBase m_GridBase;

        protected GridGeneric<T> m_Grid;
        protected ResizableArray<T> m_Elements;

        public GridGeneric<T> Grid => m_GridBase as GridGeneric<T>;
        public GridBase GridBase => m_GridBase;
        public int ElementsCount => m_Elements.Count;

        /// <summary>
        /// Set up the panel.
        /// </summary>
        public override void Setup(DisplayPanelManager manager)
        {
            base.Setup(manager);

            m_Grid = m_GridBase as GridGeneric<T>;

            Initialize();
        }

        /// <summary>
        /// Initialize the grid display.
        /// </summary>
        public virtual void Initialize()
        {
            m_Grid.Initialize();

            m_Elements = new ResizableArray<T>();
            m_Elements.Initialize(m_Grid.GridSizeCount);

            m_Grid.OnBeforeDraw += BeforeDrawing;

            for (int i = 0; i < m_Bindings.Length; i++) {
                if (m_Bindings[i] == null) {
                    Debug.LogWarning($"Binding is null for {gameObject.name}.", gameObject);
                    continue;
                }
                m_Bindings[i].Initialize(this);
            }
        }

        /// <summary>
        /// Refresh the elements before drawing.
        /// </summary>
        protected virtual void BeforeDrawing()
        {
            RefreshElements();
            m_Grid.SetElements(m_Elements);
        }

        /// <summary>
        /// Set the elements.
        /// </summary>
        /// <param name="elements">The elements.</param>
        public void SetElements(ResizableArray<T> elements)
        {
            m_Elements = elements;
        }

        /// <summary>
        /// Get the element at the index.
        /// </summary>
        /// <param name="index">The index.</param>
        /// <returns>The element.</returns>
        public T ElementAt(int index)
        {
            return m_Elements[index];
        }

        /// <summary>
        /// Refresh the elements.
        /// </summary>
        protected abstract void RefreshElements();
    }
}