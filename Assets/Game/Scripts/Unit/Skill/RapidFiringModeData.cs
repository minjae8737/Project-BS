using UnityEngine;

[CreateAssetMenu(menuName = "Skill/FiringMode/Rapid")]
public class RapidFiringModeData : FiringModeData
{
    [SerializeField] private float fireInterval;

    public float FireInterval => fireInterval;

    public override FiringMode CreateFiringMode(IProjectileLauncher projectileLauncher)
    {
        return new RapidFiringMode(this, projectileLauncher);
    }
}