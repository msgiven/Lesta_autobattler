using UnityEngine;

public class Enemy : Entity
{
    [SerializeField] private EnemyListSO enemyListSO;
    public Animator animator { get; private set; }

    public string enName { get; private set; }
    public int health { get; private set; }
    public int agility {  get; private set; }
    public int stamina { get; private set; }
    public int strength { get; private set; }
    public int weaponDamage { get; private set; }
    public int moveCounter { get; private set; }

    public WeaponSO weaponSO { get; private set; }

    private EnemySO enemySO;

    public EnemyIdleState idleState {  get; private set; }
    public EnemyFightState fightState { get; private set; }
    public EnemyHurtState hurtState { get; private set; }   
    public void GenerateEnemy()
    {
        int enemyIndex = Random.Range(0, enemyListSO.EnemySOList.Count);
        AnimatorOverrideController currentEnemyAnimator = enemyListSO.EnemySOList[enemyIndex].animator;
        animator.runtimeAnimatorController = currentEnemyAnimator;
        enemySO = enemyListSO.EnemySOList[enemyIndex];
        enName = enemySO.enName;
        health = enemySO.health;
        agility = enemySO.agility;
        strength = enemySO.strength;
        weaponSO = enemySO.weapon;
        weaponDamage = weaponSO.damage;
        strength = enemySO.strength;
        moveCounter = 0;
    }
    protected override void Awake()
    {
        base.Awake();
        animator = GetComponentInChildren<Animator>();
        idleState = new EnemyIdleState(this, stateMachine, "IsIdle");
        fightState = new EnemyFightState(this, stateMachine, "IsAttacking");
        hurtState = new EnemyHurtState(this, stateMachine, "IsHurting");

    }

    private void Start()
    {
        stateMachine.Initialize(idleState);        
    }
    private void Update()
    {
        stateMachine.currentState.Update();
    }

    public void GetDamage(Player player, int damage)
    {
        if (enName == "Skeleton")
        {
            if (player.weaponSO.type == "Crush")
            {
                health -= 2 * damage;
            } else health -= damage;
        }
        else if (enName == "Slime")
        {
            if (player.weaponSO.type == "Chop")
            {
                health -= player.damage;
            }
            else
            {
                health -= damage;
            }
        }
        else if (enName == "Golem")
        {
            health = health - (damage - agility); 
        }
        else
        {
            health -= damage;
        }
    }

}
