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
    private int toolLevel;
    private void Start()
    {
        farmer = GameObject.FindGameObjectWithTag("Player").GetComponent<Farmer>();
    }
    public override void Use(ItemObject itemObject, IItemObjectHandler itemObjectHandler)
    {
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

        if (farmer.interactor != null)
        {
            farmer.transform.LookAt(new Vector3(farmer.interactor.transform.position.x, farmer.transform.position.y, farmer.interactor.transform.position.z));

            if (farmer.interactor is Soil)
            {
                Soil soil = (Soil) farmer.interactor;
                
                if (tool.Equals("Hoe"))
                {
                    if(!soil.isTilled)
                    {
                        soil.TillSoil();
                    }
                }
                if (tool.Equals("WateringCan"))
                {
                    if (soil.isTilled)
                    {
                        soil.WaterSoil();
                    }
                }
            }
            if (farmer.interactor is Tree)
            {
                Tree tree = (Tree) farmer.interactor;

                if (tool.Equals("Axe"))
                {
                    if (toolLevel >= tree.level)
                    {
                        tree.Hit(1);
                    }
                }
            }
            if (farmer.interactor is Rock)
            {
                Rock rock = (Rock) farmer.interactor;

                if (tool.Equals("Pickaxe"))
                {
                    if (toolLevel >= rock.level)
                    {
                        rock.Hit(1);
                    }
                }
            }
        }
        toolTrigger.Execute();
    }
    public string Tool
    {
        get => tool;
        set => tool = value;
    }
    public int ToolLevel
    {
        get => toolLevel;
        set => toolLevel = value;
    }
}
