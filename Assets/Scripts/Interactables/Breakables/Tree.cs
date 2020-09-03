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
        toolType = "Axe";
        item = "Wood";
        level = 1;
    }
}
