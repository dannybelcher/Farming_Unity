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
        toolLevel = 0;
        item = "Wood";
    }
}
