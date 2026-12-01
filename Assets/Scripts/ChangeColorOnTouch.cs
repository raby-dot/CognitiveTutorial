using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Put this on the object that should change color when touched by a specific object.
public class ChangeColorOnTouch : MonoBehaviour
{
    public GameObject targetObject;          // Drag the specific object that triggers the color change here
    public Color touchedColor = Color.red;   // Color after touching the target object
    private Renderer rend;

    void Start()
    {
        rend = GetComponent<Renderer>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == targetObject)
        {
            ChangeColor();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject == targetObject)
        {
            ChangeColor();
        }
    }

    void ChangeColor()
    {
        rend.material.color = touchedColor;
    }
}