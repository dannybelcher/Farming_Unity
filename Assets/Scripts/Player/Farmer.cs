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
    public int toolLevel;
    private void Start()
    {
        inventory = GetComponentInChildren<Inventory>();
    }
    private void Update()
    {
        ItemSlotCollection equipped = (ItemSlotCollection)inventory.GetItemCollection("Equipped");

        if(equipped.GetItemAtSlot(0) != null)
        currentItem = equipped.GetItemAtSlot(0).name;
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
