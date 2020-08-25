/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay
{
    using Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid.ItemBoxes;
    using UnityEngine;
    using UnityEngine.UI;

    /// <summary>
    /// The box Ui parent with reference to a button.
    /// </summary>
    public class ButtonBoxObjectParent : BoxObjectParent
    {
        [Tooltip("The selectable button.")]
        [SerializeField] protected Selectable m_Button;

        public Selectable Button => m_Button;

        /// <summary>
        /// Set the box child.
        /// </summary>
        /// <param name="child">The child box.</param>
        public override void SetChild(BoxObject child)
        {
            m_Child = child;
            m_Button.targetGraphic = child != null ? child.TargetGraphic : null;
        }
    }
}