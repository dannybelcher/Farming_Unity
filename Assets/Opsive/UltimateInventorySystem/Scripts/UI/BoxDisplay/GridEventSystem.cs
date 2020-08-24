/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay
{
    using Opsive.UltimateInventorySystem.UI.Interactables;
    using System;
    using UnityEngine;
    using UnityEngine.EventSystems;

    /// <summary>
    /// The grid event system is used to listen to any event that occur on a grid.
    /// </summary>
    public class GridEventSystem : MonoBehaviour
    {
        public event Action<int> OnGridElementSelectedE;
        public event Action<int> OnGridElementClickE;
        public event Action OnUnavailableNavigationRight;
        public event Action OnUnavailableNavigationLeft;
        public event Action OnUnavailableNavigationUp;
        public event Action OnUnavailableNavigationDown;

        [Tooltip("The grid button prefab. Requires the CustomButton component.")]
        [SerializeField] protected GameObject m_ButtonPrefab;
        [Tooltip("Content Transform containing the grid elements.")]
        [SerializeField] protected Transform m_Content;

        protected ActionButton[] m_Buttons;
        protected Vector2Int m_GridSize;

        protected int m_GridSizeCount;
        [System.NonSerialized] protected bool m_Initialized;

        /// <summary>
        /// Initialize the grid buttons and the event listeners.
        /// </summary>
        /// <param name="gridSize">The grid size.</param>
        public void Initialize(Vector2Int gridSize)
        {
            if (m_Initialized) { return; }

            if (m_Content == null) { m_Content = transform; }

            m_GridSize = gridSize;
            m_GridSizeCount = m_GridSize.x * m_GridSize.y;

            m_Buttons = new ActionButton[m_GridSizeCount];

            for (int i = 0; i < m_Buttons.Length; i++) {
                if (i >= m_Content.childCount) {
                    m_Buttons[i] = Instantiate(m_ButtonPrefab, m_Content).GetComponent<ActionButton>();
                } else {
                    m_Buttons[i] = m_Content.GetChild(i).GetComponent<ActionButton>();
                }

                var localIndex = i;
                m_Buttons[i].OnSubmitE += () => ClickedButton(localIndex);
                m_Buttons[i].OnSelectE += () => SelectedButton(localIndex);
                m_Buttons[i].OnMoveE += (eventData, moved) => OnMove(eventData, moved, localIndex);
            }

            for (int i = m_Buttons.Length; i < m_Content.childCount; i++) {
                m_Content.GetChild(i).gameObject.SetActive(false);
            }

            m_Initialized = true;
        }

        /// <summary>
        /// Spawn the buttons in the editor.
        /// </summary>
        /// <param name="gridSize">The grid size.</param>
        public void SpawnButtons(Vector2Int gridSize)
        {
            var buttonsCount = gridSize.x * gridSize.y;

            for (int i = 0; i < buttonsCount; i++) {
                if (i >= m_Content.childCount) {
                    Instantiate(m_ButtonPrefab, m_Content).GetComponent<ActionButton>();
                } else {
                    var button = m_Content.GetChild(i).GetComponent<ActionButton>();
                    if (button != null) {
                        button.gameObject.SetActive(true);
                        continue;
                    }

                    Instantiate(m_ButtonPrefab, m_Content).GetComponent<ActionButton>();
                    m_Content.GetChild(i).SetAsLastSibling();
                }
            }

            for (int i = m_Content.childCount - 1; i >= buttonsCount; i--) {
                m_Content.GetChild(i).gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// A button was clicked.
        /// </summary>
        /// <param name="index">The button index.</param>
        private void ClickedButton(int index)
        {
            OnGridElementClickE?.Invoke(index);
        }

        /// <summary>
        /// A button was selected.
        /// </summary>
        /// <param name="index">The button index.</param>
        private void SelectedButton(int index)
        {
            OnGridElementSelectedE?.Invoke(index);
        }

        /// <summary>
        /// A move event when going from one selectable to another.
        /// </summary>
        /// <param name="eventData">The eventData.</param>
        /// <param name="moved">Did ite move successfully.</param>
        /// <param name="index">The button index.</param>
        private void OnMove(AxisEventData eventData, bool moved, int index)
        {
            switch (eventData.moveDir) {
                case MoveDirection.Left:
                    if (!moved) { OnUnavailableNavigationLeft?.Invoke(); }
                    break;
                case MoveDirection.Up:
                    if (!moved) { OnUnavailableNavigationUp?.Invoke(); }
                    break;
                case MoveDirection.Right:
                    if (!moved) { OnUnavailableNavigationRight?.Invoke(); }
                    break;
                case MoveDirection.Down:
                    if (!moved) { OnUnavailableNavigationDown?.Invoke(); }
                    break;
            }
        }

        /// <summary>
        /// Select the button.
        /// </summary>
        /// <param name="index">The button index.</param>
        public void SelectButton(int index)
        {
            if (index < 0 || index >= m_Buttons.Length) { return; }
            m_Buttons[index].Select();
            //Button.Select does not call the OnSelect event. Therefore we need to make this call.
            SelectedButton(index);
        }

        /// <summary>
        /// Get the button.
        /// </summary>
        /// <param name="index">The button index.</param>
        /// <returns>The button.</returns>
        public ActionButton GetButton(int index)
        {
            return m_Buttons[index];
        }

        /// <summary>
        /// Select the first or last button in a row. 
        /// </summary>
        /// <param name="last">The last or first button.</param>
        public void SelectRowButton(bool last)
        {
            var selectedButton = GetSelectedButtonIndex();
            if (selectedButton == -1) { selectedButton = 0; }
            var row = selectedButton / m_GridSize.x;

            if (last) {
                m_Buttons[(m_GridSize.x - 1) + row * m_GridSize.x].Select();
            } else {
                m_Buttons[row * m_GridSize.x].Select();
            }
        }

        /// <summary>
        /// Select the first or last button in a column. 
        /// </summary>
        /// <param name="last">last or first.</param>
        public void SelectColumnButton(bool last)
        {
            var col = GetSelectedButtonIndex() / m_GridSize.y;

            if (last) {
                m_Buttons[(m_GridSize.y - 1) + col * m_GridSize.y].Select();
            } else {
                m_Buttons[col * m_GridSize.y].Select();
            }
        }

        /// <summary>
        /// Get the selected button index.
        /// </summary>
        /// <returns>The button index.</returns>
        protected int GetSelectedButtonIndex()
        {
            for (int i = 0; i < m_Buttons.Length; i++) {
                if (EventSystem.current.currentSelectedGameObject == m_Buttons[i].gameObject) { return i; }
            }

            return -1;
        }

        /// <summary>
        /// Get the selected Button.
        /// </summary>
        /// <returns>The selected button.</returns>
        public ActionButton GetSelectedButton()
        {
            var index = GetSelectedButtonIndex();
            if (index < 0 || index >= m_Buttons.Length) { return null; }

            return m_Buttons[index];
        }
    }
}
