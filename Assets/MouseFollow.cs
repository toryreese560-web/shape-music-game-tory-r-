using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseFollow : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // getting the mouse position in pixels and converting it to Unity game coordinates
        Vector3  mouseWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        // Locking the z axis to 0
        mouseWorldPosition.z = 0f;

        // applying the postion to the sprite
        transform.position = mouseWorldPosition;
    }
}

