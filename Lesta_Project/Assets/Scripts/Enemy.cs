using System;
using UnityEngine;

public class Enemy : Entity
{
    [SerializeField] private EnemyListSO enemyListSO;

    public string enName { get; private set; }

    private EnemySO enemySO;

    public EnemyIdleState idleState {  get; private set; }
    public EnemyFightState fightState { get; private set; }
    public EnemyHurtState hurtState { get; private set; }   
    public EnemyDieState dieState { get; private set; }

    public event EventHandler OnStatsChanged;

    public static Enemy Instance;
    public void GenerateEnemy()
    {
        int enemyIndex = UnityEngine.Random.Range(0, enemyListSO.EnemySOList.Count);
        AnimatorOverrideController currentEnemyAnimator = enemyListSO.EnemySOList[enemyIndex].animator;
        animator.runtimeAnimatorController = currentEnemyAnimator;
        enemySO = enemyListSO.EnemySOList[enemyIndex];
        enName = enemySO.enName;
        health = enemySO.health;
        agility = enemySO.agility;
        damage = enemySO.strength;
        weaponSO = enemySO.weapon;
        weaponDamage = weaponSO.damage;
        damage = enemySO.strength;
        stamina = enemySO.stamina;
        OnStatsChanged?.Invoke(this, EventArgs.Empty);
    }
    protected override void Awake()
    {
        base.Awake();

        Instance = this;

        animator = GetComponentInChildren<Animator>();
        idleState = new EnemyIdleState(this, stateMachine, "IsIdle");
        fightState = new EnemyFightState(this, stateMachine, "IsAttacking");
        hurtState = new EnemyHurtState(this, stateMachine, "IsHurting");
        dieState = new EnemyDieState(this, stateMachine, "IsDying");

        GenerateEnemy();
    }

    private void Start()
    {
        stateMachine.Initialize(idleState);        
    }
    private void Update()
    {
        stateMachine.currentState.Update();
    }

    private void ChangeHealth(int damage)
    {
        health = Math.Max(health - damage, 0);
        OnStatsChanged?.Invoke(this, EventArgs.Empty);
    }
    public void GetDamage(Player player, int damage)
    {
        if (enName == "Skeleton")
        {
            if (player.weaponSO.type == "Crush")
            {
                ChangeHealth(2* damage);
            } else ChangeHealth(damage);
        }
        else if (enName == "Slime")
        {
            if (player.weaponSO.type == "Chop")
            {
                ChangeHealth(player.damage);
            }
            else
            {
                ChangeHealth(damage);
            }
        }
        else if (enName == "Golem")
        {
            ChangeHealth(damage - agility); 
        }
        else
        {
            ChangeHealth(damage);
        }
    }

}
