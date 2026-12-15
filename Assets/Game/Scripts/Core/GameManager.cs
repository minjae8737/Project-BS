using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Assertions;

[DefaultExecutionOrder(-1)]
public class GameManager : Singleton<GameManager>
{
    [SerializeField] private StageData stageData;

    private InputController inputController;
    private SceneLoader sceneLoader;
    private int pauseCount;
    private bool isSceneLoading;
    private CancellationTokenSource stageCts;
    private Dictionary<string, BaseInputMode> modeMap;
    
    public event Action CancelUnhandled;

    protected override void Awake()
    {
        base.Awake();
        inputController = GetComponent<InputController>();
        sceneLoader = new SceneLoader();
        modeMap = new();

        modeMap.Add(SceneNames.Boot, BaseInputMode.Menu);
        modeMap.Add(SceneNames.Main, BaseInputMode.Menu);
        modeMap.Add(SceneNames.Stage, BaseInputMode.Gameplay);
        
        Assert.IsNotNull(stageData, "[GameManager] stageData가 null 입니다.");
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
        TransitionToScene(SceneNames.Main).Forget();
    }
    
    private BaseInputMode GetBaseInputMode(string sceneName)
    {
        if (modeMap.TryGetValue(sceneName, out BaseInputMode mode))
        {
            return mode;
        }

        Debug.LogWarning($"[GameManager] 존재하지 않는 씬 요청입니다. {sceneName}");

        return BaseInputMode.Menu;
    }
    
    private void ResetTime()
    {
        pauseCount = 0;
        Time.timeScale = 1;
    }
    
    private void ResetGlobalState()
    {
        inputController.ResetState();
        UIManager.Instance.ClearStack();
        ResetTime();
    }

    private async UniTask TransitionToScene(string sceneName)
    {
        RequestInputBlock();
                
        await sceneLoader.LoadScene(sceneName);
        inputController.SetBaseInputMode(GetBaseInputMode(sceneName));
        
        ResetGlobalState();
    }

    public void RequestReturnToMain()
    {
        stageCts?.Cancel();
    }

    public async UniTaskVoid RequestStartStage()
    {
        if (isSceneLoading) return;

        stageCts = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
        isSceneLoading = true;
        
        try
        {
            try
            {
                while (true)
                {
                    await TransitionToScene(SceneNames.Stage);

                    StageResultChoice resultChoice = await StageManager.Instance.StartStage(stageData, stageCts.Token);

                    if (resultChoice == StageResultChoice.MainMenu) break;
                }
            }
            catch (OperationCanceledException) when(stageCts.IsCancellationRequested && !destroyCancellationToken.IsCancellationRequested) { } // 의도적으로 무시함

            await TransitionToScene(SceneNames.Main);
        }
        finally
        {
            isSceneLoading = false;
            stageCts.Cancel();
            stageCts.Dispose();
            stageCts = null;
        }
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