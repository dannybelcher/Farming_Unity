using cakeslice;
using GameCreator.Behavior;
using JetBrains.Annotations;
using Opsive.UltimateInventorySystem.Core.InventoryCollections;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Interactor : MonoBehaviour
{
    public Farmer farmer;
    public float maxDist = 2f;//UPGRADE DISTANCE 

    public bool canBeOutlined;
    public void Start()
    {
        farmer = GameObject.FindGameObjectWithTag("Player").GetComponent<Farmer>();
                gameObject.GetComponent<Outline>().enabled = false;
        canBeOutlined = true;
    }
    public void OnMouseOver()
    {
        if (Vector3.Distance(farmer.transform.position, this.transform.position) <= maxDist && canBeOutlined)
        {
            farmer.interactor = this;
            gameObject.GetComponent<Outline>().enabled = true;
        }
    }
    public void OnMouseExit()
    {
        farmer.interactor = null;
        gameObject.GetComponent<Outline>().enabled = false;
    }
    //on mouse hover show info about item/tree/person
}