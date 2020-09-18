using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastTransparent : MonoBehaviour
{
    Camera cam;
    public int layer;
    public int layerMask;

    public float alpha = 1.0f;
    public float maxTransparency;

    void Start()
    {
        cam = GetComponent<Camera>();

        layer = LayerMask.NameToLayer("Blockers");

    }
    private void Update()
    {
        layerMask = (1 << layer);
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5F, 0.5F, 0));
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 9, layerMask))
            print("I'm looking at " + hit.transform.name);
        else
            print("I'm looking at nothing!");
    }
    /*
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
    */
}
