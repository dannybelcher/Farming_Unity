/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.Hotbar
{
    using Opsive.Shared.Utility;
    using Opsive.UltimateInventorySystem.Core.DataStructures;
    using Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid.ItemBoxes;
    using UnityEngine;
    using UnityEngine.EventSystems;

    /// <summary>
    /// A hot bar item slot UI.
    /// </summary>
    public class HotbarItemSlotBox : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [Tooltip("The index within the hot item bar.")]
        [SerializeField] protected int m_Index;
        [Tooltip("The index text.")]
        [SerializeField] protected Text m_IndexText;
        [Tooltip("The item box.")]
        [SerializeField] protected ItemBoxObject m_ItemBoxObject;
        [Tooltip("Use the item assigned to this slot when clicked.")]
        [SerializeField] protected bool m_UseItemOnClick = true;

        protected ItemHotbar m_ItemHotbar;
        protected ItemInfo m_ItemInfo;

        public int Index => m_Index;
        public ItemInfo ItemInfo => m_ItemInfo;

        /// <summary>
        /// Assign the index to this element.
        /// </summary>
        /// <param name="index">The index.</param>
        public void Setup(ItemHotbar itemHotbar, int index)
        {
            AssignIndex(index);
            m_ItemHotbar = itemHotbar;
        }

        /// <summary>
        /// Assign the index to this element.
        /// </summary>
        /// <param name="index">The index.</param>
        public void AssignIndex(int index)
        {
            m_Index = index;
            m_IndexText.text = (m_Index + 1).ToString();
        }

        /// <summary>
        /// Set the item info.
        /// </summary>
        /// <param name="itemInfo">The item info.</param>
        public void SetItemInfo(ItemInfo itemInfo)
        {
            m_ItemInfo = itemInfo;
            UpdateUI();
        }

        /// <summary>
        /// Update the ui.
        /// </summary>
        public void UpdateUI()
        {
            m_IndexText.text = (m_Index + 1).ToString();
            if (m_ItemInfo.Item == null || RandomID.IsIDEmpty(m_ItemInfo.Item.ID)) {
                m_ItemInfo = default;
            }
            if (m_ItemInfo.Item != null) {
                m_ItemBoxObject.SetValue(m_ItemInfo);
            } else {
                m_ItemBoxObject.Clear();
            }
        }

        /// <summary>
        /// Select the item box when highlighting with the mouse.
        /// </summary>
        /// <param name="eventData">The event data.</param>
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (m_UseItemOnClick == false) { return; }
            m_ItemBoxObject.Select(true);
        }

        /// <summary>
        /// Deselect the item box when stop highlighting with the mouse.
        /// </summary>
        /// <param name="eventData">The event data.</param>
        public void OnPointerExit(PointerEventData eventData)
        {
            if (m_UseItemOnClick == false) { return; }
            m_ItemBoxObject.Select(false);
        }

        /// <summary>
        /// use the item when the hot bar item slot is clicked.
        /// </summary>
        /// <param name="eventData">The event data.</param>
        public void OnPointerClick(PointerEventData eventData)
        {
            if (m_UseItemOnClick == false) { return; }
            m_ItemHotbar.UseItem(m_ItemInfo);
            m_ItemBoxObject.Click();
        }
    }
}
