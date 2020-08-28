using Opsive.UltimateInventorySystem.Core.DataStructures;
using Opsive.UltimateInventorySystem.Core.InventoryCollections;
using UnityEngine;

public class Farmer : MonoBehaviour
{
    public Soil currentGround;
    public Tree currentTree;
    //tree class
    //rock class

    public Inventory inventory;

    public GameObject[] plantGrowthCycle;

    public Animator anim;
    public AnimationClip hoeClip;
    public AnimationClip waterClip;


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
    }
}
