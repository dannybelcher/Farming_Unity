using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastTransparent : MonoBehaviour
{
    public float alpha = 1.0f;
    public float maxTransparency;
    private void OnMouseOver()
    {
        if(alpha > maxTransparency)
        alpha -= 1 * Time.deltaTime;

        GetComponent<Renderer>().material.SetFloat("_Mode", 2);
        GetComponent<Renderer>().material.color = new Color(GetComponent<Renderer>().material.color.r, GetComponent<Renderer>().material.color.g, GetComponent<Renderer>().material.color.b, alpha);
    }
    private void OnMouseExit()
    {
        alpha = 1.0f;

        GetComponent<Renderer>().material.SetFloat("_Mode", 0);
        GetComponent<Renderer>().material.color = new Color(GetComponent<Renderer>().material.color.r, GetComponent<Renderer>().material.color.g, GetComponent<Renderer>().material.color.b, alpha);
    }
}
