using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.ProBuilder;
using static UnityEditor.SceneView;

public class PortalGun : MonoBehaviour
{

    [SerializeField] private InputActionReference primaryFire;
    [SerializeField] private InputActionReference secondaryFire;
    [SerializeField] private Portal primaryPortal;
    [SerializeField] private Portal secondaryPortal;
    [SerializeField] float maxShootDistance = 1000;
    [SerializeField] LayerMask portalableSurfaces;
    [SerializeField] Transform cameraPosition;


    [Header("2")]
    [SerializeField]
    private PortalPair portals;

    [SerializeField]
    private LayerMask layerMask;

    [SerializeField]
    private Crosshair crosshair;

    private void OnEnable()
    {
        primaryFire.action.Enable();
        secondaryFire.action.Enable();

        primaryFire.action.performed += PrimaryFire;
        secondaryFire.action.performed += SecondaryFire;
    }

    private void OnDisable()
    {
        primaryFire.action.performed -= PrimaryFire;
        secondaryFire.action.performed -= SecondaryFire;

        primaryFire.action.Disable();
        secondaryFire.action.Disable();
    }

    void PrimaryFire(InputAction.CallbackContext context)
    {
        //if (Physics.Raycast(cameraPosition.position, cameraPosition.forward, out RaycastHit hit, maxShootDistance, portalableSurfaces))
        ShootPortal(primaryPortal, secondaryPortal);


        //ShootPortal(0, transform.position, transform.forward, maxShootDistance);
    }

    void SecondaryFire(InputAction.CallbackContext context)
    {
        //if (Physics.Raycast(cameraPosition.position, cameraPosition.forward, out RaycastHit hit, maxShootDistance, portalableSurfaces))
        //{
        //    // Position the portal slightly offset from the surface to avoid z-fighting
        //    Vector3 portalPosition = hit.point + hit.normal * 0.01f;

        //    // Base rotation: align portal forward with surface normal
        //    Quaternion surfaceRotation = Quaternion.LookRotation(-hit.normal);

        //    // Rotate 180° around the up axis (or you can tweak axis depending on how your portal faces)

        //    // Apply position and rotation
        //    secondaryPortal.transform.position = portalPosition;
        //    secondaryPortal.transform.rotation = surfaceRotation;
        //    secondaryPortal.Recalculate();
        //    primaryPortal.Recalculate();
        //}

        ShootPortal(secondaryPortal, primaryPortal);


        //ShootPortal(1, transform.position, transform.forward, maxShootDistance);
    }

    private void Update()
    {
        Debug.DrawRay(cameraPosition.position, cameraPosition.forward * maxShootDistance, Color.red, Time.deltaTime);
    }

    private void ShootPortal(Portal portal, Portal portal1)
    {
        if (Portal.RaycastRecursive(cameraPosition.position, cameraPosition.forward, portalableSurfaces, 3, out RaycastHit hit, maxShootDistance))
        {
            // Position the portal slightly offset from the surface to avoid z-fighting
            Vector3 portalPosition = hit.point + hit.normal * 0.01f;

            // Base rotation: align portal forward with surface normal
            Quaternion surfaceRotation = Quaternion.LookRotation(-hit.normal);

            // Rotate 180° around the up axis (or you can tweak axis depending on how your portal faces)

            // Apply position and rotation
            //primaryPortal.transform.position = portalPosition;
            //primaryPortal.transform.rotation = surfaceRotation;
            Debug.Log(portal.PlacePortal(hit.collider, portalPosition, surfaceRotation));
            portal.Recalculate();
            portal1.Recalculate();
        }
    }

    private void ShootPortal(int portalID, Vector3 pos, Vector3 dir, float distance)
    {
        RaycastHit hit;
        Physics.Raycast(pos, dir, out hit, distance, layerMask);

        if (hit.collider != null)
        {
            primaryPortal.Recalculate();
            secondaryPortal.Recalculate();
            // If we shoot a portal, recursively fire through the portal.
            //if (hit.collider.tag == "Portal")
            //{
            //    var inPortal = hit.collider.GetComponent<Portal>();

            //    if (inPortal == null)
            //    {
            //        return;
            //    }

            //    var outPortal = inPortal.OtherPortal;

            //    // Update position of raycast origin with small offset.
            //    Vector3 relativePos = inPortal.transform.InverseTransformPoint(hit.point + dir);
            //    relativePos = Quaternion.Euler(0.0f, 180.0f, 0.0f) * relativePos;
            //    pos = outPortal.transform.TransformPoint(relativePos);

            //    // Update direction of raycast.
            //    Vector3 relativeDir = inPortal.transform.InverseTransformDirection(dir);
            //    relativeDir = Quaternion.Euler(0.0f, 180.0f, 0.0f) * relativeDir;
            //    dir = outPortal.transform.TransformDirection(relativeDir);

            //    distance -= Vector3.Distance(pos, hit.point);

            //    ShootPortal(portalID, pos, dir, distance);

            //    return;
            //}

            // Orient the portal according to camera look direction and surface direction.
            var cameraRotation = cameraPosition.rotation;
            var portalRight = cameraRotation * Vector3.right;

            if (Mathf.Abs(portalRight.x) >= Mathf.Abs(portalRight.z))
            {
                portalRight = (portalRight.x >= 0) ? Vector3.right : -Vector3.right;
            }
            else
            {
                portalRight = (portalRight.z >= 0) ? Vector3.forward : -Vector3.forward;
            }

            var portalForward = -hit.normal;
            var portalUp = -Vector3.Cross(portalRight, portalForward);

            var portalRotation = Quaternion.LookRotation(portalForward, portalUp);

            // Attempt to place the portal.
            bool wasPlaced = portals.Portals[portalID].PlacePortal(hit.collider, hit.point, portalRotation);

            if (wasPlaced)
            {
                crosshair.SetPortalPlaced(portalID, true);
            }
        }
    }
}
