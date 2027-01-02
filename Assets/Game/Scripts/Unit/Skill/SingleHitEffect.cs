public class SingleHitEffect : HitEffect
{
    public override void Execute(HitEffectContext effectContext)
    {
        effectContext.Target.TakeDamage(effectContext.HitContext);
    }
}