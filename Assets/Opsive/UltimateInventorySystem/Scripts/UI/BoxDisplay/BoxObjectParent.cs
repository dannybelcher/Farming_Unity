/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay
{
    using UnityEngine;

    /// <summary>
    /// Box Ui parent.
    /// </summary>
    public class BoxObjectParent : MonoBehaviour
    {
        [Tooltip("The child of the Box UI parent.")]
        [SerializeField] protected BoxObject m_Child;

        public BoxObject Child => m_Child;

        /// <summary>
        /// Set the child box.
        /// </summary>
        /// <param name="child">The child box.</param>
        public virtual void SetChild(BoxObject child)
        {
            m_Child = child;
        }
    }
}