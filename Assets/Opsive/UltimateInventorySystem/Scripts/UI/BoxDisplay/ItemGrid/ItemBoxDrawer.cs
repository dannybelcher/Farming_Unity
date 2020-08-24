/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.UI.BoxDisplay.ItemGrid
{
    using Opsive.UltimateInventorySystem.Core.DataStructures;
    using Opsive.UltimateInventorySystem.UI.DataContainers;
    using UnityEngine;

    /// <summary>
    /// Item box drawer is used to draw item Boxes.
    /// </summary>
    public class ItemBoxDrawer : BoxDrawer<ItemInfo>
    {

        [Tooltip("The item boxes for each itemCategory.")]
        [SerializeField] protected CategoryItemBoxSet m_CategoryItemBoxSet;

        public CategoryItemBoxSet CategoryItemBoxSet {
            get => m_CategoryItemBoxSet;
            set => m_CategoryItemBoxSet = value;
        }

        /// <summary>
        /// Get the Box prefab for the item specified.
        /// </summary>
        /// <param name="itemInfo">The item info.</param>
        /// <returns>The box prefab game object.</returns>
        public override GameObject GetBoxPrefabFor(ItemInfo itemInfo)
        {
            return m_CategoryItemBoxSet.FindItemBoxUIPrefabForItem(itemInfo.Item);
        }

    }
}
