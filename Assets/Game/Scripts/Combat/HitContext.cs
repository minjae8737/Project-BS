public readonly struct HitContext
{
    public float RawDamage { get; }
    public float CriticalRate { get; }
    public KnockbackContext KnockbackContext { get; }

    public HitContext(float rawDamage, float criticalRate, KnockbackContext knockbackContext)
    {
        RawDamage = rawDamage;
        CriticalRate = criticalRate;
        KnockbackContext = knockbackContext;
    }
}