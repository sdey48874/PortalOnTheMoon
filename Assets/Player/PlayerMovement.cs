using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{

    [SerializeField] private Transform playerCamera;
    [SerializeField] private Transform playerCameraPosition;

    [Header("Movement")]
    [HideInInspector] public float moveSpeed;
    [SerializeField] private float sprintSpeed;
    [SerializeField] private float walkSpeed;

    [SerializeField] private float groundDrag;

    [Header("Jumping")]
    [SerializeField] private float jumpForce;
    [SerializeField] private float jumpCooldown;
    [SerializeField] private float airMultiplier;
    bool readyToJump = true;

    [Header("Crouching")]
    [SerializeField] private float crouchSpeed;
    [SerializeField] private float crouchYScale;
    //[SerializeField] private float crouchShrinkAmount; ---Implement Later
    private float startYScale;

    [Header("Ground Check")]
    [SerializeField] private float playerHeight = 1.0f;
    [SerializeField] private LayerMask isGround;
    [SerializeField] private LayerMask isNotGround;
    bool grounded;

    [SerializeField] private float portalCorrectionDeltaAngle = 10.0f;

    [Header("Backend")]
    public Transform orientation;
    [SerializeField] private float cameraFollowSpeed = 27f;

    [Header("Keybinds")]
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference jumpKey;
    [SerializeField] private InputActionReference sprintKey;
    [SerializeField] private InputActionReference crouchKey;

    float horizontalInput;
    float verticalInput;

    bool groundCheck1;

    public MovementState state;
    public enum MovementState
    {
        walking,
        sprinting,
        crouching,
        air
    }

    Rigidbody rb;

    Vector3 moveDirection;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        startYScale = transform.localScale.y;
    }


    void Update()
    {
        //if (!Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f, isNotGround))
        //    grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f, isGround);
        //else
        //    grounded = false;
        //grounded = !Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f, isNotGround);

        //if (ground.transform.gameObject.layer != )
        //    grounded = false;

        //if (!grounded && !groundCheck1)
        //    grounded = true;

        grounded = Physics.SphereCast(transform.position, 0.3f, Vector3.down, out RaycastHit hit, playerHeight * 0.5f + 0.2f, isGround);

        Vector3 slopeNormal = hit.normal;
        Vector3 moveDir = Vector3.ProjectOnPlane(orientation.forward * verticalInput + orientation.right * horizontalInput, slopeNormal);

        playerCamera.position = Vector3.Lerp(playerCamera.position, playerCameraPosition.position, Time.deltaTime * cameraFollowSpeed);

        myInput();
        //speedControl();
        StateHandler();

        if (grounded)
        {
            rb.linearDamping = groundDrag;

            //if (move.action.ReadValue<Vector2>().magnitude == 0)
            //    rb.linearDamping = 10;
        }

        else
            rb.linearDamping = 0;

        if (jumpKey.action.IsPressed() && readyToJump && grounded)
        {
            readyToJump = false;
            jump();

            Invoke(nameof(resetJump), jumpCooldown);
        }

        if (crouchKey.action.WasPressedThisFrame())
        {
            transform.localScale = new Vector3(transform.localScale.x, crouchYScale, transform.localScale.z);
            rb.AddForce(Vector3.down * 5, ForceMode.Impulse);
            //transform.position = new Vector3(transform.position.x, transform.position.y - startYScale - playerHeight * crouchYScale, transform.position.z);
        }

        if (crouchKey.action.WasReleasedThisFrame() || jumpKey.action.WasPressedThisFrame())
        {
            transform.localScale = new Vector3(transform.localScale.x, startYScale, transform.localScale.z);
            //transform.position = new Vector3(transform.position.x, transform.position.y + startYScale - playerHeight * crouchYScale, transform.position.z);
        }
    }

    void FixedUpdate()
    {
        movePlayer();
        speedControl();

        Quaternion.RotateTowards(transform.rotation, Quaternion.Euler(Vector3.up), portalCorrectionDeltaAngle);
    }

    void myInput()
    {
        horizontalInput = move.action.ReadValue<Vector2>().x;
        verticalInput = move.action.ReadValue<Vector2>().y;
    }

    void movePlayer()
    {
        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;

        if (grounded)
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);

        else if (!grounded)
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f * airMultiplier, ForceMode.Force);
    }

    void speedControl()
    {
        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);

        if (flatVel.magnitude > moveSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * moveSpeed;
            rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
        }
    }

    void jump()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);

        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }

    void resetJump()
    {
        readyToJump = true;
    }

    void StateHandler()
    {
        if (crouchKey.action.IsPressed())
        {
            state = MovementState.crouching;
            moveSpeed = crouchSpeed;
        }

        else if (grounded && sprintKey.action.IsPressed() && !crouchKey.action.IsPressed())
        {
            state = MovementState.sprinting;
            moveSpeed = sprintSpeed;
        }
        else if (grounded)
        {
            state = MovementState.walking;
            moveSpeed = walkSpeed;
        }
        else
        {
            state = MovementState.air;
        }
    }

    void OnCollisionStay(Collision collisionInfo)
    {
        //Debug.Log("??");
        // Debug-draw all contact points and normals
        foreach (ContactPoint contact in collisionInfo.contacts)
        {
            Debug.DrawRay(contact.point, contact.normal, Color.white);
        }
    }
}
