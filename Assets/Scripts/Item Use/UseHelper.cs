using Opsive.UltimateInventorySystem.Core;
using Opsive.UltimateInventorySystem.ItemObjectActions;
using System.Collections;
using System.Collections.Generic;
using GameCreator.Core;
using UnityEngine;
using System.Dynamic;
using UnityEditor;
using Opsive.UltimateInventorySystem.Core.DataStructures;

public class UseHelper : ItemObjectAction
{
    //public Trigger trigger;
    private Farmer farmer;
    private GameObject helperPrefab;

    private ItemInfo itemInfo;

    private void Start()
    {
        farmer = GameObject.FindGameObjectWithTag("Player").GetComponent<Farmer>();
    }
    public override void Use(ItemObject itemObject, IItemObjectHandler itemObjectHandler)
    {
        //PLAY GAME CREATOR ANIMATION

        itemInfo = itemObject.ItemInfo;
        if (farmer.interactor != null && farmer.interactor is Soil)
        {

            Soil soil = (Soil)farmer.interactor;

            Instantiate(helperPrefab, soil.transform.position, soil.transform.rotation * Quaternion.Euler(-90f, 0f, 0f));
            farmer.RemoveItem(itemInfo);
        }
    }
    public GameObject HelperPrefab
    {
        get => helperPrefab;
        set => helperPrefab = value;
    }
}
