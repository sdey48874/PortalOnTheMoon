using UnityEngine;

public class PortalableObject : MonoBehaviour
{
    public delegate void HasTeleportedHandler(Portal sender, Portal destination, Vector3 newPosition, Quaternion newRotation);
    public event HasTeleportedHandler HasTeleported;

    public float objLastTeleported = 0.0f;
    public float teleportCooldown = 0.2f;

    public LayerMask portalLayerMask = 31;
    private LayerMask currentLayerMask;

    public void OnHasTeleported(Portal sender, Portal destination, Vector3 newPosition, Quaternion newRotation)
    {
        HasTeleported?.Invoke(sender, destination, newPosition, newRotation);

        if (Time.time - objLastTeleported < teleportCooldown)
            objLastTeleported = Time.time;
    }

    public void EnteredPortalSystem()
    {
        Debug.Log("Entered Portal System");
        currentLayerMask = gameObject.layer;
        gameObject.layer = portalLayerMask;
    }    

    public void ExitedPortalSystem()
    {
        Debug.Log("Exited Portal System");
        gameObject.layer = currentLayerMask;
    }
}