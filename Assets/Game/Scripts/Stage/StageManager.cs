using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Assertions;

public enum StageState
{
    Ready,
    Ongoing,
    Pause,
    End,
}

public enum StageStateEndType
{
    Clear,
    PlayerDied,
}

public class StageManager : Singleton<StageManager>
{
    [SerializeField] private StageData stageData;
    [SerializeField] private UnitManager unitManager;
    [SerializeField] private ExpItemManager expItemManager;
    [SerializeField] private PlayerController playerController;

    [Header("## WaveManager")] 
    [SerializeField] private WaveManager waveManager;

    [Header("## LevelManager")] 
    [SerializeField] private LevelManager levelManager;

    [Header("## LevelUpRewardManager")] 
    [SerializeField] private LevelUpRewardManager levelUpRewardManager;

    private StageState state;
    private CancellationTokenSource stageCts;
    private float stageElapsed;
    private UniTaskCompletionSource<StageStateEndType> endTypeTcs;

    protected override void Awake()
    {
        base.Awake();

        Assert.IsNotNull(stageData, "[StageManager] stageData가 null 입니다.");
    }

    public void Init()
    {
        stageCts = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);

        unitManager.Init(playerController);
        waveManager.Init(unitManager);
        expItemManager.Init(playerController);
        levelManager.Init();
        levelUpRewardManager.Init(stageCts.Token, playerController);

        unitManager.PlayerDied += HandlePlayerDied;
        unitManager.MonsterDeathFinished += HandleMonsterDeathFinished;
        expItemManager.ExpCollected += HandleExpCollected;
        levelManager.LeveledUp += HandleLeveledUp;
        
        //FIXME Test 코드
        SetState(StageState.Ready);
        StageRoutine(stageCts.Token).Forget();
    }

    public async UniTaskVoid StageRoutine(CancellationToken token)
    {
        SetState(StageState.Ongoing);
        waveManager.WaveRoutine(stageCts.Token, stageData).Forget();
        waveManager.SpawnEventRoutine(stageCts.Token, stageData);

        UniTaskCompletionSource<StageStateEndType> tcs = null;

        try
        {
            tcs = new UniTaskCompletionSource<StageStateEndType>();
            endTypeTcs = tcs;

            TickTimer(stageCts.Token).Forget();
            StageStateEndType endType = await tcs.Task.AttachExternalCancellation(stageCts.Token);
            EndStage(endType);
        }
        finally
        {
            if (endTypeTcs == tcs) endTypeTcs = null;
            stageCts.Cancel();
            stageCts.Dispose();
        }
    }

    private async UniTask TickTimer(CancellationToken token)
    {
        stageElapsed = 0f;
        float stageLimitTime = stageData.LimitTime;

        while (stageElapsed < stageLimitTime)
        {
            await UniTask.Yield(PlayerLoopTiming.PostLateUpdate, token);
            stageElapsed += Time.deltaTime;
            waveManager.SetStageElapsed(stageElapsed);
        }
        
        endTypeTcs?.TrySetResult(StageStateEndType.Clear);
    }

    private void SetState(StageState state)
    {
        this.state = state;
    }

    private void EndStage(StageStateEndType endType)
    {
        SetState(StageState.End);

        switch (endType)
        {
            case StageStateEndType.Clear:
                Debug.Log("스테이지 클리어!!.");
                break;
            case StageStateEndType.PlayerDied:
                Debug.Log("플레이어 사망. 스테이지 실패.");
                break;
        }
        
        unitManager.PlayerDied -= HandlePlayerDied;
        unitManager.MonsterDeathFinished -= HandleMonsterDeathFinished;
        expItemManager.ExpCollected -= HandleExpCollected;
        levelManager.LeveledUp -= HandleLeveledUp;
    }

    private void HandlePlayerDied()
    {
        endTypeTcs?.TrySetResult(StageStateEndType.PlayerDied);
    }

    private void HandleMonsterDeathFinished(MonsterController monster)
    {
        expItemManager.Spawn(monster.transform.position, monster.DropExp);
    }

    private void HandleExpCollected(int exp)
    {
        levelManager.AddExp(exp);
    }

    private void HandleLeveledUp(int level)
    {
        levelUpRewardManager.AddPendingReward();
    }
}