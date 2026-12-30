public abstract class FiringMode
{
    protected IProjectileLauncher projectileLauncher;
    public abstract bool IsFiring { get; }

    public abstract void Execute(SkillContext context, int projectileCount);
    public virtual void Tick(SkillContext context, float deltaTime) { }
    public virtual void Reset() { }

    protected FiringMode(IProjectileLauncher projectileLauncher)
    {
        this.projectileLauncher = projectileLauncher;
    }
}