using System.Collections;
using UnityEngine;

public class PortalTraveller : MonoBehaviour
{
    [HideInInspector] public int originalLayer;
    [HideInInspector] public bool isInPortalZone = false;
    [HideInInspector] public float lastTeleportTime = -999f;
    [HideInInspector] public int numPortals = 0;

    public void SetPortalLayer(int portalLayer)
    {
        if (Time.time - lastTeleportTime > 0.1f)
        {
            originalLayer = gameObject.layer;
            SetLayerRecursively(gameObject, portalLayer);
            isInPortalZone = true;
            Debug.Log("Set Portal Layer");
        }
    }

    public void RestoreOriginalLayer()
    {
        SetLayerRecursively(gameObject, originalLayer);
        isInPortalZone = false;
        Debug.Log("Reset Layer");
    }

    void SetLayerRecursively(GameObject obj, int newLayer)
    {
        obj.layer = newLayer;
        foreach (Transform child in obj.transform)
            SetLayerRecursively(child.gameObject, newLayer);
    }

    public void ExitedPortal()
    {
        StartCoroutine(nameof(HandleResetLayer));
        Debug.Log(numPortals);
    }

    private IEnumerator HandleResetLayer()
    {
        yield return new WaitForSeconds(0.2f);
        if (numPortals == 0)
        {
            RestoreOriginalLayer();
            Debug.Log($"2: {numPortals}");
        }
    }
}
