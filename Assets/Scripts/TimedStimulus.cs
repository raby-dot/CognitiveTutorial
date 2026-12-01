using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Shows the object for a set time, then hides it
public class TimedStimulus : MonoBehaviour
{
    public float showTime = 0.5f;   // Seconds the object stays visible

    void Start()
    {
        gameObject.SetActive(false);
    }

    // Call this from another script or a button
    public void Show()
    {
        StartCoroutine(ShowRoutine());
    }

    IEnumerator ShowRoutine()
    {
        gameObject.SetActive(true);
        yield return new WaitForSeconds(showTime);
        gameObject.SetActive(false);
    }
}