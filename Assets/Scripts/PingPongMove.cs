using System.Collections;
using UnityEngine;

// Moves the object back and forth between two points using a coroutine
public class PingPongMove : MonoBehaviour
{
    public Transform pointA;          // Drag the first position here
    public Transform pointB;          // Drag the second position here
    public float speed = 2f;          // Meters per second
    public float waitAtEnds = 0.5f;   // Seconds to wait at each point

    void Start()
    {
        StartCoroutine(MoveBackAndForth());
    }

    IEnumerator MoveBackAndForth()
    {
        while (true)
        {
            // Go from A to B
            yield return StartCoroutine(MoveTo(pointB.position));
            yield return new WaitForSeconds(waitAtEnds);

            // Go from B to A
            yield return StartCoroutine(MoveTo(pointA.position));
            yield return new WaitForSeconds(waitAtEnds);
        }
    }

    // Moves the object to the target position, one frame at a time
    IEnumerator MoveTo(Vector3 target)
    {
        while (Vector3.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, target, speed * Time.deltaTime);
            yield return null;   // Continue on the next frame
        }

        transform.position = target;   // Snap exactly to the target
    }
}