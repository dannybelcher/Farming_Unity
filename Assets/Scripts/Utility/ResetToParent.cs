using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResetToParent : MonoBehaviour
{
    public GameObject myParentObject;
    // Start is called before the first frame update
    void Start()
    {
        this.gameObject.transform.parent = myParentObject.transform;
    }

    // Update is called once per frame
    void Update()
    {
        this.gameObject.transform.localPosition = Vector3.zero;
    }
}
