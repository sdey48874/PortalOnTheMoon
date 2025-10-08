using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Portal2 : MonoBehaviour
{
    [Header("Portal Setup")]
    public Portal2 linkedPortal;

    [Header("Settings")]
    public float teleportCooldown = 0.5f;
    public int layerInPortal = 31; // Custom "InPortal" layer

    private Collider portalCollider;
    private HashSet<Transform> overlappingObjects = new();
    private Dictionary<Transform, float> lastTeleportTime = new();
    //private Dictionary<Transform, int> originalLayers = new();
    //private Dictionary<Transform, int> portalOverlapCounts = new(); // NEW

    void Awake()
    {
        portalCollider = GetComponent<Collider>();
        portalCollider.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.attachedRigidbody) return;

        var traveller = other.GetComponent<PortalTraveller>();
        if (!traveller) return;

        traveller.numPortals++;
        Debug.Log($"3: {traveller.numPortals}");

        traveller.SetPortalLayer(layerInPortal);
        overlappingObjects.Add(other.transform);
    }

    void OnTriggerExit(Collider other)
    {
        var traveller = other.GetComponent<PortalTraveller>();
        if (!traveller || !traveller.isInPortalZone) return;
        Debug.Log($"4: {traveller.numPortals}");

        traveller.numPortals--;

        traveller.ExitedPortal();

        //// Only restore layer after teleport cooldown
        //if (Time.time - traveller.lastTeleportTime > teleportCooldown)
        //{
        //    traveller.RestoreOriginalLayer();
        //    overlappingObjects.Remove(other.transform);
        //    Debug.Log("This Happened!");
        //}
        Debug.Log("TriggerExited");
    }


    void FixedUpdate()
    {
        foreach (Transform obj in overlappingObjects)
        {
            TryTeleport(obj);
        }
    }

    void TryTeleport(Transform obj)
    {
        if (!linkedPortal) return;
        if (!obj.TryGetComponent<Rigidbody>(out Rigidbody rb)) return;

        if (lastTeleportTime.TryGetValue(obj, out float lastTime) && Time.time - lastTime < teleportCooldown)
            return;

        Vector3 portalNormal = transform.forward;
        Vector3 offsetNow = obj.position - transform.position;
        Vector3 offsetBefore = offsetNow - rb.linearVelocity * Time.fixedDeltaTime;

        float prevSide = Vector3.Dot(portalNormal, offsetBefore);
        float currSide = Vector3.Dot(portalNormal, offsetNow);

        if (prevSide > 0f && currSide <= 0f)
        {
            Teleport(obj, rb);
        }
    }

    void Teleport(Transform obj, Rigidbody rb)
    {
        Transform from = transform;
        Transform to = linkedPortal.transform;

        Vector3 localPos = from.InverseTransformPoint(obj.position);
        Vector3 newWorldPos = to.TransformPoint(localPos);

        Quaternion flip = Quaternion.AngleAxis(180f, to.up);
        Quaternion portalRotDelta = flip * to.rotation * Quaternion.Inverse(from.rotation);

        Vector3 newVelocity = portalRotDelta * rb.linearVelocity;
        Vector3 newAngularVelocity = portalRotDelta * rb.angularVelocity;

        obj.position = newWorldPos + to.forward * 0.05f;
        obj.rotation = portalRotDelta * obj.rotation;

        rb.linearVelocity = newVelocity;
        rb.angularVelocity = newAngularVelocity;

        var traveller = obj.GetComponent<PortalTraveller>();
        if (traveller)
            traveller.lastTeleportTime = Time.time;

        lastTeleportTime[obj] = Time.time;
        linkedPortal.lastTeleportTime[obj] = Time.time;
    }


    void SetLayerRecursively(GameObject obj, int newLayer)
    {
        obj.layer = newLayer;
        foreach (Transform child in obj.transform)
        {
            SetLayerRecursively(child.gameObject, newLayer);
        }
    }
}
