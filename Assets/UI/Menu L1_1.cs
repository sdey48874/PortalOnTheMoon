using UnityEngine;
using UnityEngine.InputSystem;

public class MenuL1_1 : MonoBehaviour
{
    [SerializeField] GameObject previousMenu;
    [SerializeField] GameObject currentMenu;
    [SerializeField] GameObject nextMenu;

    [SerializeField] InputActionAsset thisMenuActionMap;
    [SerializeField] InputActionMap playerActionMap;
    public void QuitGame()
    {
        Application.Quit();
    }

    public void PreviousMenu()
    {
        currentMenu.SetActive(false);
        previousMenu.SetActive(true);
    }
    public void EnablePlayerActionMap()
    {
        if (playerActionMap.enabled)
            return;
        playerActionMap.Enable();
        thisMenuActionMap.Disable();
    }
    public void EnableMenuActionMap()
    {
        if (thisMenuActionMap.enabled)
            return;
        playerActionMap.Disable();
        thisMenuActionMap.Enable();
    }
}
