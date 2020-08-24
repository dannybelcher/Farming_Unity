/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay
{
    using Opsive.Shared.Utility;
    using System;
    using UnityEngine;

    /// <summary>
    /// The Generic abstract class used to create grids.
    /// </summary>
    /// <typeparam name="T">The grid element type.</typeparam>
    public abstract class GridGeneric<T> : GridBase
    {
        public event Action<T, int> OnElementSelected;
        public event Action<T, int> OnElementClicked;
        public event Action<int> OnEmptySelected;
        public event Action<int> OnEmptyClicked;

        protected BoxDrawer<T> m_BoxDrawer;
        protected ResizableArray<T> m_Elements;

        public BoxDrawer<T> BoxDrawer => m_BoxDrawer;

        public ResizableArray<T> Elements => m_Elements;
        public override int ElementCount => m_Elements.Count;

        /// <summary>
        /// Get the element of the grid at index.
        /// </summary>
        /// <param name="index">The index.</param>
        /// <returns>The element.</returns>
        public T GetElementAt(int index)
        {
            return m_Elements[index];
        }

        /// <summary>
        /// Initialize the grid.
        /// </summary>
        public override void Initialize()
        {
            base.Initialize();

            m_Elements = new ResizableArray<T>();
            m_BoxDrawer = m_BoxDrawerBase as BoxDrawer<T>;
            if (m_BoxDrawer == null) {
                Debug.LogWarning($"Grid Box Drawer is null for {m_ParentPanel}.");
            }
            m_BoxDrawer.Initialize();
        }

        /// <summary>
        /// Try and get an element at the index provided.
        /// </summary>
        /// <param name="index">The index.</param>
        /// <param name="element">The element output.</param>
        /// <returns>True if it exists.</returns>
        protected virtual bool TryGetElementAt(int index, out T element)
        {
            if (m_Elements.Count <= StartIndex + index) {
                element = default;
                return false;
            }

            element = GetElementAt(StartIndex + index);
            return true;
        }

        /// <summary>
        /// Select the box at index.
        /// </summary>
        /// <param name="index">The index.</param>
        protected override void BoxSelected(int index)
        {
            m_BoxDrawer.Select(index);

            if (TryGetElementAt(index, out var element)) {
                OnElementSelected?.Invoke(element, index);
                return;
            }

            OnEmptySelected?.Invoke(index);
        }

        /// <summary>
        /// Click the box at the index.
        /// </summary>
        /// <param name="index">The index.</param>
        protected override void BoxClicked(int index)
        {
            m_BoxDrawer.Click(index);

            if (m_Elements.Count <= StartIndex + index) {
                OnEmptyClicked?.Invoke(index);
                return;
            }

            var selectedItemAmount = GetElementAt(StartIndex + index);

            OnElementClicked?.Invoke(selectedItemAmount, index);
        }

        /// <summary>
        /// Draw the box using the box drawer.
        /// </summary>
        protected override void DrawInternal()
        {
            var startIndex = StartIndex;
            var endIndex = EndIndex;

            m_BoxDrawer.DrawBoxes(startIndex, endIndex, m_Elements);

            var selectedButton = m_GridEventSystem.GetSelectedButton();
            if (selectedButton != null) { selectedButton.Select(); }
        }

        /// <summary>
        /// Set the elements that should be drawn
        /// </summary>
        /// <param name="elements">The elements.</param>
        public virtual void SetElements(ResizableArray<T> elements)
        {
            m_Elements = elements;
            ElementsUpdated();
        }

    }
}