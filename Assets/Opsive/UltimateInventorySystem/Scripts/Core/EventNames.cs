/// ---------------------------------------------
/// Ultimate Inventory System
/// Copyright (c) Opsive. All Rights Reserved.
/// https://www.opsive.com
/// ---------------------------------------------

namespace Opsive.UltimateInventorySystem.Core
{
    /// <summary>
    /// The event names are used by the event handler. The name syntax is defined as:
    /// c_TargetObjectType_EventDescription_Parameter1Type_Parameter2Type_...
    /// </summary>
    public static class EventNames
    {
        //The currency owner updated.
        public const string c_CurrencyOwner_OnUpdate = "CurrencyOwner_OnUpdate";
        //The currency collection updated.
        public const string c_CurrencyCollection_OnUpdate = "CurrencyCollection_OnUpdate";

        //The Equipper had item equipped or unequipped.
        public const string c_Equipper_OnChange = "Equipper_OnChange";

        //The interactable was interacted with by an interactor.
        public const string c_Interactable_OnInteract_IInteractor = "Interactable_OnInteract_IInteractor";
        //The interactable was selected by an interactor.
        public const string c_Interactable_OnSelect_IInteractor = "Interactable_OnSelect_IInteractor";
        //The interactable was deselected by an interactor.
        public const string c_Interactable_OnDeselect_IInteractor = "Interactable_OnDeselect_IInteractor";

        //The item collection was updated.
        public const string c_ItemCollection_OnUpdate = "ItemCollection_OnUpdate";

        //The item object had its item swapped out by a new one.
        public const string c_ItemObject_OnItemChanged = "ItemObject_OnItemChanged";

        //The inventory was updated.
        public const string c_Inventory_OnUpdate = "Inventory_OnUpdate";
        //The inventory had an item removed.
        public const string c_Inventory_OnRemove_ItemInfo = "Inventory_OnRemove_ItemInfo";
        //The ItemInfo is the origin of the amount being added and the ItemStack is the result of the add.
        public const string c_Inventory_OnAdd_ItemInfo_ItemStack = "Inventory_OnAdd_ItemInfo_ItemStack";
        //The inventory rejected an item from being added.
        public const string c_Inventory_OnRejected_ItemInfo = "Inventory_OnRejected_ItemInfo";
        //The inventory will forcibly remove an item.
        public const string c_Inventory_OnWillForceRemove_ItemInfo = "Inventory_OnWillForceRemove_ItemInfo";
        //The inventory forcibly removed an item.
        public const string c_Inventory_OnForceRemove_ItemInfo = "Inventory_OnForceRemove_ItemInfo";

        //An item is about to be bought bought in the shop by the inventory and the item needs to be added to the inventory.
        public const string c_InventoryGameObject_OnBuyAddItem_Shop_ItemInfo_ActionBoolSucces = "InventoryGameObject_OnBuyAddItem_Shop_ItemInfo_ActionBoolSucces";
        //An item is about the be sold to the shop by an inventory and the item need to be removed from the inventory.
        public const string c_InventoryGameObject_OnSellRemoveItem_Shop_ItemInfo_ActionBoolSucces = "InventoryGameObject_OnSellRemoveItem_Shop_ItemInfo_ActionBoolSucces";
        //An item was bought in the shop by the inventory.
        public const string c_InventoryGameObject_OnBuyComplete_Shop_ItemInfo = "InventoryGameObject_OnBuyComplete_Shop_ItemInfo";
        //An item was sold to the shop by an inventory.
        public const string c_InventoryGameObject_OnSellComplete_Shop_ItemInfo = "InventoryGameObject_OnSellComplete_Shop_ItemInfo";

        //The items used as ingredients need to be removed from the inventory before the craft output can be created.
        public const string c_InventoryGameObject_OnCraftRemoveItem_CraftingProecessor_ItemInfoListSlice_ActionBoolSucces = "InventoryGameObject_OnCraftRemoveItem_CraftingProecessor_ItemInfoListSlice_ActionBoolSucces";

        //The panel was opened or closed. The target game object is the panel owner assigned in the PanelManager.
        public const string c_GameObject_OnOpen_UIPanel_Bool = "GameObject_OnOpen_UIPanel_Bool";
        //The menu panel was opened or closed. The target game object is the panel owner assigned in the PanelManager.
        public const string c_GameObject_OnOpen_UIMenuPanel_Bool = "GameObject_OnOpen_UIMenuPanel_Bool";
    }
}

