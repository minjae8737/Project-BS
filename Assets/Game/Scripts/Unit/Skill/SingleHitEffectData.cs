using UnityEngine;

[CreateAssetMenu(menuName = "Skill/HitEffect/Single")]
public class SingleHitEffectData : HitEffectData
{
    public override HitEffect CreateHitEffect()
    {
        return new SingleHitEffect();
    }
}