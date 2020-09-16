using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lure : MonoBehaviour
{
    public bool inWater;
    public bool hasFish;
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag.Equals("Water"))
        {
            inWater = true;
            this.GetComponent<Rigidbody>().isKinematic = true;
            hasFish = true;
        }
    }
}
