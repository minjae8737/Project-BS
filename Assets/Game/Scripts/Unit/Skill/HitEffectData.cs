using UnityEngine;

public abstract class HitEffectData : ScriptableObject
{
    public abstract HitEffect CreateHitEffect();
}