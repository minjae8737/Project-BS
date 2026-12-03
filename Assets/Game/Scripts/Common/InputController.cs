using UnityEngine;
using UnityEngine.InputSystem;

public class InputController : MonoBehaviour
{
    private InputActionMap playerActionMap;
    private InputActionMap uiActionMap;
    private InputActionMap systemActionMap;
    private InputActionMap testActionMap;

    private int blockCount;
    private bool isPaused;

    private void Awake()
    {
        playerActionMap = InputSystem.actions.FindActionMap(InputActionNames.PlayerMapName, throwIfNotFound: true);
        uiActionMap = InputSystem.actions.FindActionMap(InputActionNames.UIMapName, throwIfNotFound: true);
        systemActionMap = InputSystem.actions.FindActionMap(InputActionNames.SystemMapName, throwIfNotFound: true);
        testActionMap = InputSystem.actions.FindActionMap(InputActionNames.TestMapName, throwIfNotFound: true);

        blockCount = 0;
        isPaused = false;
        testActionMap.Disable();

        ApplyMapState();
    }
    
    public void SetPaused(bool isPaused)
    {
        this.isPaused = isPaused;
        ApplyMapState();
    }

    public void Block()
    {
        blockCount++;
        ApplyMapState();
    }

    public void Unblock()
    {
        blockCount--;
        
        if (blockCount < 0)
        {
            Debug.LogError("[InputController] 중복된 Unblock 요청이 있습니다.", this);
            blockCount = 0;
        }

        ApplyMapState();
    }

    private void ApplyMapState()
    {
        if (blockCount > 0)
        {
            playerActionMap.Disable();
            uiActionMap.Disable();
            systemActionMap.Disable();
        }
        else if (isPaused)
        {
            playerActionMap.Disable();
            uiActionMap.Enable();
            systemActionMap.Enable();
        }
        else 
        {
            playerActionMap.Enable();
            uiActionMap.Disable();
            systemActionMap.Enable();
        }
    }
}