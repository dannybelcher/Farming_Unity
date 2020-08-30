using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public float turnSpeed = 4.0f; 
    public Transform player; 
    private Vector3 offset;

	public float zoomSpeed = 4f;
	public float minZoom = 5f;
	public float maxZoom = 15f;

	private float currentZoom = 0.5f;
	private float currentYaw = 0f;
	void Start() 
    { 
        offset = new Vector3(player.position.x, player.position.y + 8.0f, player.position.z + 7.0f);
    }
	void Update()
	{
		currentZoom -= Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;
		currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);

		if (Input.GetKeyDown(KeyCode.C))
		{
			currentYaw -= 90f;
		}
	}
	void LateUpdate()
    {
        transform.position = player.position + offset * currentZoom;
        transform.LookAt(player.position);
		transform.RotateAround(player.position, Vector3.up, currentYaw);

	}
}
