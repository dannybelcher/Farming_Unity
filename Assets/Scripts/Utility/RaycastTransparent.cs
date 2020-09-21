using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastTransparent : MonoBehaviour
{
    Camera cam;
    public int layer;
    public int layerMask;


    TransparentBlocker target;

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
        {
            if (hit.transform.GetComponent<TransparentBlocker>() != null)
            {
                target = hit.transform.GetComponent<TransparentBlocker>();
                target.isActiveTarget = true;
            }
        }
        else
        {
            if (target != null)
            {
                target.isActiveTarget = false;
                target = null;
            }
        }   
    }
}
