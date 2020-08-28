using GameCreator.Behavior;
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
        //add 1 wood to inventory
        if (CheckForFall())
        {
            FallDown();
        }
    }
    public void FallDown()
    {
        Destroy(this.gameObject);
        //drop wood
        //add to inventory
    }
    public bool CheckForFall()
    {
        if (hits <= 0)
        {
            readyToFall = true;
        }
        return readyToFall;
    }
    public void OnMouseDown()
    {
        Chop();
    }
}
