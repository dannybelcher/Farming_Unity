using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Soil : Interactor
{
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
    private void Start()
    {
        base.Start();
        hasPlant = false;
        isTilled = false;
        isWatered = false;
        isDone = false;

        this.gameObject.GetComponent<Renderer>().material = defaultMat;
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            GrowSoil();
        }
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
            currentPlant = Instantiate(plantGrowthCycle[currentGrowthIndex], plantSpot.position, transform.rotation * Quaternion.Euler(-90f, 0f, 0f));

            hasPlant = true;
        }
    }
    public void WaterSoil()
    {
        isWatered = true;
        this.gameObject.GetComponent<Renderer>().material = wateredMat;
    }
    public void GrowSoil()
    {
        CheckForDone();

        if (hasPlant && isWatered && !isDone)
        {
            Destroy(currentPlant);
            currentPlant = Instantiate(GetNextPlant(), plantSpot.position, transform.rotation * Quaternion.Euler(-90f, 0f, 0f));
        }

        isWatered = false;

        if(isTilled)
            gameObject.GetComponent<Renderer>().material = tilledMat;
        else
            gameObject.GetComponent<Renderer>().material = defaultMat;

    }
    public GameObject GetNextPlant()
    {
        if (!isDone)
        {
            currentGrowthIndex++;
        }
        return plantGrowthCycle[currentGrowthIndex];
    }
    public bool CheckForDone()
    {
        if (!isDone && hasPlant)
        {
            if ((currentGrowthIndex + 1) == plantGrowthCycle.Length)
            {
                isDone = true;
            }
        }
        return isDone;
    }
    public override void OnMouseDown()
    {
        
    }
}
