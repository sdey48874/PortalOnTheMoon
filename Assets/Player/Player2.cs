using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class Player2 : MonoBehaviour
{
    // +--------------------------------------------------+
    // | Inspector                                        |
    // +--------------------------------------------------+

    [Header("Calibration")]
    [SerializeField] private float moveForce = 80;
    [SerializeField] private float moveSpeed = 7;
    [SerializeField] private float airMultiplier = 0.2f;
    [SerializeField] private float airDrag = 0.0f;
    [SerializeField] private float jumpCoolDown = 0.05f;
    //[SerializeField] private float jumpForce = 5.0f;
    [SerializeField] private float jumpHeight = 1.0f;
    [SerializeField] private float groundDrag = 7.0f;
    [SerializeField] private float sphereCastRadius = 0.5f;
    [SerializeField] private float sphereCastDist = 0.05f;

    [Header("Keybinds")]
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference jumpKey;
    [SerializeField] private InputActionReference crouchKey;

    [Header("Fineties")]
    [SerializeField] private LayerMask isGround = 0;
    [SerializeField] private float portalCorrectionDeltaAngle = 10.0f;



    private float horizontalInput, verticalInput = 0.0f;        // Buffer the inputs
    private Vector3 moveDirection;

    private Rigidbody rb;

    public bool lockGrounded = false;
    public bool grounded = true;
    private bool readyToJump = true;
    [HideInInspector] public float movementMultiplier = 1.0f;

    private RaycastHit hit;

    //private float transformPrevY = 0.0f;

    // +---------------------------------------------------+
    // | Debug                                             |
    // +---------------------------------------------------+

    Vector3 prevPosition;



    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        prevPosition = transform.position;
    }

    private void Update()
    {
        HandleInput();

        //Debug.DrawLine(transform.position, prevPosition, Color.darkGoldenRod, 1.5f);
        prevPosition = transform.position;

        //transformPrevY = transform.rotation.eulerAngles.z;
    }

    private void LateUpdate()
    {
        //Debug.Log(transformPrevY);

        transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0);

        //transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.Euler(Vector3.up), portalCorrectionDeltaAngle);

        //transform.rotation = Quaternion.Euler(transform.up.x, transformPrevY, transform.up.z);
    }

    private void FixedUpdate()
    {
        //grounded = Physics.SphereCast(transform.position, sphereCastRadius, -transform.up, out hit, sphereCastDist + transform.localScale.y / 2, isGround);
        grounded = Physics.Raycast(new Vector3(transform.position.x, transform.position.y - transform.localScale.y / 2, transform.position.z), -transform.up, out hit, sphereCastDist + transform.localScale.y / 2, isGround);
        
        if (lockGrounded == true)
        {
            grounded = true;
        }

        HandleMovement();

        //float singleStep = portalCorrectionDeltaAngle * Time.deltaTime;

        //Vector3 temp1 = Vector3.RotateTowards(transform.up, Vector3.up, singleStep, 0f);

        //transform.rotation = Quaternion.LookRotation(new Vector3(temp1.x, transform.up.y, temp1.z));

        //    Vector3 predictedUp = Quaternion.AngleAxis(
        //    rb.angularVelocity.magnitude * Mathf.Rad2Deg * stability / portalCorrectionDeltaAngle,
        //    rb.angularVelocity
        //) * transform.up;

        //    Vector3 torqueVector = Vector3.Cross(predictedUp, Vector3.up);
        //    rb.AddTorque(torqueVector * portalCorrectionDeltaAngle * portalCorrectionDeltaAngle);
    }



    private void HandleInput()
    {
        horizontalInput += move.action.ReadValue<Vector2>().x;
        verticalInput += move.action.ReadValue<Vector2>().y;

        if (jumpKey.action.IsPressed() && readyToJump && grounded)
        {
            readyToJump = false;
            Jump();

            Invoke(nameof(ResetJump), jumpCoolDown);
        }
    }

    private void HandleMovement()
    {
        movementMultiplier = grounded ? 1f : airMultiplier;

        moveDirection = (transform.right * horizontalInput + transform.forward * verticalInput).normalized * movementMultiplier;

        rb.AddForce(moveDirection * moveForce, ForceMode.Force);

        horizontalInput = verticalInput = 0;

        if (grounded)
        {
            rb.linearDamping = groundDrag;
            Debug.DrawLine(transform.position, prevPosition, Color.wheat, 1f);
        }
        else
        {
            rb.linearDamping = airDrag;
        }

        Vector3 flatVel = new(rb.linearVelocity.x, 0, rb.linearVelocity.z);

        //Debug.Log(flatVel.magnitude);

        if (flatVel.magnitude > moveSpeed)
        {
            //Debug.Log("PLAYER TOO FAST!!!!!");
            Vector3 limitedVel = flatVel.normalized * moveSpeed;
            rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
        }
    }

    private void Jump()
    {
        rb.AddForce(0, Mathf.Sqrt(2f * -Physics.gravity.y * jumpHeight), 0, ForceMode.Impulse);
    }

    private void ResetJump()
    {
        readyToJump = true;
    }    
}
