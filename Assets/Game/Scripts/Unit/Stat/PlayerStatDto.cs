public struct PlayerStatDto
{
    public float AttackPower;          // 공격력
    public float CriticalRate;         // 치명타율
    public float CooldownReduction;   // 쿨타임 감소
    public float Area;                // 효과 크기
    public int Amount;                // 개수

    public PlayerStatDto(float attackPower, float criticalRate, float cooldownReduction, float area, int amount)
    {
        AttackPower = attackPower;
        CriticalRate = criticalRate;
        CooldownReduction = cooldownReduction;
        Area = area;
        Amount = amount;
    }
}