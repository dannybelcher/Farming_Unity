using Opsive.UltimateInventorySystem.Core;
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
<<<<<<< HEAD
<<<<<<< HEAD
<<<<<<< HEAD

    public ItemInfo currentItemInfo;
=======
>>>>>>> parent of 626dd8cb... fix plantable objects
=======
>>>>>>> parent of 626dd8cb... fix plantable objects
=======
>>>>>>> parent of 626dd8cb... fix plantable objects
    public int toolLevel;
    private void Start()
    {
        inventory = GetComponentInChildren<Inventory>();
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
