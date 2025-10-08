using UnityEngine;

public class RepulsionGel : MonoBehaviour
{
    [SerializeField] Vector3 vector;
    [SerializeField] float angle;
    private void OnTriggerEnter(Collider other)
    {
        if (other.attachedRigidbody)
        {
            //other.attachedRigidbody.linearVelocity = Quaternion.AngleAxis(angle, other.attachedRigidbody.linearVelocity) * vector;
            //other.attachedRigidbody.linearVelocity = new Vector3(other.attachedRigidbody.linearVelocity.x, -other.attachedRigidbody.linearVelocity.y, other.attachedRigidbody.linearVelocity.z);
            //other.attachedRigidbody.AddForce(0, 20, 0, ForceMode.Impulse);

            other.attachedRigidbody.linearVelocity = Vector3.Reflect(other.attachedRigidbody.linearVelocity, transform.up);
        }
    }
}
