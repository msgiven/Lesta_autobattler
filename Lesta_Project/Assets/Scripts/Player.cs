using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using static UnityEngine.CullingGroup;

public class Player : Entity
{
    public Animator animator { get; private set; }
    public PlayerInputSet input {  get; private set; }

    private CharacterSO playerSO;
    public WeaponSO weaponSO { get; private set; }

    public Dictionary<string, ClassProgress> classProgress {  get; private set; }
    public IClassFeature currentFeature {  get; private set; }

    public int agility { get; private set; }
    public int damage { get; private set; }
    public int stamina { get; private set; }

    public int weaponDamage { get; private set; }
    public int defense { get; private set; }

    private int fullDamage;
    private int initialAgility;
    private int initialDefense;
    public int initialWeaponDamage { get; private set; }
    private int initialStamina;
    private int initialDamage;
    private int initialHealth;

    public int moveAmount;

    public PlayerIdleState idleState { get; private set; }
    public PlayerFightState fightState { get; private set; } 
    public PlayerHurtState hurtState {  get; private set; } 
    public static Player Instance { get; private set; }

    public event EventHandler OnStatsChanged;

    protected override void Awake()
    {
        base.Awake();

        Instance = this;
        DontDestroyOnLoad(Instance);

        playerSO = ButtonManager.selectedCharacterSO;
        initialHealth = health = playerSO.health;
        weaponSO = playerSO.weapon;
        initialWeaponDamage = weaponDamage = weaponSO.damage;
        initialAgility = agility = UnityEngine.Random.Range(1, 4);
        initialDamage = damage = UnityEngine.Random.Range(1, 4);
        initialStamina = stamina = UnityEngine.Random.Range(1, 4);


        classProgress = new Dictionary<string, ClassProgress>();
        input = new PlayerInputSet();

        animator = GetComponentInChildren<Animator>();
        animator.runtimeAnimatorController = ButtonManager.selectedAnimator;

        SetFeature(ButtonManager.classFeature);

        idleState = new PlayerIdleState(this, stateMachine, "IsIdle");
        fightState = new PlayerFightState(this, stateMachine, "IsAttacking");
        hurtState = new PlayerHurtState(this, stateMachine, "IsHurting");

    }

    private void OnEnable()
    {
        input.Enable();

        //input.Player.Fight.performed += ctx => stateMachine.ChangeState(fightState);    
    }

    private void OnDisable()
    {
        input.Disable();
    }

    public void SetNewCharacter(CharacterSO newChacterSO, AnimatorOverrideController newAnimator, IClassFeature newFeature)
    {
        playerSO = newChacterSO;
        animator.runtimeAnimatorController = newAnimator;
        SetFeature(newFeature);

    }

    public void SetFeature(IClassFeature feature)
    {
        this.currentFeature = feature;
        if (!classProgress.ContainsKey(currentFeature.ClassName))
        {
            classProgress[currentFeature.ClassName] = new ClassProgress();
        }
        OnStatsChanged?.Invoke(this, EventArgs.Empty);
    }
    private void Start()
    {

        moveAmount = 0;

        stateMachine.Initialize(idleState);
    }

    private void Update()
    {
        stateMachine.currentState.Update();
    }

    public void GetDamage(int damage)
    {
        health -= damage;
        OnStatsChanged(this, EventArgs.Empty);
    }

    public void SetFullHP()
    {
        health = initialHealth;
        OnStatsChanged(this, EventArgs.Empty);
    }

    public void IncreasDamage(int deltaDamage)
    {
        damage = initialDamage;
        damage += deltaDamage;
        OnStatsChanged?.Invoke(this, EventArgs.Empty);
    }
    public void IncreaseWeaponDamage(int deltaWeaponDamage)
    {
        weaponDamage = initialWeaponDamage; 
        weaponDamage += deltaWeaponDamage;
        OnStatsChanged?.Invoke(this, EventArgs.Empty);
    }

    public void IncreaseAgility(int deltaAgility)
    {
        agility = initialAgility;
        agility += deltaAgility;
        OnStatsChanged?.Invoke(this, EventArgs.Empty);
    }

    public void IncreasDefense(int deltaDefense)
    {
        defense = initialDefense;
        defense += deltaDefense;
        OnStatsChanged?.Invoke(this, EventArgs.Empty);
    }

    public void IncreasStamina(int deltaStamina) { 
        stamina = initialStamina;
        stamina += deltaStamina;
        OnStatsChanged?.Invoke(this, EventArgs.Empty);
    }

    public void ChangeWeapon(WeaponSO newWeaponSO)
    {
        weaponSO = newWeaponSO;
        weaponDamage = weaponSO.damage;
        OnStatsChanged?.Invoke(this, EventArgs.Empty);
    }

    public void IncreaseLevel()
    {
        classProgress[currentFeature.ClassName].level += 1;
        OnStatsChanged?.Invoke(this, EventArgs.Empty);
    }
}
