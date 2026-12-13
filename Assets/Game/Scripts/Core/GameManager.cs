using System;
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
    private bool isSceneLoding;

    public event Action CancelUnhandled;

    protected override void Awake()
    {
        base.Awake();
        inputController = GetComponent<InputController>();
        sceneLoader = new SceneLoader();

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
        sceneLoader.LoadScene(SceneNames.Main).Forget();
    }

    public async UniTaskVoid RequestStartStage()
    {
        if (isSceneLoding) return;
        
        isSceneLoding = true;
        await sceneLoader.LoadScene(SceneNames.Stage);
        isSceneLoding = false;
        
        StageResultChoice resultChoice = await StageManager.Instance.StartStage(stageData);
        Debug.Log($"결과창 선택 : {resultChoice} ");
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