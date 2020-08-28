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
    //public Trigger trigger;
    private Farmer farmer;
    private ItemInfo itemInfo;
    private void Start()
    {
        farmer = GameObject.FindGameObjectWithTag("Player").GetComponent<Farmer>();
    }
    public override void Use(ItemObject itemObject, IItemObjectHandler itemObjectHandler)
    {
        //PLAY GAME CREATOR ANIMATION

        farmer.plantGrowthCycle = PlantGrowthCycle;
        itemInfo = itemObject.ItemInfo;
        if (farmer.interactor is Soil)
        {
            Soil soil = (Soil)farmer.interactor;

            if (farmer.interactor != null && !soil.hasPlant && soil.isTilled)
            {
                soil.PlantSoil();
                farmer.RemoveItem(itemInfo);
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
