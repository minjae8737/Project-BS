using UnityEngine;

public static class DamageCalculator
{
    private const int CriticalDamage = 2;
    
    public static int CalculateDamage(float rawDamage, float defencePercent, bool isCritical)
    {
        int damage = Mathf.Max(Mathf.CeilToInt(rawDamage * (1 - defencePercent / 100f)), 0);
        if (isCritical)
            damage *= CriticalDamage;

        return damage;
    }

    public static bool DecideIsCritical(float criticalRate)
    {
        if (criticalRate <= 0f) return false;
        if (criticalRate >= 100f) return true;

        return Random.Range(0f, 100f) <= criticalRate;
    }
}