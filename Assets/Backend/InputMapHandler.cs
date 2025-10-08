using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputMapHandler : MonoBehaviour
{
    private PlayerInput playerInput;
    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
    }

    public void ChangeCurrentInputActionMap()
    {
        //playerInput.SwitchCurrentActionMap()
    }
}
