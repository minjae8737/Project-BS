using System;
using UnityEngine;

[Serializable]
public class StageResultManager
{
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
}