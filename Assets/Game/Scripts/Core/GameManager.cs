using System;
using UnityEngine;

[DefaultExecutionOrder(-1)]
public class GameManager : Singleton<GameManager>
{
    private InputController inputController;
    private int pauseCount;

    public event Action CancelUnhandled; 

    protected override void Awake()
    {
        base.Awake();
        inputController = GetComponent<InputController>();
    }

    private void OnEnable()
    {
        inputController.CancelUnhandled += HandleCancelUnhandled;
    }

    private void OnDisable()
    {
        inputController.CancelUnhandled -= HandleCancelUnhandled;
    }

    private void Start()
    {
        //FIXME 씬 추가되면 변경
        StageManager.Instance.Init();
    }

    public void RequestPause()
    {
        if (pauseCount == 0)
        {
            Time.timeScale = 0;
            inputController.SetPaused(true);
        }

        pauseCount++;
    }

    public void RequestResume()
    {
        pauseCount--;

        if (pauseCount < 0)
        {
            pauseCount = 0;
            Debug.LogError("[GameManager] 중복된 Resume 요청이 있습니다.", this);
        }
        else if (pauseCount == 0)
        {
            Time.timeScale = 1;
            inputController.SetPaused(false);
        }
    }

    public void RequestInputBlock()
    {
        inputController.Block();
    }

    public void RequestInputUnblock()
    {
        inputController.Unblock();
    }

    private void HandleCancelUnhandled()
    {
        CancelUnhandled?.Invoke();
        Debug.Log("[GameManager] UnhandledCancel 발생.");
    }
    
    #region Debug

    [ContextMenu("Input/Pause")]
    private void PauseFromInspector()
    {
        RequestPause();
    }

    [ContextMenu("Input/Resume")]
    private void ResumeFromInspector()
    {
        RequestResume();
    }

    [ContextMenu("Input/Block")]
    private void BlockFromInspector()
    {
        RequestInputBlock();
    }

    [ContextMenu("Input/Unblock")]
    private void UnblockFromInspector()
    {
        RequestInputUnblock();
    }

    #endregion
}