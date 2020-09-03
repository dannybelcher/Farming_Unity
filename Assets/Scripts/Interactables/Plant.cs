using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Plant : Breakable
{
    private void Start()
    {
        base.Start();
        level = 0;
        hits = 1;
    }
}
