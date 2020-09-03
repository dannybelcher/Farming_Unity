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

    public bool canBeOutlined;
    public void Start()
    {
        farmer = GameObject.FindGameObjectWithTag("Player").GetComponent<Farmer>();
        canBeOutlined = true;

        if (!gameObject.GetComponent<Outline>())
        {
            gameObject.AddComponent<Outline>();
        }

        gameObject.GetComponent<Outline>().enabled = false;

    }
    public void OnMouseEnter()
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
    public abstract void OnMouseDown();

    //on mouse hover show info about item/tree/person
}