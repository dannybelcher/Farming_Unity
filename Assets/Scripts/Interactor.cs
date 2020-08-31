using GameCreator.Behavior;
using Opsive.UltimateInventorySystem.Core.InventoryCollections;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Interactor : MonoBehaviour
{
    public Farmer farmer;
    public float maxDist = 2f;//UPGRADE DISTANCE 
    public void Start()
    {
        farmer = GameObject.FindGameObjectWithTag("Player").GetComponent<Farmer>();
    }
    public void OnMouseOver()
    {
        if (Vector3.Distance(farmer.transform.position, this.transform.position) <= maxDist)
        {
            farmer.interactor = this;
            gameObject.GetComponent<Renderer>().material.shader = Shader.Find("Self-Illumin/Outlined Diffuse");
        }
    }
    public void OnMouseExit()
    {
        farmer.interactor = null;
        gameObject.GetComponent<Renderer>().material.shader = Shader.Find("Standard");
    }
    //on mouse hover show info about item/tree/person
}