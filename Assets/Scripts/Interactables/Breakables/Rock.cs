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
        level = 1;
        toolType.Add("Pickaxe");
        item = "Stone";
    }
}
