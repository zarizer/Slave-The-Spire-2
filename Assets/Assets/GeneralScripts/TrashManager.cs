using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrashManager : MonoBehaviour
{

    private void FixedUpdate()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }
}
