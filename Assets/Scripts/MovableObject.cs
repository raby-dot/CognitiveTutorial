using UnityEngine;

// Moves the object with W A S D, rotates with Left/Right Arrows, and jumps with Space.
[RequireComponent(typeof(Rigidbody))]
public class MovableObject : MonoBehaviour
{
    public float moveSpeed = 5f;    // Movement speed (meters per second)
    public float turnSpeed = 150f;  // Rotation speed (degrees per second)
    public float jumpForce = 5f;    // Upward jump strength

    private Rigidbody rb;
    private bool isGrounded = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Move with W, A, S, D relative to the direction the object is facing
        float moveX = 0f;
        float moveZ = 0f;

        if (Input.GetKey(KeyCode.A)) moveX = -1f;   // Left
        if (Input.GetKey(KeyCode.D)) moveX = 1f;    // Right
        if (Input.GetKey(KeyCode.W)) moveZ = 1f;    // Forward
        if (Input.GetKey(KeyCode.S)) moveZ = -1f;   // Backward

        Vector3 move = new Vector3(moveX, 0f, moveZ).normalized;
        transform.Translate(move * moveSpeed * Time.deltaTime, Space.Self);

        // Rotate left and right using Arrow keys
        float turn = 0f;
        if (Input.GetKey(KeyCode.LeftArrow)) turn = -1f;    // Turn left
        if (Input.GetKey(KeyCode.RightArrow)) turn = 1f;    // Turn right

        transform.Rotate(Vector3.up * turn * turnSpeed * Time.deltaTime);

        // Jump with Space when on the ground
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    // Reset grounded state upon touching a surface
    void OnCollisionEnter(Collision collision)
    {
        isGrounded = true;
    }
}