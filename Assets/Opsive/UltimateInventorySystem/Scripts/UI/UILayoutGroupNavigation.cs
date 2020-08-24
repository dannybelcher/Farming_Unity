/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI
{
    using Opsive.UltimateInventorySystem.Utility;
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>
    /// The UI layout navigation forces selectables in a grid to only move between each other. 
    /// </summary>
    public class UILayoutGroupNavigation : MonoBehaviour
    {
        [Tooltip("Disable the validation process.")]
        [SerializeField] protected bool m_Disabled = false;
        [Tooltip("Should the grid selection wrap.")]
        [SerializeField] protected bool m_GridWrap;

        private GridLayoutGroup m_GridLayoutGroup;
        private VerticalLayoutGroup m_VerticalLayout;
        private HorizontalLayoutGroup m_HorizontalLayout;

        /// <summary>
        /// Validate by setting the selectables movement references.
        /// </summary>
        private void OnValidate()
        {
            if (OnValidateUtility.IsPrefab(this)) { return; }
            RefreshNavigation();
        }

        /// <summary>
        /// Refresh the navigation by setting the selectables movement references.
        /// </summary>
        public void RefreshNavigation()
        {
            if (m_Disabled) { return; }
            if (m_GridLayoutGroup == null
                && m_VerticalLayout == null
                && m_HorizontalLayout == null) {
                m_GridLayoutGroup = GetComponent<GridLayoutGroup>();
                m_VerticalLayout = GetComponent<VerticalLayoutGroup>();
                m_HorizontalLayout = GetComponent<HorizontalLayoutGroup>();
            }

            if (m_GridLayoutGroup != null) {
                SetGridLayoutGroupNavigation(m_GridLayoutGroup);
                return;
            }

            if (m_VerticalLayout != null) {
                SetOneDimensionalNavigation(false);
                return;
            }

            if (m_HorizontalLayout != null) {
                SetOneDimensionalNavigation(true);
            }
        }

        /// <summary>
        /// Try to get the selectable at the index provided.
        /// </summary>
        /// <param name="index">The index.</param>
        /// <param name="selectable">The selectable output.</param>
        /// <returns>True if it exists.</returns>
        private bool TryGetSelectableChild(int index, out Selectable selectable)
        {
            if (index < 0 || index >= transform.childCount) {
                selectable = null;
                return false;
            }

            selectable = transform.GetChild(index).GetComponent<Selectable>();
            return selectable != null;
        }

        /// <summary>
        /// Set a single dimensional navigation Horizontal or vertical.
        /// </summary>
        /// <param name="horizontal">Horizontal or Vertical.</param>
        private void SetOneDimensionalNavigation(bool horizontal)
        {
            Selectable previous = null;
            for (int i = 0; i < transform.childCount; i++) {
                if (TryGetSelectableChild(i, out var selectable)) {
                    if (horizontal) {
                        previous = HorizontalNavigation(selectable, previous);
                    } else {
                        previous = VerticalNavigation(selectable, previous);
                    }

                }
            }
        }

        /// <summary>
        /// Vertical Navigation.
        /// </summary>
        /// <param name="selectable">The selectable.</param>
        /// <param name="previous">The previous selectable.</param>
        /// <returns>The new previous selectable.</returns>
        private static Selectable VerticalNavigation(Selectable selectable, Selectable previous)
        {
            var navigation = selectable.navigation;
            navigation.mode = Navigation.Mode.Explicit;
            navigation.selectOnUp = previous;
            navigation.selectOnDown = null;
            navigation.selectOnLeft = null;
            navigation.selectOnRight = null;

            selectable.navigation = navigation;

            if (previous != null) {
                var previousNavigation = previous.navigation;
                previousNavigation.selectOnDown = selectable;
                previous.navigation = previousNavigation;
            }

            previous = selectable;
            return previous;
        }

        /// <summary>
        /// Horizontal Navigation.
        /// </summary>
        /// <param name="selectable">The selectable.</param>
        /// <param name="previous">The previous selectable.</param>
        /// <returns>The new previous selectable.</returns>
        private static Selectable HorizontalNavigation(Selectable selectable, Selectable previous)
        {
            var navigation = selectable.navigation;
            navigation.mode = Navigation.Mode.Explicit;
            navigation.selectOnUp = null;
            navigation.selectOnDown = null;
            navigation.selectOnLeft = previous;
            navigation.selectOnRight = null;

            selectable.navigation = navigation;

            if (previous != null) {
                var previousNavigation = previous.navigation;
                previousNavigation.selectOnRight = selectable;
                previous.navigation = previousNavigation;
            }

            previous = selectable;
            return previous;
        }

        /// <summary>
        /// Set the grid layout group navigation.
        /// </summary>
        /// <param name="gridLayoutGroup">The grid layout group.</param>
        public void SetGridLayoutGroupNavigation(GridLayoutGroup gridLayoutGroup)
        {
            Vector2Int gridSize = Vector2Int.zero;

            if (gridLayoutGroup.constraint == GridLayoutGroup.Constraint.Flexible) {
                return;
            }

            if (gridLayoutGroup.constraint == GridLayoutGroup.Constraint.FixedColumnCount) {
                gridSize = new Vector2Int(gridLayoutGroup.constraintCount,
                    transform.childCount / gridLayoutGroup.constraintCount);
            }
            if (gridLayoutGroup.constraint == GridLayoutGroup.Constraint.FixedRowCount) {
                gridSize = new Vector2Int(transform.childCount / gridLayoutGroup.constraintCount,
                    gridLayoutGroup.constraintCount);
            }

            for (int i = 0; i < gridSize.y; i++) {
                for (int j = 0; j < gridSize.x; j++) {
                    if (TryGetSelectableChild(i * gridSize.x + j, out var selectable)) {

                        TryGetSelectableChild(i * gridSize.x + (j - 1), out var previousX);
                        if (!m_GridWrap && j == 0) { previousX = null; }

                        TryGetSelectableChild((i - 1) * gridSize.x + j, out var previousY);

                        var navigation = selectable.navigation;
                        navigation.mode = Navigation.Mode.Explicit;
                        navigation.selectOnUp = previousY;
                        navigation.selectOnDown = null;
                        navigation.selectOnLeft = previousX;
                        navigation.selectOnRight = null;

                        selectable.navigation = navigation;

                        if (previousX != null) {
                            var previousNavigation = previousX.navigation;
                            previousNavigation.selectOnRight = selectable;
                            previousX.navigation = previousNavigation;
                        }

                        if (previousY != null) {
                            var previousNavigation = previousY.navigation;
                            previousNavigation.selectOnDown = selectable;
                            previousY.navigation = previousNavigation;
                        }
                    }
                }
            }
        }
    }
}
