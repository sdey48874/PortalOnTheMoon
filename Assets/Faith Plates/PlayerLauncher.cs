using UnityEngine;

public class PlayerLauncher : MonoBehaviour
{
    [SerializeField] Vector3 LaunchVector;
    [SerializeField] float LaunchForce;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.attachedRigidbody)
            return;

        other.attachedRigidbody.linearVelocity = new Vector3(0, 0, 0);
        other.attachedRigidbody.AddForce(LaunchVector.normalized * LaunchForce, ForceMode.Impulse);
    }
}
