/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.Save
{
    using Opsive.UltimateInventorySystem.SaveSystem;
    using Opsive.UltimateInventorySystem.UI.BoxDisplay;
    using UnityEngine;

    /// <summary>
    /// A box drawer used to draw save boxes.
    /// </summary>
    public class SaveBoxDrawer : BoxDrawer<SaveData>
    {
        [Tooltip("The save box prefab.")]
        [SerializeField] protected GameObject m_SaveBoxPrefab;

        /// <summary>
        /// Get the box prefab for a save data.
        /// </summary>
        /// <param name="saveData">The save data.</param>
        /// <returns>The box prefab.</returns>
        public override GameObject GetBoxPrefabFor(SaveData saveData)
        {
            return m_SaveBoxPrefab;
        }

        /// <summary>
        /// An event called before the box is drawn.
        /// </summary>
        /// <param name="index">The index.</param>
        /// <param name="boxObject">The box Ui.</param>
        /// <param name="element">The element.</param>
        protected override void BeforeDrawingBox(int index, BoxObject<SaveData> boxObject, SaveData element)
        {
            base.BeforeDrawingBox(index, boxObject, element);
            if (boxObject is SaveBoxObject saveBoxUI) { saveBoxUI.SetIndex(index); }
        }
    }
}