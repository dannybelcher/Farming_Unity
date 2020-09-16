using Opsive.UltimateInventorySystem.Core;
using Opsive.UltimateInventorySystem.Core.DataStructures;
using Opsive.UltimateInventorySystem.Core.InventoryCollections;
using UnityEngine;

public class Farmer : MonoBehaviour
{
    public Interactor interactor;
    public Inventory inventory;
    public GameObject inputBlocker;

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

    private int[] level = { 0, 250, 750, 1500, 2500, 3750, 5250, 7000, 9000, 11250, 15000 };

    public float health;
    public float stamina;

    public float healthCurrent;
    public float staminaCurrent;

    public int farming;
    public int farmingExp;

    public int logging;
    public int loggingExp;
    public int mining;
    public int miningExp;
    public int fishing;
    public int fishingExp;

    public int attack;
    public int defense;

    
    private void Start()
    {
        inventory = GetComponentInChildren<Inventory>();
    }
    private void Update()
    {
        GetLevels();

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
            if (currentItemFull.Contains("Fishing Rod"))
            {
                currentItem = "Fishing Rod";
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
    public int CalculateLevel(int experience)
    {
        int currentLevel = 0;
        int levelsGained = 0;

        for (int i = 0; i < level.Length; i++)
        {
            if (experience >= level[i])
            {
                currentLevel = i;
                levelsGained++;
            }
        }
        return currentLevel;
    }
    public void GetLevels()
    {
        farming = CalculateLevel(farmingExp);

        logging = CalculateLevel(loggingExp);
        mining  = CalculateLevel(miningExp);

        fishing = CalculateLevel(farmingExp);

    }
    
}

