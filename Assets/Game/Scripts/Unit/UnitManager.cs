using System;
using UnityEngine;
using UnityEngine.Assertions;

public class UnitManager : MonoBehaviour
{
    [SerializeField] private StatRulesData statRulesData;
    [SerializeField] private SpawnPositionCalculator posCalculator;
    [SerializeField, Min(0)] private float spawnRange = 20f;
    [SerializeField, Min(0)] private float relocateRange = 50f;
    private MonsterManager monsterManager;
    private PlayerController playerController;

    public int MonsterCount => monsterManager.MonsterCount;

    public event Action PlayerDied; 
    public event Action PlayerDeathFinished;
    public event Action<MonsterController> MonsterDied;
    public event Action<MonsterController> MonsterDeathFinished;

    private void Awake()
    {
        monsterManager = GetComponent<MonsterManager>();
        
        Assert.IsNotNull(monsterManager, $"{gameObject.name} 에 MonsterManager가 할당되어야 합니다.");
        Assert.IsNotNull(statRulesData, $"{gameObject.name} 에 MinStatData가 할당되어야 합니다.");
        Assert.IsTrue(spawnRange + posCalculator.MinSpawnDistance + 10f <= relocateRange, $"{gameObject.name} relocateRange가 (spawnRange + MinSpawnDistance) 보다 짧습니다.");
    }

    public void Init(PlayerController playerController)
    {
        this.playerController = playerController;
        
        Assert.IsNotNull(playerController, $"{gameObject.name} 에 PlayerController가 할당되어야 합니다.");
        
        monsterManager.Init(statRulesData, playerController, relocateRange);
        playerController.Init(statRulesData);
        
        playerController.Died += HandlePlayerDied;
        playerController.DeathFinished += HandlePlayerDeathFinished;
    }

    private void OnEnable()
    {
        monsterManager.MonsterOutOfRange += HandleMonsterOutOfRange;
        monsterManager.MonsterDied += HandleMonsterDied;
        monsterManager.MonsterDeathFinished += HandleMonsterDeathFinished;
    }

    private void OnDisable()
    {
        monsterManager.MonsterOutOfRange -= HandleMonsterOutOfRange;
        monsterManager.MonsterDied -= HandleMonsterDied;
        monsterManager.MonsterDeathFinished -= HandleMonsterDeathFinished;

        if (playerController != null)
        {
            playerController.Died -= HandlePlayerDied;
            playerController.DeathFinished -= HandlePlayerDeathFinished;
        }
    }

    public void SpawnMonster(MonsterType type, MonsterScaling monsterScaling)
    {
        if (posCalculator.TryGetMonsterPosition(playerController.transform.position, spawnRange, out var position))
        {
            monsterManager.Spawn(type, position, monsterScaling);
        }
        else
        {
            Debug.LogWarning("[UnitManager] 몬스터 소환에 실패했습니다.");
        }
    }

    private void HandleMonsterOutOfRange(MonsterController monster)
    {
        Vector3 playerMoveDir = playerController.MoveDir;
        
        if (posCalculator.TryGetMonsterRelocatePosition(
                playerController.transform.position,
                playerMoveDir, 
                spawnRange,
                out var position))
        {
            monsterManager.Relocate(monster, position);
        }
    }
    
    private void HandlePlayerDied()
    {
        PlayerDied?.Invoke();
    }

    private void HandlePlayerDeathFinished()
    {
        PlayerDeathFinished?.Invoke();
    }
    
    private void HandleMonsterDied(MonsterController monster)
    {
        MonsterDied?.Invoke(monster);
    }

    private void HandleMonsterDeathFinished(MonsterController monster)
    {
        MonsterDeathFinished?.Invoke(monster);
    }
}