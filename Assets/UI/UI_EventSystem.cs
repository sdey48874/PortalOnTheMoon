using UnityEngine;
using UnityEngine.InputSystem;

public class UI_EventSystem : MonoBehaviour
{
    [SerializeField] GameObject gamePlayMenu;
    [SerializeField] GameObject menuL1_1;
    [SerializeField] private InputActionReference menuKey;

    private bool UIEnabled = false;

    private PlayerInput playerInput;

    void Start()
    {
        //playerInput.actions["Cancel"].performed += ToggleUI;
        menuKey.action.performed += ToggleUI;

        playerInput = GetComponent<PlayerInput>();
        DisableAllMenus();
        gamePlayMenu.SetActive(true);
    }

    public void EnableMenuL1_1()
    {
        DisableAllMenus();
        menuL1_1.SetActive(true);
        GameMenuOff();
    }

    public void EnableGamePlayMenu()
    {
        DisableAllMenus();
        gamePlayMenu.SetActive(true);
        GameMenuOn();
    }

    private void DisableAllMenus()
    {
        gamePlayMenu.SetActive(false);
        menuL1_1.SetActive(false);
        GameMenuOn();
    }

    private void GameMenuOff()
    {
        playerInput.SwitchCurrentActionMap("UI");
    }

    private void GameMenuOn()
    {
        playerInput.SwitchCurrentActionMap("Player");
    }

    public void ToggleUI(InputAction.CallbackContext context)
    {
        //Debug.Log("ESC Pressed!");

        UIEnabled = !UIEnabled;

        if (!UIEnabled)
        {
            EnableGamePlayMenu();
            Time.timeScale = 1;
        }
        else
        {
            EnableMenuL1_1();
            Time.timeScale = 0;
        }
    }
}
