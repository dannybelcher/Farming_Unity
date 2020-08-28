using GameCreator.Behavior;
using Opsive.UltimateInventorySystem.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tree : Interactor
{
    public int hits;
    public int woodAmount;
    private bool readyToFall = false;
    //public Item woodtype;
    public void Chop()
    {
        hits--;
        AddWood(1);
        if (CheckForFall())
        {
            FallDown();
        }
    }
    public void FallDown()
    {
        Destroy(this.gameObject);
        AddWood(woodAmount);
    }
    public bool CheckForFall()
    {
        if (hits <= 0)
        {
            readyToFall = true;
        }
        return readyToFall;
    }
    public void AddWood(int i)
    {
        var myItemDefinition = InventorySystemManager.GetItemDefinition("Wood");
        var myItem = InventorySystemManager.CreateItem(myItemDefinition);
        var myItemInfo = new Opsive.UltimateInventorySystem.Core.DataStructures.ItemInfo((1, myItem));

        for(int j = 0; j < i; j++)
        farmer.inventory.AddItem(myItemInfo);
    }
    public void OnMouseDown()
    {
        Chop();
    }
}
