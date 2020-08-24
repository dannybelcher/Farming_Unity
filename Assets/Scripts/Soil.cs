using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Soil : MonoBehaviour
{

    public Farmer farmer;

    public GameObject[] plantGrowthCycle;
    public GameObject currentPlant;

    public Material defaultMat;
    public Material tilledMat;
    public Material wateredMat;

    public bool hasPlant;
    public bool isTilled;
    public bool isWatered;
    public bool isDone;

    public Transform plantSpot;

    private int currentGrowthIndex;
    private float maxDist = 2f;//UPGRADE DISTANCE 
    private void Start()
    {
        hasPlant = false;
        isTilled = false;
        isWatered = false;
        isDone = false;

        this.gameObject.GetComponent<Renderer>().material = defaultMat;
        farmer = GameObject.FindGameObjectWithTag("Player").GetComponent<Farmer>();
    }
    public void TillSoil()
    {
        if (!isTilled)
        {
            isTilled = true;
            this.gameObject.GetComponent<Renderer>().material = tilledMat;
        }
    }
    public void PlantSoil()
    {
        if (isTilled && !hasPlant)
        {
            isDone = false;
            currentGrowthIndex = 0;

            this.plantGrowthCycle = farmer.plantGrowthCycle;
            currentPlant = Instantiate(plantGrowthCycle[currentGrowthIndex], plantSpot);

            hasPlant = true;
        }
    }
    public void WaterSoil()
    {
        isWatered = true;
        this.gameObject.GetComponent<Renderer>().material = wateredMat;
    }
    private void OnMouseOver()
    {
        if (Vector3.Distance(farmer.transform.position, this.transform.position) <= maxDist)
        {
            farmer.currentGround = this;
            gameObject.GetComponent<Renderer>().material.shader = Shader.Find("Self-Illumin/Outlined Diffuse");
        }
    }
    private void OnMouseExit()
    {
            farmer.currentGround = null;
            gameObject.GetComponent<Renderer>().material.shader = Shader.Find("Standard");
    }
}
