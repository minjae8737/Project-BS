using UnityEngine;

public readonly struct HitEffectContext
{
    public readonly SkillTarget Target;
    public readonly HitContext HitContext;
    public readonly Vector3 HitPosition;
    public readonly float Size;

    public HitEffectContext(SkillTarget target, HitContext hitContext, Vector3 hitPosition, float size)
    {
        Target = target;
        HitContext = hitContext;
        HitPosition = hitPosition;
        Size = size;
    }
}