using Opsive.UltimateInventorySystem.Core;
using Opsive.UltimateInventorySystem.ItemObjectActions;
using System.Collections;
using System.Collections.Generic;
using GameCreator.Core;
using UnityEngine;
using System.Dynamic;
using UnityEditor;

public class UseTool : ItemObjectAction
{
    private Trigger toolTrigger;
    private Farmer farmer;
    private string tool;
    private GameObject inputBlocker;
    private void Start()
    {
        farmer = GameObject.FindGameObjectWithTag("Player").GetComponent<Farmer>();
    }
    public override void Use(ItemObject itemObject, IItemObjectHandler itemObjectHandler)
    {
        tool = farmer.currentItem;
        inputBlocker = farmer.inputBlocker;

        if (tool.Equals("Hoe"))
            toolTrigger = GameObject.FindGameObjectWithTag("HoeTrigger").GetComponent<Trigger>();
        else if (tool.Equals("WateringCan"))
            toolTrigger = GameObject.FindGameObjectWithTag("WaterTrigger").GetComponent<Trigger>();
        else if (tool.Equals("Axe"))
            toolTrigger = GameObject.FindGameObjectWithTag("AxeTrigger").GetComponent<Trigger>();
        else if (tool.Equals("Pickaxe"))
            toolTrigger = GameObject.FindGameObjectWithTag("PickaxeTrigger").GetComponent<Trigger>();
        else if (tool.Equals("FishingRod"))
            toolTrigger = GameObject.FindGameObjectWithTag("FishingRodTrigger").GetComponent<Trigger>();
        else
            return;

        if (farmer.staminaCurrent == 0 && !inputBlocker.activeInHierarchy)
        {
            farmer.staminaCurrent -= farmer.toolLevel * 2;

            if (farmer.staminaCurrent < 0) farmer.staminaCurrent = 0;

            toolTrigger.Execute();

            if (farmer.interactor != null)
            {
                farmer.transform.LookAt(new Vector3(farmer.interactor.transform.position.x, farmer.transform.position.y, farmer.interactor.transform.position.z));
            }
        }
    }
    public int ToolLevel
    {
        get => farmer.toolLevel;
        set => farmer.toolLevel = value;
    }
}
