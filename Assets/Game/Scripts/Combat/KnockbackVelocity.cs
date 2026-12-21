using System;
using UnityEngine;

[Serializable]
public class KnockbackVelocity
{ 
    [SerializeField] private AnimationCurve curve;
    private KnockbackContext context;
    private Vector3 direction;
    private float elapsed;
    private float t;
    private bool isFinished = true;
    
    public bool IsFinished => isFinished;

    public void Apply(KnockbackContext context, Vector3 receiverPosition, Vector3 receiverForward)
    {
        if (isFinished && this.context.Strength > context.Strength) 
            return;
        
        this.context = context;
        
        direction = receiverPosition - context.SourcePosition;
        direction.y = 0f;
        
        if (direction.magnitude < 0.001f)
            direction = -receiverForward;
        
        direction.Normalize();
        direction *= context.Strength;
        
        elapsed = 0f;
        t = 0f;
        isFinished = false;
    }

    public void Tick(float deltaTime)
    {
        if (isFinished || context.Duration <= 0) 
            return;
        
        elapsed += deltaTime;
        t = Mathf.Clamp01(elapsed / context.Duration);
        isFinished = t >= 1f;
    }
    
    public Vector3 GetVelocity()
    {
        if (isFinished || context.Duration <= 0) 
            return Vector3.zero;

        return Vector3.LerpUnclamped(Vector3.zero, direction, curve.Evaluate(t)); 
    }
}