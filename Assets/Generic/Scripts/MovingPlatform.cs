using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] public float travelTime = 7.0f;

    [SerializeField] private SplineContainer splineContainer;

    private Vector3 lastPosition;
    private Vector3 platformVelocity;
    private List<Rigidbody> rbsOnPlatform = new List<Rigidbody>();

    [Header("Config")]
    [SerializeField] private bool cycle = true;
    [SerializeField] private bool reverseDirection = false;
    [SerializeField] private float velocityLimit = 5;

    private bool forward = true;

    void Start()
    {
        lastPosition = transform.position;
        StartCoroutine(Move());
    }

    void FixedUpdate()
    {
        // Calculate platform velocity
        platformVelocity = (transform.position - lastPosition) / Time.fixedDeltaTime;
        lastPosition = transform.position;

        // Apply velocity to rigidbodies on platform
        foreach (var rb in rbsOnPlatform)
        {
            if (rb != null && platformVelocity.magnitude < velocityLimit)
            {
                rb.position += platformVelocity * Time.fixedDeltaTime;
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.rigidbody != null && !rbsOnPlatform.Contains(collision.rigidbody))
        {
            rbsOnPlatform.Add(collision.rigidbody);
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.rigidbody != null)
        {
            rbsOnPlatform.Remove(collision.rigidbody);
        }
    }

    public void StartMoving()
    {
        StartCoroutine(nameof(Move));
    }

    public IEnumerator Move()
    {
        float t = 0.0f;
        float elapsed = 0.0f;

        ////while (true)
        ////{
        //    while (t < 1f)
        //    {
        //        elapsed += Time.fixedDeltaTime;
        //        t = Mathf.Clamp01(elapsed / travelTime);

        //        // Get position on the spline based on progress
        //        Vector3 position = splineContainer.EvaluatePosition(t);
        //        transform.position = position;

        //        yield return new WaitForFixedUpdate();
        //    //}

        //    //while (t > 0f)
        //    //{
        //    //    elapsed -= Time.fixedDeltaTime;
        //    //    t = Mathf.Clamp01(elapsed / travelTime);

        //    //    // Get position on the spline based on progress
        //    //    Vector3 position = splineContainer.EvaluatePosition(t);
        //    //    transform.position = position;

        //    //    yield return new WaitForFixedUpdate();
        //    //}
        //}

        while (true)
        {
            elapsed += Time.fixedDeltaTime * (forward ? 1f : -1f);
            t = Mathf.Clamp01(elapsed / travelTime);

            transform.position = splineContainer.EvaluatePosition(t);
            yield return new WaitForFixedUpdate();

            if (t <= 0f || t >= 1f)
            {
                if (reverseDirection && cycle)
                    forward = !forward; // reverse direction
                else if (!reverseDirection && cycle)
                    elapsed = 0.0f;
                else
                    break;
            }
        }
    }
}
