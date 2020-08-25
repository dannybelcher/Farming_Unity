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
    //public Trigger trigger;
    private Farmer farmer;

    private Soil soil;
    private string tool;
    
    private void Start()
    {
        farmer = GameObject.FindGameObjectWithTag("Player").GetComponent<Farmer>();
    }
    public override void Use(ItemObject itemObject, IItemObjectHandler itemObjectHandler)
    {
        //PLAY GAME CREATOR ANIMATION
        if(tool.Equals("Hoe"))
        {
            if (farmer.currentGround != null && !farmer.currentGround.isTilled)
            {
                farmer.currentGround.TillSoil();
            }
        }
        if (tool.Equals("WateringCan"))
        { 
            if(farmer.currentGround != null && farmer.currentGround.isTilled && !farmer.currentGround.isWatered)
            {
                farmer.currentGround.WaterSoil();
            }
        }
    }
    public string Tool
    {
        get => tool;
        set => tool = value;
    }
}
