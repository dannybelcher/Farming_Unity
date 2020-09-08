using GameCreator.Core;
using UnityEngine;
using Opsive.UltimateInventorySystem.Core;
using Opsive.UltimateInventorySystem.ItemObjectActions;

public class UseTool : ItemObjectAction
{
    private Trigger toolTrigger;
    private Farmer farmer;
    private string tool;
    private void Start()
    {
        farmer = GameObject.FindGameObjectWithTag("Player").GetComponent<Farmer>();
    }
    public override void Use(ItemObject itemObject, IItemObjectHandler itemObjectHandler)
    {
        tool = farmer.currentItem;
        farmer.currentItemInfo = itemObject.ItemInfo;

        if (tool.Equals("Hoe"))
            toolTrigger = GameObject.FindGameObjectWithTag("HoeTrigger").GetComponent<Trigger>();
        if (tool.Equals("WateringCan"))
            toolTrigger = GameObject.FindGameObjectWithTag("WaterTrigger").GetComponent<Trigger>();
        if (tool.Equals("Axe"))
            toolTrigger = GameObject.FindGameObjectWithTag("AxeTrigger").GetComponent<Trigger>();
        if (tool.Equals("Pickaxe"))
            toolTrigger = GameObject.FindGameObjectWithTag("PickaxeTrigger").GetComponent<Trigger>();
        if (tool.Equals("FishingRod"))
            toolTrigger = GameObject.FindGameObjectWithTag("FishingRodTrigger").GetComponent<Trigger>();
        if(tool.Equals("Seed"))
            toolTrigger = GameObject.FindGameObjectWithTag("SeedTrigger").GetComponent<Trigger>();

        toolTrigger.Execute();
    } 

    public string Tool
    {
        get => farmer.currentItem;
        set => farmer.currentItem = value;
    }
    public int ToolLevel
    {
        get => farmer.toolLevel;
        set => farmer.toolLevel = value;
    }
    public GameObject[] PlantGrowthCycle
    {
        get => farmer.plantGrowthCycle;
        set => farmer.plantGrowthCycle = value;
    }
}
