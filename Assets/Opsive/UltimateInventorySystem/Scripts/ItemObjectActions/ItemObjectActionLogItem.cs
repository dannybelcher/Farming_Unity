/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.ItemObjectActions
{
    using Opsive.UltimateInventorySystem.Core;
    using Opsive.UltimateInventorySystem.Core.AttributeSystem;
    using UnityEngine;

    /// <summary>
    /// An item object action that log information about the item, used for debugging.
    /// </summary>
    public class ItemObjectActionLogItem : ItemObjectAction
    {
        /// <summary>
        /// Debug some information about the item.
        /// </summary>
        /// <param name="itemObject">The item Object.</param>
        /// <param name="itemObjectHandler">The item User.</param>
        public override void Use(ItemObject itemObject, IItemObjectHandler itemObjectHandler)
        {
            Debug.Log("Item handler: " + itemObjectHandler);
            Debug.Log("Item user: " + itemObjectHandler?.ItemUser);
            Debug.Log("Item : " + itemObject.Item);
            Debug.Log("Item attributes: " + AttributeCollection.AttributesToString((itemObject.Item.GetAttributeList(), 0)));
            Debug.Log("ItemDefinition attributes: " + AttributeCollection.AttributesToString((itemObject.Item.ItemDefinition.GetAttributeList(), 0)));
            Debug.Log("ItemCategory attributes: " + AttributeCollection.AttributesToString((itemObject.Item.Category.GetCategoryAttributeList(), 0)));
        }
    }
}