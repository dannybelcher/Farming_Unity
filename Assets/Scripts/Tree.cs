using GameCreator.Behavior;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tree : MonoBehaviour
{
    public int hits;
    public int woodAmount;
    private bool readyToFall = false;

    private Farmer farmer;
    public float maxDist = 2.5f;
    //public Item woodtype;
    private void Start()
    {
        farmer = GameObject.FindGameObjectWithTag("Player").GetComponent<Farmer>();
    }
    public void Chop()
    {
        hits--;
        //add 1 wood to inventory
        if (CheckForFall())
        {
            FallDown();
        }
    }
    public void FallDown()
    {
        Destroy(this.gameObject);
        //drop wood
        //add to inventory
    }
    public bool CheckForFall()
    {
        if (hits < 0)
        {
            readyToFall = true;
        }
        return readyToFall;
    }
    private void OnMouseOver()
    {
        if (Vector3.Distance(farmer.transform.position, this.transform.position) <= maxDist)
        {
            farmer.currentTree = this;
            gameObject.GetComponent<Renderer>().material.shader = Shader.Find("Self-Illumin/Outlined Diffuse");
        }
    }
    private void OnMouseExit()
    {
        farmer.currentTree = null;
        gameObject.GetComponent<Renderer>().material.shader = Shader.Find("Standard");
    }
}
