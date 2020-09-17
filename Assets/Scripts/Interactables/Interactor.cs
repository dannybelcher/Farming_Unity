using cakeslice;
using GameCreator.Behavior;
using JetBrains.Annotations;
using Opsive.UltimateInventorySystem.Core.InventoryCollections;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public abstract class Interactor : MonoBehaviour
{
    public Farmer farmer;
    public float maxDist = 2f;//UPGRADE DISTANCE
    private bool canBeOutlined;
    public void Start()
    {
        farmer = GameObject.FindGameObjectWithTag("Player").GetComponent<Farmer>();
        canBeOutlined = true;

    }
    public void OnMouseOver()
    {
        if (Vector3.Distance(farmer.transform.position, this.transform.position) <= maxDist && canBeOutlined)
        {
            farmer.interactor = this;

            GetComponent<Renderer>().material.color = Color.yellow;
        }
        else 
        {
            farmer.interactor = null;

            GetComponent<Renderer>().material.color = Color.white;
        }
    }
    public void OnMouseExit()
    {
        farmer.interactor = null;

        GetComponent<Renderer>().material.color = Color.white;
    }
    public void OnMouseDown()
    {
        if (farmer.interactor != null)
        {
            farmer.transform.LookAt(new Vector3(farmer.interactor.transform.position.x, farmer.transform.position.y, farmer.interactor.transform.position.z));
        }
    }

    //on mouse hover show info about item/tree/person
}