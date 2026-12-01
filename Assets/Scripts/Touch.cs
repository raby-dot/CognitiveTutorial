using UnityEngine;

// Put this on each hand cube. The cube's Collider must have Is Trigger ticked.
public class Touch : MonoBehaviour
{
    public string side = "left";   // Set "left" or "right" in the Inspector

    void OnTriggerEnter(Collider other)
    {
        // The collider may be on a child, so use the root object
        GameObject root = other.transform.root.gameObject;

        if (root.CompareTag("TaskItem"))
            ProjectManager.Instance.ObjectTouched(root, side);
    }
}