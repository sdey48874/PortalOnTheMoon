using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCamera : MonoBehaviour
{

    [Header("Sensitivity")]
    [SerializeField] public float sensX;
    [SerializeField] public float sensY;

    [Header("Backend")]
    [SerializeField] private Transform orientation;
    [SerializeField] private InputActionReference mouseControl;

    [SerializeField] public bool cursorEnabled = false;

    //[Header("Portal Control")]
    //[SerializeField] private PortalCamera portalA;
    //[SerializeField] private PortalCamera portalB;

    float yRotation, xRotation;

    void Start()
    {
        if (!cursorEnabled)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }


    void Update()
    {
        float mouseY = mouseControl.action.ReadValue<Vector2>().x * Time.deltaTime * sensX;
        float mouseX = mouseControl.action.ReadValue<Vector2>().y * Time.deltaTime * sensY;

        yRotation += mouseY;
        xRotation -= mouseX;

        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        orientation.rotation = Quaternion.Euler(0, yRotation, 0);

        //portalA.Render();
        //portalB.Render();
    }
}
