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

    public Image castBar;

    public GameObject lure;

    private bool goingUp = true;

    void Update()
    {
        if (farmer.currentItem == "Fishing Rod")
        {
            if (Input.GetMouseButton(0))
            {
                if (castDistanceModifier < 0)
                    goingUp = true;
                if (castDistanceModifier > 1)
                    goingUp = false;

                if (goingUp)
                    castDistanceModifier += castTime * Time.deltaTime;
                else
                    castDistanceModifier -= castTime * Time.deltaTime;

                castBar.fillAmount = castDistanceModifier;
            }
            if (Input.GetMouseButtonUp(0))
            {
                goingUp = true;

                if(castDistanceModifier > 0)
                lure = Instantiate(lure, farmer.transform.position + farmer.transform.forward * (5.0f * castDistanceModifier), farmer.transform.rotation);

                castDistanceModifier = 0f;

            }
        }
    }
}
