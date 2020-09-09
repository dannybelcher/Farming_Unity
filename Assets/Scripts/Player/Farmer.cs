using Opsive.UltimateInventorySystem.Core;
using Opsive.UltimateInventorySystem.Core.DataStructures;
using Opsive.UltimateInventorySystem.Core.InventoryCollections;
using UnityEngine;

public class Farmer : MonoBehaviour
{
    public Interactor interactor;
    public Inventory inventory;


    //current plant data
    public GameObject[] plantGrowthCycle;
    public string finalCrop;
    public bool multipleHarvests;
    public int plantsPerHarvest;
    public int totalDays;

    public float interactionDist;

    public string currentItem;
    public string currentItemFull;

    public int toolLevel;
    private void Start()
    {
        inventory = GetComponentInChildren<Inventory>();
    }
    private void Update()
    {
        ItemSlotCollection equipped = (ItemSlotCollection)inventory.GetItemCollection("Equipped");

        if (equipped.GetItemAtSlot(0) != null)
        {
            currentItemFull = equipped.GetItemAtSlot(0).name;

            if (currentItemFull.Contains("Hoe"))
            {
                currentItem = "Hoe";
            }
            if (currentItemFull.Contains("Axe"))
            {
                currentItem = "Axe";
            }
            if (currentItemFull.Contains("Watering Can"))
            {
                currentItem = "WateringCan";
            }
            if (currentItemFull.Contains("Pickaxe"))
            {
                currentItem = "Pickaxe";
            }
            if (currentItemFull.Contains("Scythe"))
            {
                currentItem = "Scythe";
            }
            if (currentItemFull.Contains("Seeds"))
            {
                currentItem = "Seed";
            }
        }
        else
        {
            currentItemFull = "";
            currentItem = "";
        }
    }
    public void RemoveItem(ItemInfo itemInfo)
    {
        ItemCollection equipped = inventory.GetItemCollection("Equipped");

        if (inventory.HasItem(itemInfo) && inventory.GetItemAmount(itemInfo.Item) > 1)
        {
            inventory.RemoveItem(itemInfo);
        }
        else if (equipped.HasItem(itemInfo))
        {
            equipped.RemoveItem(itemInfo);
        }
    }
    public void AddItem(string itemName, int i)
    {
        var myItemDefinition = InventorySystemManager.GetItemDefinition(itemName);
        var myItem = InventorySystemManager.CreateItem(myItemDefinition);
        var myItemInfo = new Opsive.UltimateInventorySystem.Core.DataStructures.ItemInfo((1, myItem));

        for (int j = 0; j < i; j++)
            inventory.AddItem(myItemInfo);
    }
    private void ResetValues()
    {
        plantGrowthCycle = null;
        currentItem = null;
    }
}
