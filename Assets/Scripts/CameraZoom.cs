using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraZoom : MonoBehaviour
{
    private Camera cam;
    public float TargetZoom = 3;
    private float ZoomSpeed = 2;
    private float ScrollData;
    void Start()
    {
        cam = GetComponent<Camera>();
        TargetZoom = cam.orthographicSize;
    }

    void Update()
    {
        ScrollData = Input.GetAxis("Mouse ScrollWheel");
        TargetZoom = TargetZoom - ScrollData;
        TargetZoom = Mathf.Clamp(TargetZoom, 2, 5);
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, TargetZoom, Time.deltaTime * ZoomSpeed);
    }
}
