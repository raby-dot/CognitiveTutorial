using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Put this on the object that does the touching (it stays visible).
// It hides only objects tagged "Cube" when it touches them.
public class HideOnTouch : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        HideIfCube(other.transform.root.gameObject);
    }

    void OnCollisionEnter(Collision collision)
    {
        HideIfCube(collision.gameObject.transform.root.gameObject);
    }

    void HideIfCube(GameObject target)
    {
        if (target.CompareTag("Cube"))
            target.SetActive(false);
    }
}