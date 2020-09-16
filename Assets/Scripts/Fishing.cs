using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Fishing : MonoBehaviour
{
    public Farmer farmer;

    public float castDistanceModifier = 0f;
    public float castTime;

    public GameObject castBar;

    public GameObject lureObj;
    private GameObject lureClone;
    private Lure lure;
    private bool goingUp = true;

    private void Start()
    {
        castBar.SetActive(false);
    }
    void Update()
    {
        if (farmer.currentItem == "Fishing Rod")
        {
            if (Input.GetMouseButton(0))
            {
                if (lureClone != null)
                {
                    //pulling up animation (pause in fish game)
                    if (lure.hasFish)
                    {
                        //catching fish game
                        Debug.Log("caught a fish");
                    }
                    Destroy(lureClone);
                    lure = null;
                }

                castBar.SetActive(true);

                if (castDistanceModifier < 0)
                    goingUp = true;
                if (castDistanceModifier > 1)
                    goingUp = false;

                if (goingUp)
                    castDistanceModifier += castTime * Time.deltaTime;
                else
                    castDistanceModifier -= castTime * Time.deltaTime;

                castBar.transform.GetChild(0).GetComponent<Image>().fillAmount = castDistanceModifier;
            }
            if (Input.GetMouseButtonUp(0))
            {
                castBar.SetActive(false);

                goingUp = true;

                if (castDistanceModifier > 0)
                {
                    lureClone = Instantiate(lureObj, farmer.transform.position + farmer.transform.forward * (5.0f * castDistanceModifier), farmer.transform.rotation);
                    lure = lureClone.GetComponent<Lure>();
                }
                castDistanceModifier = 0f;
            }
        }
    }
}
