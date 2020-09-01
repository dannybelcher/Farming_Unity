using GameCreator.Behavior;
using Opsive.UltimateInventorySystem.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rock : Interactor
{
    public int hits;
    public int rockAmount;
    private bool readyToBreak = false;

    public void Mine(int i = 1)
    {
        hits = hits - i;

        if (CheckForBreak())
        {
            BreakRock();
            return;
        }
    }
    public void BreakRock()
    {
        transform.Translate(Vector3.down * 100);
        Destroy(gameObject);
        AddWood(rockAmount);
    }
    public bool CheckForBreak()
    {
        if (hits <= 0)
        {
            readyToBreak = true;
        }
        return readyToBreak;
    }
    public void AddWood(int i)
    {
        var myItemDefinition = InventorySystemManager.GetItemDefinition("Stone");
        var myItem = InventorySystemManager.CreateItem(myItemDefinition);
        var myItemInfo = new Opsive.UltimateInventorySystem.Core.DataStructures.ItemInfo((1, myItem));

        for(int j = 0; j < i; j++)
        farmer.inventory.AddItem(myItemInfo);
    }
}
