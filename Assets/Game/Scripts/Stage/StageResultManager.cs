using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class StageResultManager
{
    [SerializeField] private StageResultPanel resultPanel;
    private long monsterKillCount;

    public void Init()
    {
        monsterKillCount = 0;
    }

    public void AddKill()
    {
        monsterKillCount++;
        Debug.Log($"[MonsterKillCount] : {monsterKillCount}");
    }

    public void ShowStageResultPanel(IReadOnlyList<AbilitySlot> abilitySlots, int level, float survivalTime)
    {
        List<ResultAbilityDto> abilities = new();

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
    }
}