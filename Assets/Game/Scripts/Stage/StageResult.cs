using System.Collections.Generic;

public struct StageResult
{
    public long KillCount;
    public float SurvivalTime;
    public int Level;
    public List<ResultAbilityDto> OwnedAbilities;

    public StageResult(long killCount, float survivalTime, int level, List<ResultAbilityDto> ownedAbilities)
    {
        KillCount = killCount;
        SurvivalTime = survivalTime;
        Level = level;
        OwnedAbilities = ownedAbilities;
    }
}