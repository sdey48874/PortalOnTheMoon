using UnityEngine;

public class WallCollisionHandler : MonoBehaviour
{
    private Portal portal;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PortalableObject>())
            Debug.Log("ys");
    }
}
