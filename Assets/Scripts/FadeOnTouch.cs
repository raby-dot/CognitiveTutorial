using System.Collections;
using UnityEngine;

// Put this on the object that should fade away when touched.
// It fades out over time, then hides itself.
public class FadeOnTouch : MonoBehaviour
{
    public float fadeTime = 1f;   // Seconds to fade out completely
    private Renderer rend;
    private bool fading = false;

    void Start()
    {
        rend = GetComponent<Renderer>();
    }

    void OnTriggerEnter(Collider other)
    {
        StartFade();
    }

    void OnCollisionEnter(Collision collision)
    {
        StartFade();
    }

    void StartFade()
    {
        if (!fading)
            StartCoroutine(FadeOut());
    }

    IEnumerator FadeOut()
    {
        fading = true;

        Material mat = rend.material;
        Color start = mat.color;
        float elapsed = 0f;

        // Reduce alpha from 1 to 0 over fadeTime seconds
        while (elapsed < fadeTime)
        {
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeTime);
            mat.color = new Color(start.r, start.g, start.b, alpha);

            elapsed += Time.deltaTime;
            yield return null;
        }

        gameObject.SetActive(false);
    }
}