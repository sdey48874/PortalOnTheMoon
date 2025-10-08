//using UnityEngine;
//using UnityEngine.Splines;
//using Unity.Mathematics;

//[RequireComponent(typeof(Collider))]
//public class FaithPlateLauncher : MonoBehaviour
//{
//    public SplineContainer spline;
//    public float travelTime = 1.0f;
//    public float maxDeviation = 2f;
//    public float trackingStrength = 10f; // Controls how strongly it follows path
//    public float followTangentStrength = 15f; // Forward motion
//    public float damping = 5f;

//    private void OnTriggerEnter(Collider other)
//    {
//        if (other.attachedRigidbody != null)
//        {
//            StartCoroutine(LaunchObject(other.attachedRigidbody));
//        }
//    }

//    private System.Collections.IEnumerator LaunchObject(Rigidbody rb)
//    {
//        float t = 0f;
//        float elapsed = 0f;

//        rb.linearVelocity = Vector3.zero;
//        rb.useGravity = false;

//        float4x4 world = transform.localToWorldMatrix;

//        while (t < 1f)
//        {
//            elapsed += Time.fixedDeltaTime;
//            t = Mathf.Clamp01(elapsed / travelTime);

//            float3 posF3 = spline.Spline.EvaluatePosition(t);
//            float3 tanF3 = spline.Spline.EvaluateTangent(t);

//            Vector3 targetPos = (Vector3)posF3;
//            Vector3 tangent = ((Vector3)tanF3).normalized;
//            Vector3 currentPos = rb.position;

//            float deviation = Vector3.Distance(currentPos, targetPos);
//            if (deviation > maxDeviation)
//            {
//                Debug.Log("Too far from spline, aborting.");
//                break;
//            }

//            // Compute desired velocity: forward + correction to path
//            Vector3 desiredVelocity = tangent * followTangentStrength +
//                                      (targetPos - currentPos) * trackingStrength;

//            // Smoothly blend current velocity toward desired velocity
//            //rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, desiredVelocity, Time.fixedDeltaTime * damping);
//            rb.linearVelocity = desiredVelocity;

//            Debug.DrawLine(currentPos, targetPos, Color.firebrick, 15.0f);

//            yield return new WaitForFixedUpdate();
//        }

//        rb.useGravity = true;
//    }
//}



using System.Collections;
using UnityEngine;
using UnityEngine.Splines;

[RequireComponent(typeof(SplineContainer))]
[RequireComponent(typeof(Collider))]
public class FaithPlateLauncher : MonoBehaviour
{
    [Range(0f, 1f)]
    [SerializeField] public float pathProgress = 0.0f;
    [SerializeField] public float attractionForce = 7.0f;
    [SerializeField] public float travelTime = 7.0f;
    [SerializeField] public float travelDamping = 7.0f;

    private SplineContainer splineContainer;
    private Player2 player2;

    private void Start()
    {
        splineContainer = GetComponent<SplineContainer>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.attachedRigidbody != null)
        {
            //StartCoroutine(nameof(Launch));
            StartCoroutine(Launch(other.attachedRigidbody));
        }

        if (other.TryGetComponent<Player2>(out player2))
        {
            player2.lockGrounded = true;
        }
    }

    public IEnumerator Launch(Rigidbody rb)
    {
        float t = 0.0f;
        float elapsed = 0.0f;
        float originalRBDamping = rb.linearDamping;

        Player2 player2_ = rb.gameObject.GetComponent<Player2>();

        rb.linearDamping = travelDamping;

        while (t < 1f)
        {
            elapsed += Time.fixedDeltaTime;
            t = Mathf.Clamp01(elapsed / travelTime);

            Debug.Log(t);
            // Get position on the spline based on progress
            Vector3 position = splineContainer.EvaluatePosition(t);
            rb.AddForce((position - rb.transform.position) * attractionForce, ForceMode.Impulse);
            Debug.DrawLine(position, rb.transform.position, Color.firebrick, 1.2f);
            Debug.DrawRay(position, position - rb.transform.position, Color.antiqueWhite, 1.2f);

            pathProgress = t;

            yield return new WaitForFixedUpdate();
        }

        rb.linearDamping = originalRBDamping;

        if (player2_ != null)
            player2_.lockGrounded = false;
    }
}