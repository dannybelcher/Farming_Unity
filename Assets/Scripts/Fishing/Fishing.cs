using GameCreator.Characters;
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

    public GameObject prompt;
    private bool isFishing;

    private void Start()
    {
        castBar.SetActive(false);
        isFishing = false;
    }
    void Update()
    {
        if (farmer.currentItem == "Fishing Rod")
        {
            if (lure == null)
            {
                if (!isFishing)
                {
                    if (Input.GetMouseButton(0))
                    {
                        farmer.inputBlocker.SetActive(true);

                        farmer.GetComponent<PlayerCharacter>().characterLocomotion.runSpeed = 0;
                        farmer.GetComponent<PlayerCharacter>().characterLocomotion.isControllable = false;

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
            else
            {
                if (Input.GetMouseButtonDown(0))
                {
                    if (lure.hasFish)
                    {
                        isFishing = true;
                        prompt.SetActive(true);
                        farmer.GetComponent<Character>().characterLocomotion.isControllable = false;

                    }
                }
                if (Input.GetMouseButtonUp(0))
                {
                    if (!isFishing)
                    {
                        ResetValues();
                    }
                }
                if (prompt.activeInHierarchy)
                {
                    if (prompt.GetComponent<FishingGame>().endGame)
                    {
                        TimeReset();
                        CatchFish(prompt.GetComponent<FishingGame>().caughtFish);
                    }
                }
            }
        }
        else 
        {
            ResetValues();
        }
    }
    public void TimeReset()
    {
        prompt.SetActive(false);
        farmer.inputBlocker.SetActive(false);

        farmer.GetComponent<Character>().characterLocomotion.isControllable = true;

        isFishing = false;

        ResetValues();
    }
    private void ResetValues()
    {
        Destroy(lureClone);
        lure = null;

        farmer.GetComponent<PlayerCharacter>().characterLocomotion.runSpeed = 4;
        farmer.GetComponent<PlayerCharacter>().characterLocomotion.isControllable = true;

        farmer.inputBlocker.SetActive(false);
        Debug.Log("ResetValues");
    }
    public void CatchFish(bool b)
    {
        //todo catch fish generated in lure class

        if (b)
        {
            Debug.Log("caught fish");
        }
    }
}
