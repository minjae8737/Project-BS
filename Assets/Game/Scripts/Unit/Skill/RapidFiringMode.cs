using UnityEngine;

public class RapidFiringMode : FiringMode
{
    private RapidFiringModeData data;
    private float elapsed;
    private int projectileCount;

    public override bool IsFiring => projectileCount > 0;

    public RapidFiringMode(RapidFiringModeData data, IProjectileLauncher projectileLauncher) : base(projectileLauncher)
    {
        this.data = data;
    }

    public override void Execute(SkillContext context, int projectileCount)
    {
        elapsed = data.FireInterval;
        this.projectileCount = projectileCount;
    }

    public override void Tick(SkillContext context, float deltaTime)
    {
        elapsed += deltaTime;

        if (projectileCount <= 0) return;
        if (elapsed < data.FireInterval) return;

        var nearestTarget = projectileLauncher.FindNearestTarget(context);
        
        if (nearestTarget != null && nearestTarget.TryGetComponent<SkillTarget>(out var target))
        {
            Vector3 moveDir = (target.transform.position - context.SkillStartPos).normalized;
            projectileLauncher.SpawnProjectile(context, moveDir);
            projectileCount--;
            elapsed = 0f;
        }
        else
        {
            projectileCount = 0;
        }
    }

    public override void Reset()
    {
        projectileCount = 0;
    }
}