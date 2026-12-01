using UnityEngine;

public class FirstPersonView : MonoBehaviour
{
    public Transform player;                       // Drag the player object here
    public Vector3 eyeOffset = new Vector3(0f, 1.6f, 0f);   // Eye height above the player's pivot

    void LateUpdate()
    {
        if (player == null) return;

        // Follow the player's position, plus the eye offset
        transform.position = player.position + eyeOffset;

        // Look in the same direction the player faces
        transform.rotation = player.rotation;
    }
}