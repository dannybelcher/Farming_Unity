/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid.ItemBoxes
{
    using Opsive.UltimateInventorySystem.UI.Interactables;
    using Opsive.UltimateInventorySystem.Utility;
    using UnityEngine;

    /// <summary>
    /// The item box button adds a button to a simple ItemBoxUI.
    /// </summary>
    public class ItemBoxButton : ItemBoxObject
    {
        [Tooltip("The item box action button.")]
        [SerializeField] protected ActionButton m_Button;

        public ActionButton Button => m_Button;

        /// <summary>
        /// Validate by getting the button.
        /// </summary>
        protected override void OnValidate()
        {
            base.OnValidate();
            if (OnValidateUtility.IsPrefab(this)) { return; }

            if (m_Button == null) { m_Button = GetComponentInChildren<ActionButton>(); }
        }
    }
}