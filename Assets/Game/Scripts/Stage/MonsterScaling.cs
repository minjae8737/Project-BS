public readonly struct MonsterScaling
{
    public float MaxHpBonusPercent { get; }
    public float AttackPowerBonusPercent { get; }

    public MonsterScaling(float maxHpBonusPercent, float attackPowerBonusPercent)
    {
        MaxHpBonusPercent = maxHpBonusPercent;
        AttackPowerBonusPercent = attackPowerBonusPercent;
    }
}