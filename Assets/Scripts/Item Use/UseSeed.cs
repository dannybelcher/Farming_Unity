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
        toolTrigger = GameObject.FindGameObjectWithTag("SeedTrigger").GetComponent<Trigger>();
    }
    public override void Use(ItemObject itemObject, IItemObjectHandler itemObjectHandler)
    {
        farmer.plantGrowthCycle = plantGrowthCycle;
        itemInfo = itemObject.ItemInfo;
        if (farmer.interactor is Soil)
        {
            farmer.transform.LookAt(new Vector3(farmer.interactor.transform.position.x, farmer.transform.position.y, farmer.interactor.transform.position.z));

            Soil soil = (Soil) farmer.interactor;

            if (!soil.hasPlant && soil.isTilled)
            {
                soil.PlantSoil();
                farmer.RemoveItem(itemInfo);

                toolTrigger.Execute();
            }
        }
            farmer.plantGrowthCycle = null;
    }

    public GameObject[] PlantGrowthCycle
    {
        get => plantGrowthCycle;
        set => plantGrowthCycle = value;
    }
}
