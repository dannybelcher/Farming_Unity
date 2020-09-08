using Opsive.UltimateInventorySystem.Core.DataStructures;
using Opsive.UltimateInventorySystem.Core.InventoryCollections;
using UnityEngine;

public class Farmer : MonoBehaviour
{
    public Interactor interactor;
    public Inventory inventory;

    public GameObject[] plantGrowthCycle;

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
            if (currentItemFull.Contains("Seeds"))
            {
                currentItem = "Seed";
            }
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

    private void ResetValues()
    {
        plantGrowthCycle = null;
        currentItem = null;
    }
}
