using System.Collections;
using UnityEngine;

public class Coroutine : MonoBehaviour
{
    public GameObject stimulus;

    void Start()
    {
        StartCoroutine(ShowThenHide());
    }

    IEnumerator ShowThenHide()
    {
        stimulus.SetActive(true);                 // 1. Show
        yield return new WaitForSeconds(2f);      // 2. Wait 2 seconds
        stimulus.SetActive(false);                // 3. Hide
    }

    /*
    // ----- Update version (commented out) -----
    // Needs extra flags and a timer to do the same thing

    float timer = 0f;
    bool shown = false;
    bool hidden = false;

    void Update()
    {
        if (!shown)
        {
            stimulus.SetActive(true);             // 1. Show
            shown = true;
        }

        timer += Time.deltaTime;

        if (!hidden && timer >= 2f)               // 2. Wait 2 seconds, then
        {
            stimulus.SetActive(false);            // 3. Hide
            hidden = true;
        }
    }
    */
}