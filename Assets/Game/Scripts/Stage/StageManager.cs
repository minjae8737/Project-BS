using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public enum StageState
{
    Ready,
    Ongoing,
    End,
}

public enum StageEndReason
{
    Clear,
    PlayerDied,
}

public class StageManager : Singleton<StageManager>
{
    [SerializeField] private UnitManager unitManager;
    [SerializeField] private ExpItemManager expItemManager;
    [SerializeField] private PlayerController playerController;

    [Header("## WaveManager")] 
    [SerializeField] private WaveManager waveManager;

    [Header("## LevelManager")] 
    [SerializeField] private LevelManager levelManager;

    [Header("## LevelUpRewardManager")] 
    [SerializeField] private LevelUpRewardManager levelUpRewardManager;

    [Header("## StageResultManager")]
    [SerializeField] private StageResultManager stageResultManager;

    [SerializeField, Min(0)] private int endDelayMs = 600;

    private StageState state;
    private CancellationTokenSource playCts;
    private CancellationTokenSource endCts;
    private float stageElapsed;
    private UniTaskCompletionSource<StageEndReason> endReasonTcs;
    private UniTaskCompletionSource playerDeathFinishedTcs;
    
    private void Init(CancellationToken token)
    {
        playCts = CancellationTokenSource.CreateLinkedTokenSource(token, destroyCancellationToken);
        endCts = CancellationTokenSource.CreateLinkedTokenSource(token, destroyCancellationToken);

        unitManager.Init(playerController);
        waveManager.Init(unitManager);
        expItemManager.Init(playerController);
        levelManager.Init();
        levelUpRewardManager.Init(playCts.Token, playerController);
        stageResultManager.Init();

        unitManager.PlayerDied += HandlePlayerDied;
        unitManager.PlayerDeathFinished += HandlePlayerDeathFinished;
        unitManager.MonsterDied += HandleMonsterDied;
        unitManager.MonsterDeathFinished += HandleMonsterDeathFinished;
        expItemManager.ExpCollected += HandleExpCollected;
        levelManager.LeveledUp += HandleLeveledUp;
    }

    public async UniTask<StageResultChoice> StartStage(StageData stageData, CancellationToken token)
    {
        Init(token);
        SetState(StageState.Ready);
        StageResultChoice resultChoice = await StageRoutine(stageData);
        
        return resultChoice;
    }

    private async UniTask<StageResultChoice> StageRoutine(StageData stageData)
    {
        StageEndReason endReason = await PlayRoutine(stageData, playCts.Token);
        await EndRoutine(endCts.Token, endReason);
        StageResultChoice resultChoice = await stageResultManager.ShowResultRoutine(
            playerController.Abilities.AbilitySlots,
            levelManager.Level,
            stageElapsed);

        return resultChoice;
    }

    private async UniTask<StageEndReason> PlayRoutine(StageData stageData, CancellationToken token)
    {
        SetState(StageState.Ongoing);
        waveManager.WaveRoutine(token, stageData).Forget();
        waveManager.SpawnEventRoutine(token, stageData);

        UniTaskCompletionSource<StageEndReason> tcs = null;

        try
        {
            tcs = new UniTaskCompletionSource<StageEndReason>();
            endReasonTcs = tcs;

            TickTimer(stageData.LimitTime, token).Forget();
            StageEndReason endReason = await tcs.Task.AttachExternalCancellation(token);

            GameManager.Instance.RequestPause();
            GameManager.Instance.RequestInputBlock();

            return endReason;
        }
        finally
        {
            if (endReasonTcs == tcs) endReasonTcs = null;
            UnsubscribePlayEvents();
            playCts.Cancel();
            playCts.Dispose();
        }
    }

    private async UniTask TickTimer(float stageLimitTime, CancellationToken token)
    {
        stageElapsed = 0f;

        while (stageElapsed < stageLimitTime)
        {
            await UniTask.Yield(PlayerLoopTiming.PostLateUpdate, token);
            stageElapsed += Time.deltaTime;
            waveManager.SetStageElapsed(stageElapsed);
        }

        endReasonTcs?.TrySetResult(StageEndReason.Clear);
    }

    private async UniTask EndRoutine(CancellationToken token, StageEndReason endReason)
    {
        UniTaskCompletionSource tcs = null;

        try
        {
            tcs = new UniTaskCompletionSource();
            playerDeathFinishedTcs = tcs;

            await EndPresentationRoutine(endReason, token, tcs);
            GameManager.Instance.RequestInputUnblock();
            // 끝 멈춤은 씬 전환 때 GameManager가 되돌림
        }
        finally
        {
            if (playerDeathFinishedTcs == tcs) playerDeathFinishedTcs = null;
            UnsubscribeEndEvents();
            endCts.Cancel();
            endCts.Dispose();
        }
    }

    private async UniTask EndPresentationRoutine(StageEndReason endReason, CancellationToken token,
        UniTaskCompletionSource tcs)
    {
        SetState(StageState.End);

        switch (endReason)
        {
            case StageEndReason.Clear:
                Debug.Log("스테이지 클리어!!.");
                break;
            case StageEndReason.PlayerDied:
                Debug.Log("플레이어 사망. 스테이지 실패.");
                await tcs.Task.AttachExternalCancellation(token); // 연출 끝 기다리기
                break;
        }

        await UniTask.Delay(endDelayMs, DelayType.UnscaledDeltaTime, PlayerLoopTiming.PostLateUpdate, token); // 짧은 대기
    }

    private void SetState(StageState state)
    {
        this.state = state;
    }

    private void UnsubscribePlayEvents()
    {
        unitManager.PlayerDied -= HandlePlayerDied;
        unitManager.MonsterDied -= HandleMonsterDied;
        unitManager.MonsterDeathFinished -= HandleMonsterDeathFinished;
        expItemManager.ExpCollected -= HandleExpCollected;
        levelManager.LeveledUp -= HandleLeveledUp;
    }

    private void UnsubscribeEndEvents()
    {
        unitManager.PlayerDeathFinished -= HandlePlayerDeathFinished;
    }

    private void HandlePlayerDied()
    {
        endReasonTcs?.TrySetResult(StageEndReason.PlayerDied);
    }

    private void HandlePlayerDeathFinished()
    {
        playerDeathFinishedTcs?.TrySetResult();
    }

    private void HandleMonsterDied(MonsterController monster)
    {
        stageResultManager.AddKill();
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

    #region Debug

    //FIXME
    [ContextMenu("PlayerDied")]
    private void PlayerDiedFromInspector()
    {
        HandlePlayerDied();
    }

    [ContextMenu("DeathFinished")]
    private void PlayerDeathFinishedFromInspector()
    {
        HandlePlayerDeathFinished();
    }

    [ContextMenu("ShowResult")]
    private void ShowResultFromInspector()
    {
        stageResultManager.ShowResultRoutine(
            playerController.Abilities.AbilitySlots,
            levelManager.Level,
            stageElapsed).Forget();
    }

    #endregion
}