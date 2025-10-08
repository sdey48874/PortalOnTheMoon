using System;
using UnityEngine;

public class PortalCamera : MonoBehaviour
{

    [SerializeField] private Transform playerCamera;
    [SerializeField] private Camera playerCameraCam;
    [SerializeField] private Transform portal;
    [SerializeField] private Transform otherPortal;
    [SerializeField] private Renderer otherPortalRenderer;

    private Camera portalCam;

    //private void Awake()
    //{
    //    portalCam = GetComponent<Camera>();
    //    portalCam.enabled = false;
    //}

    static bool VisibleFromCamera(Renderer otherPortal, Camera camera)
    {
        Plane[] frustumPlanes = GeometryUtility.CalculateFrustumPlanes(camera);
        return GeometryUtility.TestPlanesAABB(frustumPlanes, otherPortal.bounds);
    }
    public void Update()
    {
        if (!VisibleFromCamera(otherPortalRenderer, playerCameraCam))
            return;

        Vector3 playerOffsetFromPortal = playerCamera.position - otherPortal.position;
        transform.position = portal.position + playerOffsetFromPortal;

        float angularDifferenceBtwPortals = Quaternion.Angle(portal.rotation, otherPortal.rotation);

        Quaternion portalRotationDifference = Quaternion.AngleAxis(angularDifferenceBtwPortals, Vector3.up);
        Vector3 newCameraDirection = portalRotationDifference * playerCamera.forward;

        transform.rotation = Quaternion.LookRotation(newCameraDirection, Vector3.up);

        // portalCam.Render();
    }

}
