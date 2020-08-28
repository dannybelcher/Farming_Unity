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
    private Trigger hoeTrigger;
    private Trigger waterTrigger;
    private Farmer farmer;
    private string tool;

    private bool canUse;
    private void Start()
    {
        hoeTrigger = GameObject.FindGameObjectWithTag("HoeTrigger").GetComponent<Trigger>();
        //waterTrigger = GameObject.FindGameObjectWithTag("WaterTrigger").GetComponent<Trigger>();
        farmer = GameObject.FindGameObjectWithTag("Player").GetComponent<Farmer>();
    }
    public override void Use(ItemObject itemObject, IItemObjectHandler itemObjectHandler)
    {
        if (farmer.interactor != null)
        {
            farmer.transform.LookAt(new Vector3(farmer.interactor.transform.position.x, farmer.transform.position.y, farmer.interactor.transform.position.z));

            if (farmer.interactor is Soil)
            {
                Soil soil = (Soil) farmer.interactor;
                
                if (tool.Equals("Hoe"))
                {
                    soil.TillSoil();
                    hoeTrigger.Execute();//sets active animation and blocks raycast
                }
                if (tool.Equals("WateringCan"))
                {
                    if (farmer.interactor != null && soil.isTilled && !soil.isWatered)
                    {
                        soil.WaterSoil();
                    }
                }
            }
        }
    }
    public string Tool
    {
        get => tool;
        set => tool = value;
    }
}
