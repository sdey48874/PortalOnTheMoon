using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Portal : MonoBehaviour
{
    public Portal targetPortal;

    public Transform normalVisible;
    public Transform normalInvisible;

    public Camera portalCamera;
    public Renderer viewthroughRenderer;

    [Header("Stuff and Additions")]
    public float portalTeleportCooldown = 0.5f;

    private RenderTexture viewthroughRenderTexture;
    private Material viewthroughMaterial;

    public Texture2D portalDisabledTexture;

    private Camera mainCamera;

    private Vector4 vectorPlane;

    private HashSet<PortalableObject> objectsInPortal = new HashSet<PortalableObject>();
    private HashSet<PortalableObject> objectsInPortalToRemove = new HashSet<PortalableObject>();

    public bool portalCanTeleport = true;











    [Header("Stuff and Additions and Additions")]
    [SerializeField]
    private Transform testTransform;

    public bool IsPlaced { get; private set; } = false;
    private Collider wallCollider;

    [SerializeField]
    private LayerMask placementMask;

    [SerializeField]
    private new BoxCollider collider;

    [SerializeField]
    public Color portalColor;

    [SerializeField]
    public Vector2 portalSize = new(2f, 1.5f);










    public static Vector3 TransformPositionBetweenPortals(Portal sender, Portal target, Vector3 position)
    {
        return
            target.normalInvisible.TransformPoint(
                sender.normalVisible.InverseTransformPoint(position));
    }

    public static Vector3 TransformDirectionBetweenPortals(Portal sender, Portal target, Vector3 position)
    {
        return
            target.normalInvisible.TransformDirection(
                sender.normalVisible.InverseTransformDirection(position));
    }

    public static Quaternion TransformRotationBetweenPortals(Portal sender, Portal target, Quaternion rotation)
    {
        return
            target.normalInvisible.rotation *
            Quaternion.Inverse(sender.normalVisible.rotation) *
            rotation;
    }

    private void Start()
    {
        // Create render texture

        viewthroughRenderTexture = new RenderTexture(Screen.width, Screen.height, 24, RenderTextureFormat.DefaultHDR);
        viewthroughRenderTexture.Create();

        // Assign render texture to portal material (cloned)

        viewthroughMaterial = viewthroughRenderer.material;

        viewthroughMaterial.mainTexture = viewthroughRenderTexture;

        // Assign render texture to portal camera

        portalCamera.targetTexture = viewthroughRenderTexture;

        // Cache the main camera

        mainCamera = Camera.main;

        // Generate bounding plane

        var plane = new Plane(normalVisible.forward, transform.position + normalInvisible.forward * 0.01f);
        vectorPlane = new Vector4(plane.normal.x, plane.normal.y, plane.normal.z, plane.distance);

        StartCoroutine(WaitForFixedUpdateLoop());
    }

    private IEnumerator WaitForFixedUpdateLoop()
    {
        var waitForFixedUpdate = new WaitForFixedUpdate();
        while (true)
        {
            yield return waitForFixedUpdate;
            try
            {
                CheckForPortalCrossing();
            }
            catch (Exception e)
            {
                // Catch exceptions so our loop doesn't die whenever there is an error
                Debug.LogException(e);
            }
        }
    }

    private void CheckForPortalCrossing()
    {
        // Clear removal queue

        objectsInPortalToRemove.Clear();

        // Check every touching object

        foreach (var portalableObject in objectsInPortal)
        {
            // If portalable object has been destroyed, remove it immediately

            if (portalableObject == null)
            {
                objectsInPortalToRemove.Add(portalableObject);
                continue;
            }

            //var newPosition = TransformPositionBetweenPortals(this, targetPortal, portalableObject.transform.position);  //
            //var newRotation = TransformRotationBetweenPortals(this, targetPortal, portalableObject.transform.rotation);  //

            // Check if portalable object is behind the portal using Vector3.Dot (dot product)
            // If so, they have crossed through the portal.

            var pivot = portalableObject.transform;
            var directionToPivotFromTransform = pivot.position - transform.position;
            directionToPivotFromTransform.Normalize();
            var pivotToNormalDotProduct = Vector3.Dot(directionToPivotFromTransform, normalVisible.forward);
            if (pivotToNormalDotProduct > 0) continue;

            // Warp object
            if (Time.time - portalableObject.objLastTeleported > portalTeleportCooldown && portalCanTeleport && targetPortal.portalCanTeleport)
            {
                //var m = targetPortal.transform.localToWorldMatrix * transform.worldToLocalMatrix * portalableObject.transform.localToWorldMatrix;

                //Debug.Log("Old rotation: " + portalableObject.transform.rotation.eulerAngles);
                //Debug.Log("New rotation: " + m.rotation.eulerAngles);

                //portalableObject.transform.SetPositionAndRotation(m.GetColumn(3), m.rotation);
                //portalableObject.OnHasTeleported(this, targetPortal, m.GetColumn(3), m.rotation);

                //Debug.Log("Set rotation: " + portalableObject.transform.rotation.eulerAngles);

                ////portalableObject.transform.SetPositionAndRotation(m.GetColumn(3), m.rotation);
                ////portalableObject.OnHasTeleported(this, targetPortal, m.GetColumn(3), m.rotation);

                //var newPosition = TransformPositionBetweenPortals(this, targetPortal, portalableObject.transform.position);
                //var newRotation = TransformRotationBetweenPortals(this, targetPortal, portalableObject.transform.rotation);
                var newPosition = TransformPositionBetweenPortals(this, targetPortal, portalableObject.transform.position);
                var newRotation = TransformRotationBetweenPortals(this, targetPortal, portalableObject.transform.rotation);
                portalableObject.transform.SetPositionAndRotation(newPosition, newRotation);
                portalableObject.OnHasTeleported(this, targetPortal, newPosition, newRotation);

                //if (portalableObject.TryGetComponent<Rigidbody>(out var rb))
                //{
                //    //rb.velocity = m.MultiplyVector(rb.velocity);
                //    //rb.angularVelocity = m.MultiplyVector(rb.angularVelocity);

                //    rb.linearVelocity = newRotation * rb.linearVelocity;
                //    rb.angularVelocity = newRotation * rb.angularVelocity;
                //}

                if (portalableObject.TryGetComponent<Rigidbody>(out var rb))
                {
                    // Rotation difference between portals
                    Quaternion portalDeltaRotation =
                        targetPortal.normalInvisible.rotation *
                        Quaternion.Inverse(this.normalVisible.rotation);

                    // Rotate velocity & angular velocity by portal rotation difference
                    rb.linearVelocity = portalDeltaRotation * rb.linearVelocity;
                    rb.angularVelocity = portalDeltaRotation * rb.angularVelocity;
                }

                portalableObject.objLastTeleported = Time.time;
            }

            // Object is no longer touching this side of the portal

            objectsInPortalToRemove.Add(portalableObject);
        }

        // Remove all objects queued up for removal

        foreach (var portalableObject in objectsInPortalToRemove)
        {
            objectsInPortal.Remove(portalableObject);
        }
    }

    public static bool RaycastRecursive(
    Vector3 position,
    Vector3 direction,
    LayerMask layerMask,
    int maxRecursions,
    out RaycastHit hitInfo,
    float distance)
    {
        return RaycastRecursiveInternal(position,
            direction,
            layerMask,
            maxRecursions,
            out hitInfo,
            0,
            null, 
            distance);
    }

    private static bool RaycastRecursiveInternal(
        Vector3 position,
        Vector3 direction,
        LayerMask layerMask,
        int maxRecursions,
        out RaycastHit hitInfo,
        int currentRecursion,
        GameObject ignoreObject,
        float distance)
    {
        // Ignore a specific object when raycasting.
        // Useful for preventing a raycast through a portal from hitting the target portal from the back,
        // which makes a raycast unable to go through a portal since it'll just be absorbed by the target portal's trigger.

        var ignoreObjectOriginalLayer = 0;
        if (ignoreObject)
        {
            ignoreObjectOriginalLayer = ignoreObject.layer;
            ignoreObject.layer = 2; // Ignore raycast
        }

        // Shoot raycast

        var raycastHitSomething = Physics.Raycast(
            position,
            direction,
            out var hit,
            distance,
            layerMask); // Clamp to max array length

        // Reset ignore

        if (ignoreObject)
            ignoreObject.layer = ignoreObjectOriginalLayer;

        // If no objects are hit, the recursion ends here, with no effect

        if (!raycastHitSomething)
        {
            hitInfo = new RaycastHit(); // Dummy
            return false;
        }

        // If the object hit is a portal, recurse, unless we are already at max recursions

        var portal = hit.collider.GetComponent<Portal>();
        if (portal)
        {
            if (currentRecursion >= maxRecursions)
            {
                hitInfo = new RaycastHit(); // Dummy
                return false;
            }

            // Continue going down the rabbit hole...

            return RaycastRecursiveInternal(
                TransformPositionBetweenPortals(portal, portal.targetPortal, hit.point),
                TransformDirectionBetweenPortals(portal, portal.targetPortal, direction),
                layerMask,
                maxRecursions,
                out hitInfo,
                currentRecursion + 1,
                portal.targetPortal.gameObject,
                distance); // NOT CHECKING FOR PREVIOUS DISTANCE, ADD LATER
        }

        // If the object hit is not a portal, then congrats! We stop here and report back that we hit something.

        hitInfo = hit;
        return true;
    }

    private void LateUpdate()
    {
        if (portalCanTeleport)
        {
            // Calculate portal camera position and rotation

            var virtualPosition = TransformPositionBetweenPortals(this, targetPortal, mainCamera.transform.position);
            var virtualRotation = TransformRotationBetweenPortals(this, targetPortal, mainCamera.transform.rotation);

            // Position camera

            portalCamera.transform.SetPositionAndRotation(virtualPosition, virtualRotation);

            // Calculate projection matrix

            var clipThroughSpace =
                Matrix4x4.Transpose(Matrix4x4.Inverse(portalCamera.worldToCameraMatrix))
                * targetPortal.vectorPlane;

            // Set portal camera projection matrix to clip walls between target portal and portal camera
            // Inherits main camera near/far clip plane and FOV settings

            var obliqueProjectionMatrix = mainCamera.CalculateObliqueMatrix(clipThroughSpace);
            portalCamera.projectionMatrix = obliqueProjectionMatrix;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        var portalableObject = other.GetComponent<PortalableObject>();
        if (portalableObject)
        {
            objectsInPortal.Add(portalableObject);
        }

        //if (Time.time - portalableObject.objLastTeleported > portalableObject.teleportCooldown)
        portalableObject.EnteredPortalSystem();
    }

    private void OnTriggerExit(Collider other)
    {
        var portalableObject = other.GetComponent<PortalableObject>();
        if (portalableObject)
        {
            objectsInPortal.Remove(portalableObject);
        }

        //if (Time.time - portalableObject.objLastTeleported > portalableObject.teleportCooldown)
        portalableObject.ExitedPortalSystem();
    }

    private void OnDestroy()
    {
        // Release render texture from GPU

        viewthroughRenderTexture.Release();

        // Destroy cloned material and render texture

        Destroy(viewthroughMaterial);
        Destroy(viewthroughRenderTexture);
    }


    public void Recalculate()
    {
        // Generate bounding plane

        var plane = new Plane(normalVisible.forward, transform.position + normalInvisible.forward * 0.01f);
        vectorPlane = new Vector4(plane.normal.x, plane.normal.y, plane.normal.z, plane.distance);
    }    


    public void EnablePortal(bool canTeleport)
    {
        portalCanTeleport = canTeleport;

        if (canTeleport)
        {
            viewthroughMaterial.mainTexture = viewthroughRenderTexture;
            portalCamera.enabled = true;
        }
        else
        {
            viewthroughMaterial.mainTexture = portalDisabledTexture;
            portalCamera.enabled = false;
        }
    }

    public void ChangeTargetPortal(Portal target)
    {
        targetPortal = target;
    }










    // -------------------------------------------------


    public bool PlacePortal(Collider wallCollider, Vector3 pos, Quaternion rot)
    {
        testTransform.position = pos;
        testTransform.rotation = rot;
        testTransform.position -= testTransform.forward * 0.001f;

        FixOverhangs();
        FixIntersects();

        //if (CheckOverlap())
        if (true)
        {
            this.wallCollider = wallCollider;
            transform.position = testTransform.position;
            transform.rotation = testTransform.rotation;

            gameObject.SetActive(true);
            IsPlaced = true;
            return true;
        }

        return false;
    }

    // Ensure the portal cannot extend past the edge of a surface.
    private void FixOverhangs()
    {
        var testPoints = new List<Vector3>
        {
            new Vector3(-portalSize.x / 2, 0f, 0.1f),
            new Vector3( portalSize.x / 2, 0f, 0.1f),
            new Vector3(0f, -portalSize.y / 2, 0.1f),
            new Vector3(0f,  portalSize.y / 2, 0.1f)
            //new Vector3(-0.5f,  0.0f, 0.1f),
            //new Vector3( 0.5f,  0.0f, 0.1f),
            //new Vector3( 0.0f, -0.5f, 0.1f),
            //new Vector3( 0.0f,  0.5f, 0.1f)
            //new Vector3(-0.1f,  0.0f, 0.1f),
            //new Vector3( 1.1f,  0.0f, 0.1f),
            //new Vector3( 0.0f, -2.1f, 0.1f),
            //new Vector3( 0.0f,  2.1f, 0.1f)
        };

        var testDirs = new List<Vector3>
        {
             Vector3.right,
            -Vector3.right,
             Vector3.up,
            -Vector3.up
        };

        for (int i = 0; i < 4; ++i)
        {
            RaycastHit hit;
            Vector3 raycastPos = testTransform.TransformPoint(testPoints[i]);
            Vector3 raycastDir = testTransform.TransformDirection(testDirs[i]);

            if (Physics.CheckSphere(raycastPos, 0.05f, placementMask))
            {
                break;
            }
            else if (Physics.Raycast(raycastPos, raycastDir, out hit, 2.1f, placementMask))
            {
                var offset = hit.point - raycastPos;
                testTransform.Translate(offset, Space.World);
            }
        }
    }

    // Ensure the portal cannot intersect a section of wall.
    private void FixIntersects()
    {
        var testDirs = new List<Vector3>
        {
             Vector3.right,
            -Vector3.right,
             Vector3.up,
            -Vector3.up
        };

        var testDists = new List<float> { portalSize.x / 2, portalSize.x / 2, portalSize.y / 2, portalSize.y / 2 };
        //var testDists = new List<float> { 0.5f, 0.5f, 0.5f, 0.5f};
        //var testDists = new List<float> { 1.1f, 1.1f, 2.1f, 2.1f };

        for (int i = 0; i < 4; ++i)
        {
            RaycastHit hit;
            Vector3 raycastPos = testTransform.TransformPoint(0.0f, 0.0f, -0.1f);
            Vector3 raycastDir = testTransform.TransformDirection(testDirs[i]);

            if (Physics.Raycast(raycastPos, raycastDir, out hit, testDists[i], placementMask))
            {
                var offset = (hit.point - raycastPos);
                var newOffset = -raycastDir * (testDists[i] - offset.magnitude);
                testTransform.Translate(newOffset, Space.World);
            }
        }
    }

    // Once positioning has taken place, ensure the portal isn't intersecting anything.
    private bool CheckOverlap()
    {
        var checkExtents = new Vector3(portalSize.x / 2 - 0.1f, portalSize.y / 2 - 0.1f, 0.05f);
        //var checkExtents = new Vector3(0.9f, 1.9f, 0.05f);

        var checkPositions = new Vector3[]
        {
            testTransform.position + testTransform.TransformVector(new Vector3( 0.0f,  0.0f, -0.1f)),       // Center

            testTransform.position + testTransform.TransformVector(new Vector3(-portalSize.x / 2, -portalSize.y / 2, -0.1f)),       // B-L
            testTransform.position + testTransform.TransformVector(new Vector3(-portalSize.x / 2,  portalSize.y / 2, -0.1f)),       // T-L
            testTransform.position + testTransform.TransformVector(new Vector3( portalSize.x / 2, -portalSize.y / 2, -0.1f)),       // B-R
            testTransform.position + testTransform.TransformVector(new Vector3( portalSize.x / 2,  portalSize.y / 2, -0.1f)),       // T-R

            testTransform.position + testTransform.TransformVector(new Vector3(0.0f, 0.0f, 0.2f))                                    // Forward Displacement
        };

        // Ensure the portal does not intersect walls.
        var intersections = Physics.OverlapBox(checkPositions[0], checkExtents, testTransform.rotation, placementMask);

        if (intersections.Length > 1)
        {
            return false;
        }
        else if (intersections.Length == 1)
        {
            // We are allowed to intersect the old portal position.
            if (intersections[0] != collider)
            {
                return false;
            }
        }

        // Ensure the portal corners overlap a surface.
        bool isOverlapping = true;

        for (int i = 1; i < checkPositions.Length - 1; ++i)
        {
            isOverlapping &= Physics.Linecast(checkPositions[i],
                checkPositions[i] + checkPositions[checkPositions.Length - 1], placementMask);
        }

        return isOverlapping;
    }

}