using Opsive.UltimateInventorySystem.Core;
using Opsive.UltimateInventorySystem.ItemObjectActions;
using System.Collections;
using System.Collections.Generic;
using GameCreator.Core;
using UnityEngine;
using Opsive.UltimateInventorySystem.Core.InventoryCollections;
using Opsive.UltimateInventorySystem.Core.DataStructures;

public class UseSeed : ItemObjectAction
{
    public GameObject[] plantGrowthCycle;
    public Trigger toolTrigger;
    private Farmer farmer;
    private ItemInfo itemInfo;
    private void Start()
    {
        farmer = GameObject.FindGameObjectWithTag("Player").GetComponent<Farmer>();
        farmer.currentItem = "Seed";
        toolTrigger = GameObject.FindGameObjectWithTag("SeedTrigger").GetComponent<Trigger>();
    }
    public override void Use(ItemObject itemObject, IItemObjectHandler itemObjectHandler)
    {
        farmer.currentItemInfo = itemObject.ItemInfo;
        toolTrigger.Execute();
    }

    public GameObject[] PlantGrowthCycle
    {
        get => farmer.plantGrowthCycle;
        set => farmer.plantGrowthCycle = value;
    }
}
