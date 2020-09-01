using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class ClutterSpawn : MonoBehaviour
{
    int length;
    void Start()
    {
        length = transform.childCount;
        Debug.Log("Length: " + length);
        Spawn();
    }

    private void Spawn()
    {
        int rand = Random.Range(0, length);

        transform.GetChild(rand).gameObject.SetActive(true);
        Debug.Log(rand);
    }
}
