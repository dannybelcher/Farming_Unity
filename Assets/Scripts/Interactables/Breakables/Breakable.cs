using Opsive.UltimateInventorySystem.Core;
using System.Collections;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using UnityEngine;

public class Breakable : Interactor
{
    public int level;
    public int hits;
    public List<string> toolType;
    public int itemAmount;
    public string item;
    private bool readyToBreak = false;

    public void Hit(int i)
    {
        hits = hits - i;

        if (CheckForBreak())
        {
            Break();
            return;
        }
    }
    public void Break()
    {
        Destroy(this.gameObject);
        AddItem(this.item, itemAmount);
    }
    public bool CheckForBreak()
    {
        if (hits <= 0)
        {
            readyToBreak = true;
        }
        return readyToBreak;
    }
    public void AddItem(string itemName, int i)
    {
        var myItemDefinition = InventorySystemManager.GetItemDefinition(itemName);
        var myItem = InventorySystemManager.CreateItem(myItemDefinition);
        var myItemInfo = new Opsive.UltimateInventorySystem.Core.DataStructures.ItemInfo((1, myItem));

        for (int j = 0; j < i; j++)
            farmer.inventory.AddItem(myItemInfo);
    }
    public override void OnMouseDown()
    {
        if (Vector3.Distance(farmer.transform.position, this.transform.position) <= maxDist)
        {
            if (toolType.Contains(farmer.currentItem))
            {
                if (farmer.toolLevel >= level)
                {
                    Hit(farmer.toolLevel);
                }
            }
        }
    }
}
