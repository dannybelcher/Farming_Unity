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
    public int exp;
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
        farmer.AddItem(this.item, itemAmount);
        farmer.loggingExp += exp;
    }
    public bool CheckForBreak()
    {
        if (hits <= 0)
        {
            readyToBreak = true;
        }
        return readyToBreak;
    }
    public new void OnMouseDown()
    {
        if (toolType.Contains(farmer.currentItem))
        {
            base.OnMouseDown();

            if (Vector3.Distance(farmer.transform.position, this.transform.position) <= maxDist)
            {
                if (farmer.toolLevel >= level)
                {
                    if (farmer.staminaCurrent > 0)
                    {
                        Hit(farmer.toolLevel);
                    }
                }
            }
        }
    }
}
