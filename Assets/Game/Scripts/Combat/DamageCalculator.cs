using UnityEngine;

public static class DamageCalculator
{
    public static int CalculateDamage(float rawDamage, float defencePercent)
    {
        return Mathf.Max(Mathf.CeilToInt(rawDamage * (1 - defencePercent / 100f)), 0);
    }
}