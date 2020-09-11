using GameCreator.Behavior;
using Opsive.UltimateInventorySystem.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tree : Breakable
{
    private void Start()
    {
        base.Start();
        level = 1;
        exp = 1000;
        toolType.Add("Axe");
        item = "Wood";
    }
}
