using GameCreator.Behavior;
using Opsive.UltimateInventorySystem.Core;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rock : Breakable
{
    private void Start()
    {
        base.Start();
        toolType = "Pickaxe";
        item = "Stone";
        level = 1;
    }
}
