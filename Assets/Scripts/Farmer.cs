using Opsive.UltimateInventorySystem.Core.DataStructures;
using Opsive.UltimateInventorySystem.Core.InventoryCollections;
using UnityEngine;

public class Farmer : MonoBehaviour
{
    public Soil currentGround;
    public Inventory inventory;

    public GameObject[] plantGrowthCycle;

    private void Start()
    {
        inventory = this.gameObject.GetComponent<Inventory>();
    }
    public void RemoveItem(ItemInfo itemInfo)
    {
        ItemCollection equipped = inventory.GetItemCollection("Equipped");
        if (inventory.HasItem(itemInfo) && inventory.GetItemAmount(itemInfo.Item) > 1)
        {
            Debug.Log(inventory.HasItem(itemInfo));
            inventory.RemoveItem(itemInfo);
        }
        else if (equipped.HasItem(itemInfo))
        {
            Debug.Log(equipped.HasItem(itemInfo));
            equipped.RemoveItem(itemInfo);
        }
    }

    private void ResetValues()
    {
        plantGrowthCycle = null;
    }
}
