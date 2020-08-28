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

    private Soil soil;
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
        if (farmer.currentGround != null)
        {
            farmer.transform.LookAt(new Vector3(farmer.currentGround.transform.position.x, farmer.transform.position.y, farmer.currentGround.transform.position.z));
            if (tool.Equals("Hoe"))
            {
                farmer.currentGround.TillSoil();
                hoeTrigger.Execute();//sets active animation and blocks raycast
            }
            if (tool.Equals("WateringCan"))
            {
                if (farmer.currentGround != null && farmer.currentGround.isTilled && !farmer.currentGround.isWatered)
                {
                    farmer.currentGround.WaterSoil();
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
