namespace Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid
{
    using Opsive.UltimateInventorySystem.Core.DataStructures;
    using UnityEngine;

    public class InventoryGridElementPanelPlacer : MonoBehaviour
    {
        [Tooltip("The transform to place next to the item box selected/clicked.")]
        [SerializeField] protected RectTransform m_PanelToPlace;
        [Tooltip("The inventory grid to monitor.")]
        [SerializeField] protected InventoryGrid m_InventoryGrid;
        [Tooltip("Set the anchor position of the panel each time it is placed.")]
        [SerializeField] protected bool m_SetAnchorPosition = false;
        [Tooltip("The anchor position of the panel to place (Only used if the SetAnchorPosition is true).")]
        [SerializeField] protected Vector2 m_AnchorPosition = new Vector2(0, 0.5f);
        [Tooltip("The offset compared to the item box anchor, 0|0 is the box center. 0.5|0.5 is top right.")]
        [SerializeField] protected Vector2 m_AnchorOffset = new Vector2(0.5f, 0.5f);
        [Tooltip("move the panel so that it fits inside the panel bounds (keep null if the panel is unbound).")]
        [SerializeField] protected RectTransform m_PanelBounds;
        [Tooltip("Place the panel next to the box when clicked.")]
        [SerializeField] protected bool m_PlaceOnClick;
        [Tooltip("Activate/Deactivate the panel when clicked.")]
        [SerializeField] protected bool m_ShowOnClick;
        [Tooltip("Place the panel next to the box when selected.")]
        [SerializeField] protected bool m_PlaceOnSelect;
        [Tooltip("Activate/Deactivate the panel when selected.")]
        [SerializeField] protected bool m_ShowOnSelect;

        protected Vector3[] m_BoundCorner;

        /// <summary>
        /// Listen to the grid events.
        /// </summary>
        private void Awake()
        {
            if (m_PanelBounds != null) {
                m_BoundCorner = new Vector3[4];
                //Get the world corners bottom-left -> top-left -> top-right -> bottom-right.
                m_PanelBounds.GetWorldCorners(m_BoundCorner);
            }

            m_InventoryGrid.OnItemClicked += OnItemClicked;
            m_InventoryGrid.OnEmptySelected += (index) =>
            {
                m_PanelToPlace.gameObject.SetActive(false);
            };

            m_InventoryGrid.OnElementSelected += OnItemSelected;
            m_InventoryGrid.OnEmptySelected += (index) =>
            {
                m_PanelToPlace.gameObject.SetActive(false);
            };
        }

        /// <summary>
        /// An item was clicked.
        /// </summary>
        /// <param name="itemInfo">The item info.</param>
        /// <param name="boxIndex">The box index.</param>
        private void OnItemClicked(ItemInfo itemInfo, int boxIndex)
        {
            m_PanelToPlace.gameObject.SetActive(m_ShowOnClick);

            if (m_PlaceOnClick) {
                var rectTransform = m_InventoryGrid.GetButton(boxIndex).transform as RectTransform;
                PlacePanel(rectTransform);
            }
        }

        /// <summary>
        /// The item was selected.
        /// </summary>
        /// <param name="itemInfo">The item info.</param>
        /// <param name="boxIndex">The box index.</param>
        private void OnItemSelected(ItemInfo itemInfo, int boxIndex)
        {
            m_PanelToPlace.gameObject.SetActive(m_ShowOnSelect);

            if (m_PlaceOnSelect) {
                var rectTransform = m_InventoryGrid.GetButton(boxIndex).transform as RectTransform;
                PlacePanel(rectTransform);
            }
        }

        /// <summary>
        /// Place the panel next to an item box.
        /// </summary>
        /// <param name="rectTransform">The rect transform.</param>
        private void PlacePanel(RectTransform rectTransform)
        {
            var newAnchor = m_SetAnchorPosition ? m_AnchorPosition : m_PanelToPlace.pivot;
            var newPosition = rectTransform.position;

            var positionOffset = new Vector2(
                rectTransform.sizeDelta.x * m_AnchorOffset.x,
                rectTransform.sizeDelta.y * m_AnchorOffset.y);

            if (m_BoundCorner != null) {

                var posRight = newPosition.x + positionOffset.x + m_PanelToPlace.sizeDelta.x * (1 - newAnchor.x);
                var posLeft = newPosition.x + positionOffset.x - m_PanelToPlace.sizeDelta.x * newAnchor.x;
                var posTop = newPosition.y + positionOffset.y + m_PanelToPlace.sizeDelta.y * (1 - newAnchor.y);
                var postBot = newPosition.y + positionOffset.y - m_PanelToPlace.sizeDelta.y * newAnchor.y;

                if (posRight > m_BoundCorner[2].x) {
                    newAnchor = new Vector2(1 - newAnchor.x, newAnchor.y);
                    positionOffset = new Vector2(-positionOffset.x, positionOffset.y);
                } else if (posLeft < m_BoundCorner[0].x) {
                    newAnchor = new Vector2(1 - newAnchor.x, newAnchor.y);
                    positionOffset = new Vector2(-positionOffset.x, positionOffset.y);
                }

                if (posTop > m_BoundCorner[2].y) {
                    newAnchor = new Vector2(newAnchor.x, 1 - newAnchor.y);
                    positionOffset = new Vector2(positionOffset.x, -positionOffset.y);
                } else if (postBot < m_BoundCorner[0].y) {
                    newAnchor = new Vector2(newAnchor.x, 1 - newAnchor.y);
                    positionOffset = new Vector2(positionOffset.x, -positionOffset.y);
                }
            }

            if (m_SetAnchorPosition) {
                m_PanelToPlace.anchorMax = newAnchor;
                m_PanelToPlace.anchorMin = newAnchor;
                m_PanelToPlace.pivot = newAnchor;
            }

            newPosition = new Vector3(
                newPosition.x + positionOffset.x,
                newPosition.y + positionOffset.y,
                newPosition.z);

            m_PanelToPlace.position = newPosition;
        }
    }
}