using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FaceTheCamera : MonoBehaviour
{
    public bool enable = true;

    private void FixedUpdate()
    {
        if (!enable)
        {
            return;
        }

        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            return;
        }

        transform.LookAt(mainCamera.transform.position);
    }
}
