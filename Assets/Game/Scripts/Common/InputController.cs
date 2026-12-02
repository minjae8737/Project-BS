using UnityEngine;
using UnityEngine.InputSystem;

public class InputController : MonoBehaviour
{
    private InputActionMap playerActionMap;
    private InputActionMap uiActionMap;
    private InputActionMap cancelActionMap;

    private void Awake()
    {
        playerActionMap = InputSystem.actions.FindActionMap(InputActionNames.PlayerMapName, throwIfNotFound: true);
        uiActionMap = InputSystem.actions.FindActionMap(InputActionNames.UIMapName, throwIfNotFound: true);
        cancelActionMap = InputSystem.actions.FindActionMap(InputActionNames.CancelMapName, throwIfNotFound: true);
    }

    public void OnUIMode()
    {
        playerActionMap.Disable();
        uiActionMap.Enable();
    }

    public void OnPlayerMode()
    {
        playerActionMap.Enable();
        uiActionMap.Disable();
    }
}