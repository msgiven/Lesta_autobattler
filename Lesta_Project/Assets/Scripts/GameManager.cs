using UnityEngine;
using System;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private Enemy enemy;

    private bool playerTurn;
    private bool isFighting = false;

    private float waitTime = 1.5f;

    [SerializeField]private Transform enemyTransform;

    public event EventHandler<OnGrabEnemyWeaponEvent> OnGrabEnemyWeapon;
    public class OnGrabEnemyWeaponEvent : EventArgs
    {
        public WeaponSO weaponSO;
    }

    public event EventHandler OnGameLose;
    public event EventHandler OnWinGame;

    private int winCount; 
    public int playerMovementAmount {  get; private set; }
    private int enemyMovementAmount;

    private bool isFirstLoad;

    public static GameManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        isFirstLoad = true;
        StartFight();
        winCount = 0;
    }

    private void ApplyPlayerFeature()
    {
        player.currentFeature.OnLevelUp(
            player,
            enemy,
            player.classProgress[player.currentFeature.ClassName].level
        );
    }

    public void StartFight()
    {
        if (isFighting) return;

        playerMovementAmount = 0;
        enemyMovementAmount = 0;
        isFighting = true;
        enemy.GenerateEnemy(); 
        enemy.transform.position = enemyTransform.position;
        enemy.transform.rotation = Quaternion.identity;
        enemy.transform.localScale = Vector3.one;
        enemy.gameObject.SetActive(true);
        SetTransformEnemy();
        StartCoroutine(FightCoroutine());
    }

    public void SetWaitTime(float time)
    {
        waitTime = time;
    }

    private IEnumerator FightCoroutine()
    {

            playerTurn = player.agility >= enemy.agility;

            while (IsFighting())
            {
                ApplyPlayerFeature();
                if (playerTurn)
                {
                    player.stateMachine.ChangeState(player.fightState);
                    yield return new WaitForSeconds(waitTime);
                    playerMovementAmount++;
                    playerTurn = false;
                }
                else
                {
                    enemy.stateMachine.ChangeState(enemy.fightState);
                    yield return new WaitForSeconds(waitTime); 
                    enemyMovementAmount++;
                    playerTurn = true;
                }
            }


        if (player.health > 0)
        {
            Debug.Log("Player wins!");
            player.SetFullHP();
            enemy.stateMachine.ChangeState(enemy.dieState);
            yield return new WaitForSeconds(waitTime);
            winCount++;
            if (winCount >= 5) { 
                OnWinGame?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                OnGrabEnemyWeapon?.Invoke(this, new OnGrabEnemyWeaponEvent { weaponSO = enemy.weaponSO });
                enemy.gameObject.SetActive(false);
                player.IncreaseLevel();

            }
        }
        else
        {
            player.stateMachine.ChangeState(player.dieState);
            OnGameLose?.Invoke(this, EventArgs.Empty);
            Debug.Log("Enemy wins!");
        }

            isFighting = false;
        
    }

    private bool IsFighting()
    {
        return player.health > 0 && enemy.health > 0;
    }
  

    public void PlayerInflictDamage()
    {
        StartCoroutine(PlayerInflictDamageRoutine());
    }

    public void EnemyInflictDamage()
    {
        StartCoroutine(EnemyInflictDamageRoutine());
    }
    private IEnumerator PlayerInflictDamageRoutine()
    {
        int hitChance = UnityEngine.Random.Range(1, player.agility + enemy.agility + 1);

        if (hitChance > enemy.agility)
        {
            enemy.GetDamage(player, player.weaponDamage + player.damage);
            enemy.stateMachine.ChangeState(enemy.hurtState);

            Debug.Log("Player attack hits!");
            yield return new WaitForSeconds(waitTime); 
        }
        else
        {
            Debug.Log("Player Miss");
        }
    }

    private IEnumerator EnemyInflictDamageRoutine()
    {
        int hitChance = UnityEngine.Random.Range(1, player.agility + enemy.agility + 1);

        if (hitChance > player.agility)
        {
            int damage = enemy.weaponDamage + enemy.damage;
            if (enemy.enName == "Dragon" && enemyMovementAmount % 3 == 0)
            {
                damage += 3;
            }

            player.GetDamage(damage);
            player.stateMachine.ChangeState(player.hurtState);

            Debug.Log("Enemy attack hits!");
            yield return new WaitForSeconds(waitTime); 
        }
        else
        {
            Debug.Log("Enemy Miss");
        }
        
    }


    private void SetTransformEnemy()
    {
        Transform t = enemy.transform;

        switch (enemy.enName)
        {
            case "Ghost":
            case "Goblin":
            case "Golem":
                t.Rotate(0, 180, 0);
                t.position = new Vector3(5.19f, -0.57f, t.position.z);
                t.localScale = new Vector3(1.15f, 1.15f, 1.15f);
                break;

            case "Skeleton":
                t.Rotate(0, 180, 0);
                t.position = new Vector3(5.19f, -0.14f, t.position.z);
                t.localScale = new Vector3(1.1f, 1.1f, 1.1f);
                break;

            case "Slime":
                t.position = new Vector3(4.8f, -1.44f, 0);
                t.localScale = new Vector3(1.15f, 1.15f, 1.15f);
                break;
            default:
                t.position = new Vector3(5.46f, 0, 0);
                t.rotation = Quaternion.identity;
                t.localScale = Vector3.one;
                break;
        }
    }


}
