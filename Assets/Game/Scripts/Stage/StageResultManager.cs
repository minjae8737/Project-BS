using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

[Serializable]
public class StageResultManager
{
    [SerializeField] private StageResultPanel resultPanel;
    private long monsterKillCount;
    private UniTaskCompletionSource<StageResultChoice> selectionTcs;
    
    public void Init()
    {
        monsterKillCount = 0;
    }

    public void AddKill()
    {
        monsterKillCount++;
        Debug.Log($"[MonsterKillCount] : {monsterKillCount}");
    }

    public async UniTask<StageResultChoice> ShowResultRoutine(IReadOnlyList<AbilitySlot> abilitySlots, int level, float survivalTime)
    {
        List<ResultAbilityDto> abilities = new();
        UniTaskCompletionSource<StageResultChoice> tcs = null;
        
        foreach (AbilitySlot slot in abilitySlots)
        {
            ResultAbilityDto dto = new ResultAbilityDto()
            {
                Level = slot.Level,
                DisplayName = slot.Data.DisplayName,
                Icon = slot.Data.Icon
            };
            abilities.Add(dto);
        }

        StageResult stageResult = new StageResult(
            killCount: monsterKillCount,
            level: level,
            survivalTime: survivalTime,
            ownedAbilities: abilities);

        resultPanel.SetResult(stageResult);

        UIManager.Instance.Open(resultPanel);
        
        try
        {
            tcs = new UniTaskCompletionSource<StageResultChoice>();
            selectionTcs = tcs;
            resultPanel.ChoiceSelected += HandleStageResultChoiceSelected;

            StageResultChoice resultChoice = await tcs.Task.AttachExternalCancellation(resultPanel.destroyCancellationToken);

            return resultChoice;
        }
        finally
        {
            if (selectionTcs == tcs) selectionTcs = null;
            resultPanel.ChoiceSelected -= HandleStageResultChoiceSelected;
        }
    }
    
    private void HandleStageResultChoiceSelected(StageResultChoice choice)
    {
        selectionTcs?.TrySetResult(choice);
    }
}