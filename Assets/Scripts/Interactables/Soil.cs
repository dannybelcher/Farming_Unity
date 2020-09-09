using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Soil : Interactor
{
    public GameObject[] plantGrowthCycle;
    public GameObject currentPlant;
    public string finalCrop;

    public Texture2D defaultTexture;
    public Texture2D tilledTexture;
    public Texture2D wateredTexture;

    public bool hasPlant;
    public bool isTilled;
    public bool isWatered;
    public bool isDone;
    public bool multipleHarvests;

    public int plantsPerHarvest;

    public Transform plantSpot;

    private int currentGrowthIndex;
    private void Start()
    {
        base.Start();
        hasPlant = false;
        isTilled = false;
        isWatered = false;
        isDone = false;

        this.gameObject.GetComponent<Renderer>().material.mainTexture = defaultTexture;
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
            this.gameObject.GetComponent<Renderer>().material.mainTexture = tilledTexture;
        }
        if (hasPlant)
        {
            ResetSoil();
        }

    }
    public void PlantSoil()
    {
        if (isTilled && !hasPlant)
        {
            isDone = false;
            currentGrowthIndex = 0;

            this.plantGrowthCycle = farmer.plantGrowthCycle;
            this.finalCrop = farmer.finalCrop;
            this.multipleHarvests = farmer.multipleHarvests;
            this.plantsPerHarvest = farmer.plantsPerHarvest;

            currentPlant = Instantiate(plantGrowthCycle[currentGrowthIndex], plantSpot.position, transform.rotation * Quaternion.Euler(-90f, 0f, 0f));

            hasPlant = true;
        }
    }
    public void WaterSoil()
    {
        if (!isWatered && isTilled)
        {
            isWatered = true;
            this.gameObject.GetComponent<Renderer>().material.mainTexture = wateredTexture;
        }
    }
    public void GrowSoil()
    {
        if (hasPlant && isWatered && !CheckForDone())
        {
            Destroy(currentPlant);
            currentPlant = Instantiate(GetNextPlant(), plantSpot.position, transform.rotation * Quaternion.Euler(-90f, 0f, 0f));
        }

        isWatered = false;

        if (isTilled)
        {
            gameObject.GetComponent<Renderer>().material.mainTexture = tilledTexture;
        }
        else
        {
            gameObject.GetComponent<Renderer>().material.mainTexture = defaultTexture;
        }
    }
    public void HarvestSoil()
    {
        if(CheckForDone())
        {
            if (multipleHarvests)
            {
                ResetPlant();
            }
            else
            {
                ResetSoil();
            }

            Debug.Log(finalCrop + " | " + plantsPerHarvest);
        }
        //farmer.AddItem(finalCrop, 1);
    }

    private void ResetSoil()
    {
        hasPlant = false;
        isDone = false;
        currentGrowthIndex = 0;
        plantGrowthCycle = null;
        Destroy(currentPlant);
        currentPlant = null;
    }
    private void ResetPlant()
    {
        isDone = false;
        currentGrowthIndex--;
        currentPlant = Instantiate(plantGrowthCycle[currentGrowthIndex], plantSpot.position, transform.rotation * Quaternion.Euler(-90f, 0f, 0f));
    }

    public GameObject GetNextPlant()
    {
        if (!CheckForDone())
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
        if (Vector3.Distance(farmer.transform.position, this.transform.position) <= maxDist)
        {
            switch (farmer.currentItem)
            {
                case "Hoe":
                    TillSoil();
                    break;

                case "WateringCan":
                    WaterSoil();
                    break;

                case "Scythe":
                    HarvestSoil();
                    break;

                case "Seed":
                    PlantSoil();
                    break;

                default:
                    break;
            }
        }
    }
}
