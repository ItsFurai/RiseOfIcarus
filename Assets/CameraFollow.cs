using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform Target;
    public float cameraSpeed;
    public float minX = -1.2f, maxX = 124.2f, minY = 0f, maxY = 3f;
    // Start is called before the first frame update
    void Start()
    {

    }
    void FixedUpdate()
    {
        if (Target != null)
        {
           Vector2 newCamPosition = Vector2.Lerp(transform.position, Target.position,  Time.deltaTime * cameraSpeed);
           float clampedX = Mathf.Clamp(newCamPosition.x, minX, maxX);
           float clampedY = Mathf.Clamp(newCamPosition.y, minY, maxY);
              transform.position = new Vector3(clampedX, clampedY, -10f);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
