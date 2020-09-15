using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Fishing : MonoBehaviour
{
    public float castDistance = 0f;
    public float castTime;

    public Image castBar;
    bool goingUp = true;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(1))
        {
            if (castDistance < 0)
                goingUp = true;
            if (castDistance > 1)
                goingUp = false;

            if(goingUp)
                castDistance += castTime * Time.deltaTime;
            else
                castDistance -= castTime * Time.deltaTime;

            castBar.fillAmount = castDistance;
        }
        if (Input.GetMouseButtonUp(1))
        {
                goingUp = true;
            castDistance = 0f;
        }
    }
}
