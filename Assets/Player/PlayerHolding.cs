using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHolding : MonoBehaviour
{
    [SerializeField] private InputActionReference holdKey;
    [SerializeField] private Transform playerOrientation;
    [SerializeField] private Transform grabPoint;
    [SerializeField] private Transform cameraPosition;
    [SerializeField] private float maxReachDistance;
    [SerializeField] private float reachForce;
    [SerializeField] private float minReleaseDistance;
    [SerializeField] private LayerMask grabbable;

    private Rigidbody heldObjectRB;
    private Transform heldObjectTransform;
    private Vector3 objectOffset;
    private bool objHeld = false;
    private float initalObjDrag;


    void Update()
    {
        if (holdKey.action.WasPressedThisFrame())
        {
            if (objHeld)
            {
                heldObjectRB.linearDamping = initalObjDrag;
                heldObjectRB.linearVelocity = new Vector3(0, 0, 0);
                heldObjectRB.angularVelocity = new Vector3(0, 0, 0);
                objHeld = false;
                return;
            }

            RaycastHit hit;
            //bool gotcha = Physics.Raycast(cameraPosition.position, grabPoint.forward, out hit, maxReachDistance, grabbable);
            bool gotcha = Portal.RaycastRecursive(cameraPosition.position, grabPoint.forward, grabbable, 2, out hit, maxReachDistance);

            if (gotcha)
            {
                PedestalButton objClickButton = hit.transform.gameObject.GetComponent<PedestalButton>();

                if (hit.rigidbody)
                {
                    heldObjectRB = hit.rigidbody;
                    heldObjectTransform = hit.transform;
                    objHeld = true;
                    initalObjDrag = hit.rigidbody.linearDamping;
                }
                else if (objClickButton)
                {
                    objClickButton.Trigger();
                }
            }
            
        }
    }

    private void FixedUpdate()
    {
        if (objHeld)
        {
            //heldObjectRB.Move(grabPoint.position, playerOrientation.rotation);

            objectOffset = grabPoint.position - heldObjectTransform.position;
            heldObjectRB.AddForce(objectOffset * reachForce, ForceMode.Impulse);

            heldObjectRB.linearDamping = 15;
        }
    }
}
