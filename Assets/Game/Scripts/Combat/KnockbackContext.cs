using UnityEngine;

public readonly struct KnockbackContext
{
    public Vector3 SourcePosition { get; }
    public float Strength { get; }
    public float Duration { get; }

    public KnockbackContext(Vector3 sourcePosition, float strength, float duration)
    {
        SourcePosition = sourcePosition;
        Strength = strength;
        Duration = duration;
    }
}