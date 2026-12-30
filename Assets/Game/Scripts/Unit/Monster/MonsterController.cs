using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions;

public class MonsterController : MonoBehaviour, IDamageable
{
    private MonsterMovement movement;
    private MonsterAnimationController animationController;
    private UnitStat stat;
    private Collider col;
    private HitFlash hitFlash;
    private SkillTarget skillTarget;

    private PlayerController target;
    private float attackTimer;

    [SerializeField] private MonsterType type;
    [SerializeField, Min(1)] private int dropExp = 1;
    [SerializeField, Min(0)] private float separationRadius;
    [SerializeField, Min(0)] private float attackCooldown;
    [SerializeField, Min(0)] private float height;
    [SerializeField, Min(0)] private float knockbackStrength = 15;
    [SerializeField, Min(0)] private float knockbackDuration = 0.1f;
    [SerializeField, Min(0)] private float attackReach = 0.2f;

    public MonsterType Type => type;
    public int DropExp => dropExp;
    public float SeparationRadius => separationRadius;
    public bool IsDead => stat.IsDead;
    
    public event Action<MonsterController> Died;
    public event Action<MonsterController> DeathFinished;

    private void Awake()
    {
        movement = GetComponent<MonsterMovement>();
        animationController = GetComponent<MonsterAnimationController>();
        hitFlash = GetComponentInChildren<HitFlash>();
        col = GetComponent<Collider>();
        stat = GetComponent<UnitStat>();
        skillTarget = GetComponentInChildren<SkillTarget>();
        
        Assert.IsNotNull(skillTarget, $"{gameObject.name} 에 skillTarget이 할당 되어야합니다.");
    }

    private void OnEnable()
    {
        stat.Died += HandleDeath;
        stat.Damaged += HandleDamaged;
        animationController.DiedClipEnd += HandleDeathClipEnd;
    }

    private void OnDisable()
    {
        stat.Died -= HandleDeath;
        stat.Damaged -= HandleDamaged;
        animationController.DiedClipEnd -= HandleDeathClipEnd;
    }

    public void Init(StatRulesData statRulesData, PlayerController playerController, Vector3 position, MonsterScaling monsterScaling)
    {
        stat.Init(statRulesData);
        ApplyScaling(monsterScaling);
        skillTarget.SetActive(true);
        skillTarget.Init(this);
        hitFlash.Stop();
        target = playerController;

        SetPosition(position);
        col.enabled = true;
        movement.Init();
        attackTimer = 0f;
    }

    private void ApplyScaling(MonsterScaling monsterScaling)
    {
        StatModifier attackPowerModifier = new StatModifier(StatType.AttackPower, monsterScaling.AttackPowerBonusPercent);
        StatModifier maxHpModifier = new StatModifier(StatType.MaxHp, monsterScaling.MaxHpBonusPercent);

        IReadOnlyList<StatModifier> modifiers = new[] { attackPowerModifier, maxHpModifier };
        
        stat.AddModifiers(modifiers);
    }

    public void SetPosition(Vector3 position)
    {
        transform.position = position;
    }

    public void Tick(Vector3 moveDir, float distance, float targetRadius, float deltaTime)
    {
        TryAttack(distance, targetRadius, deltaTime);

        movement.Tick(moveDir, stat.MoveSpeed, deltaTime);
    }

    private void TryAttack(float distance, float targetRadius, float deltaTime)
    {
        attackTimer += deltaTime;
        
        if (attackCooldown < attackTimer)
        {
            bool canAttack = distance - col.bounds.extents.x - targetRadius - attackReach < 0 &&
                             target.FootHeight - col.bounds.max.y - attackReach < 0 &&
                             col.bounds.min.y - target.HeadHeight - attackReach < 0;

            if (canAttack)
            {
                HitContext hitContext = new HitContext(
                    stat.AttackPower,
                    stat.CriticalRate,
                    new KnockbackContext(transform.position, knockbackStrength, knockbackDuration));
                
                target.TakeDamage(hitContext);
                attackTimer = 0f;
            }
        }
    }

    public void TakeDamage(HitContext hitContext)
    {
        int damage = stat.TakeDamage(hitContext.RawDamage, hitContext.CriticalRate);
        
        // if (0 < damage)
            // movement.ApplyKnockback(hitContext.KnockbackContext, transform.position);
    }

    private void HandleDamaged(int damage, bool isCritical)
    {
        Vector3 position = transform.position;
        position.y += height;
        
        hitFlash.Play();
        DamageTextSpawner.Instance.Show(position, damage);
    }

    private void HandleDeath()
    {
        movement.Stop();
        
        col.enabled = false;
        skillTarget.SetActive(false);
        movement.SetKinematic(true);
        animationController.PlayDeathClip();
        Died?.Invoke(this);
    }

    private void HandleDeathClipEnd()
    {
        DeathFinished?.Invoke(this);
    }
}