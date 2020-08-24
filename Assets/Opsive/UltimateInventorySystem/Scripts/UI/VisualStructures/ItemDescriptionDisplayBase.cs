/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.VisualStructures
{
    using Opsive.UltimateInventorySystem.Core.DataStructures;
    using UnityEngine;

    /// <summary>
    /// The base class for the item description component.
    /// </summary>
    public abstract class ItemDescriptionDisplayBase : MonoBehaviour
    {
        [Tooltip("The canvas group.")]
        [SerializeField] protected CanvasGroup m_Group;

        protected ItemInfo m_ItemInfo;
        protected bool m_IsInitialized;

        /// <summary>
        /// Initialize.
        /// </summary>
        protected virtual void Awake()
        {
            Initialize();
        }

        /// <summary>
        /// Initialize.
        /// </summary>
        public virtual void Initialize()
        {
            if (m_IsInitialized) { return; }
            Clear();
            m_IsInitialized = true;
        }

        /// <summary>
        /// Set the item.
        /// </summary>
        /// <param name="itemInfo">The item info.</param>
        public virtual void SetItem(ItemInfo itemInfo)
        {
            if (m_IsInitialized == false) { Initialize(); }
            m_ItemInfo = itemInfo;
            Draw();
        }

        /// <summary>
        /// Draw the description.
        /// </summary>
        public void Draw()
        {
            if (m_ItemInfo.Item == null) {
                Clear();
                return;
            }

            DrawInternal();
        }

        /// <summary>
        /// Draw the description.
        /// </summary>
        protected abstract void DrawInternal();

        /// <summary>
        /// Draw the description when the item is missing.
        /// </summary>
        public virtual void Clear()
        {
            m_ItemInfo = new ItemInfo();
            DrawEmptyInternal();
        }

        /// <summary>
        /// Draw the description when the item is missing.
        /// </summary>
        protected abstract void DrawEmptyInternal();

        /// <summary>
        /// Hide the description.
        /// </summary>
        /// <param name="hide">Hide or show.</param>
        public void Hide(bool hide)
        {
            m_Group.alpha = hide ? 0 : 1;
            m_Group.interactable = !hide;
            m_Group.blocksRaycasts = !hide;
        }

    }
}