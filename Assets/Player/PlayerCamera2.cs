using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.ProBuilder;

public class PlayerCamera2 : MonoBehaviour
{
    [SerializeField] private float sensX = 100f;
    [SerializeField] private float sensY = 100f;
    [SerializeField] private float smoothing = 0.05f;

    [SerializeField] private float lookRangeDown = -90f;
    [SerializeField] private float lookRangeUp = 90f;

    [SerializeField] private Transform playerTransform;
    [SerializeField] private InputActionReference mouse;

    private float pitch = 0.0f;

    private Vector2 currentMouseDelta, smoothMouseDelta = Vector2.zero;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        ////float mouseY = mouse.action.ReadValue<Vector2>().x * Time.deltaTime * sensX;
        ////float mouseX = mouse.action.ReadValue<Vector2>().y * Time.deltaTime * sensY;

        ////yRotation += mouseY;
        ////xRotation -= mouseX;

        ////xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        ////transform.rotation = Quaternion.Euler(xRotation, transform.rotation.y, transform.rotation.z);
        ////playerTransform.rotation = Quaternion.Euler(playerTransform.rotation.x, yRotation, playerTransform.rotation.y);

        //mouseY = mouse.action.ReadValue<Vector2>().x * Time.deltaTime * sensX;
        //mouseX -= mouse.action.ReadValue<Vector2>().y * Time.deltaTime * sensY;

        //mouseX = Mathf.Clamp(mouseX, lookRangeDown, lookRangeUp);

        ////transform.rotation = Quaternion.Euler(mouseX, transform.forward.y, transform.forward.z);
        //transform.localRotation = Quaternion.Euler(mouseX, 0, 0);
        //playerTransform.Rotate(Vector3.up * mouseY);


        // Get raw mouse delta
        currentMouseDelta = mouse.action.ReadValue<Vector2>() * Time.deltaTime;

        // Smooth it
        smoothMouseDelta = Vector2.Lerp(smoothMouseDelta, currentMouseDelta, 1f / smoothing);

        // Apply sensitivity
        float mouseX = smoothMouseDelta.x * sensX;
        float mouseY = smoothMouseDelta.y * sensY;

        // Vertical camera pitch (look up/down)
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, lookRangeDown, lookRangeUp);
        transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        // Horizontal player yaw (turn left/right)
        playerTransform.Rotate(Vector3.up * mouseX);

        Debug.DrawRay(transform.position, transform.forward * 3.0f, Color.cyan, Time.deltaTime);
    }
}
