using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransparentBlocker : MonoBehaviour
{
    public bool isActiveTarget;

    float alpha = 1.0f;

    private void Update()
    {
        if (isActiveTarget)
        {
            GetComponent<Renderer>().material.SetFloat("_Mode", 2);

            if (alpha > .2f)
            {
                alpha -= 1 * Time.deltaTime;
                GetComponent<Renderer>().material.color = new Color(GetComponent<Renderer>().material.color.r, GetComponent<Renderer>().material.color.g, GetComponent<Renderer>().material.color.b, alpha);
            }
        }
        else 
        {
            if (alpha < 1.0f)
            {
                alpha += 1 * Time.deltaTime;
                GetComponent<Renderer>().material.color = new Color(GetComponent<Renderer>().material.color.r, GetComponent<Renderer>().material.color.g, GetComponent<Renderer>().material.color.b, alpha);
            }
            else 
            {
                alpha = 1.0f;
                GetComponent<Renderer>().material.SetFloat("_Mode", 0);
                GetComponent<Renderer>().material.color = new Color(GetComponent<Renderer>().material.color.r, GetComponent<Renderer>().material.color.g, GetComponent<Renderer>().material.color.b, alpha);
            }
        }
    }
}
