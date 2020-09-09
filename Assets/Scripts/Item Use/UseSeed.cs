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
    public Trigger toolTrigger;
    private Farmer farmer;
    private void Start()
    {
        farmer = GameObject.FindGameObjectWithTag("Player").GetComponent<Farmer>();
        toolTrigger = GameObject.FindGameObjectWithTag("SeedTrigger").GetComponent<Trigger>();
    }
    public override void Use(ItemObject itemObject, IItemObjectHandler itemObjectHandler)
    {
        toolTrigger.Execute();
    }

    public GameObject[] PlantGrowthCycle
    {
        get => farmer.plantGrowthCycle;
        set => farmer.plantGrowthCycle = value;
    }
    public string FinalCrop
    {
        get => farmer.finalCrop;
        set => farmer.finalCrop = value;
    }
    public int PlantsPerHarvest
    {
        get => farmer.plantsPerHarvest;
        set => farmer.plantsPerHarvest = value;
    }      
    public int TotalDays
    {
        get => farmer.totalDays;
        set => farmer.totalDays = value;
    }   
    public bool MultipleHarvests
    {
        get => farmer.multipleHarvests;
        set => farmer.multipleHarvests = value;
    }
}
