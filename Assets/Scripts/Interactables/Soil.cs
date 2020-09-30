using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Soil : Interactor
{
    public List<string> toolType;

    public GameObject[] plantGrowthCycle;
    public GameObject currentPlant;
    public string finalCrop;
    public int totalDays;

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
    private double totalSum;
    private new void Start()
    {
        base.Start();
        hasPlant = false;
        isTilled = false;
        isWatered = false;
        isDone = false;

        toolType.Add("Hoe");
        toolType.Add("Watering Can");
        toolType.Add("Scythe");
        toolType.Add("Seeds");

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
            this.multipleHarvests = farmer.multipleHarvests;
            this.plantsPerHarvest = farmer.plantsPerHarvest;
            
            this.finalCrop = farmer.finalCrop;
            this.totalDays = farmer.totalDays;

            currentPlant = Instantiate(plantGrowthCycle[currentGrowthIndex], plantSpot.position, transform.rotation * Quaternion.Euler(-90f, 0f, 0f));

            hasPlant = true;
        }
    }
    public void WaterSoil()
    {
        if (!isWatered && isTilled)
        {
            Debug.Log(this.gameObject.GetComponent<Renderer>().material.mainTexture);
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
        }
        //farmer.AddItem(finalCrop, 1);
    }
    private void ResetSoil()
    {
        totalSum = 0;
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

        currentGrowthIndex = (int) Math.Floor((double)currentGrowthIndex/2);
        totalSum /= 2;


        if (plantsPerHarvest > 1)
            plantsPerHarvest--;
        else
            plantsPerHarvest = 1;
        Debug.Log(plantsPerHarvest);

        Destroy(currentPlant);
        currentPlant = Instantiate(plantGrowthCycle[currentGrowthIndex], plantSpot.position, transform.rotation * Quaternion.Euler(-90f, 0f, 0f));
    }

    public GameObject GetNextPlant()
    {
        if (!CheckForDone())
        {
            totalSum += (double) plantGrowthCycle.Length / totalDays;
            currentGrowthIndex = (int) Math.Floor(totalSum);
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
    public new void OnMouseDown()
    {
        if (toolType.Contains(farmer.currentItem))
        {
            base.OnMouseDown();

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
}
