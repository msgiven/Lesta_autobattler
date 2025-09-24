using UnityEngine;
using System.Collections;
using System;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] Player player;
    [SerializeField] Enemy enemy;
    private bool playerTurn;
    private bool isFighting = false;

    private float waitTime;

    public event EventHandler<OnGrabEnemyWeaponEvent> OnGrabEnemyWeapon;
    public class OnGrabEnemyWeaponEvent : EventArgs
    {
        public WeaponSO weaponSO;
    }

    public static GameManager Instance;

    private void Start()
    {
        Instance = this;
        DontDestroyOnLoad(Instance);

        waitTime = 1.1f;
        StartFight();
    }

    IEnumerator WaitForSeconds(float time)
    {
        yield return new WaitForSeconds(time);
    }

    private void ApplyPlayerFeature()
    {
        player.currentFeature.OnLevelUp(player, enemy, player.classProgress[player.currentFeature.ClassName].level);
    }

    public void StartFight()
    {
        if (!isFighting)
        {
            isFighting = true;
            enemy.gameObject.SetActive(true);
            enemy.GenerateEnemy();
            StartCoroutine(FightCoroutine());
        }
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
                playerTurn = false;
            }
            else
            {

                enemy.stateMachine.ChangeState(enemy.fightState);
                yield return new WaitForSeconds(waitTime);
                playerTurn=true;
            }

            /*if (Win())
            {
                Debug.Log("Player wins!");
                player.SetFullHP();
                OnGrabEnemyWeapon?.Invoke(this, new OnGrabEnemyWeaponEvent { weaponSO = enemy.weaponSO });
                enemy.gameObject.SetActive(false);
                player.IncreaseLevel();
            }
            else
            {
                Debug.Log("Enemy wins!");
            }

            isFighting = false;*/
        }
    }

    // Метод вызывается из Animation Event игрока
    public IEnumerator PlayerInflictDamageRoutine()
    {
        int hitChance = UnityEngine.Random.Range(1, player.agility + enemy.agility+1);

        Debug.Log(hitChance);
        Debug.Log(enemy.agility);
        if (hitChance > enemy.agility)
        {
            enemy.GetDamage(player, player.weaponDamage + player.damage + 1);
            enemy.stateMachine.ChangeState(enemy.hurtState);
            yield return new WaitForSeconds(waitTime);
            Debug.Log("Player attack");
            Debug.Log(enemy.health);
        }
        else
        {
            Debug.Log("Player Miss");
        }
    }

    public void PlayerInflictDamage()
    {
        StartCoroutine(PlayerInflictDamageRoutine());
    }
    public void EnemyInflictDamage()
    {
        StartCoroutine(EnemyInflictDamageRoutine());
    }

    public IEnumerator EnemyInflictDamageRoutine()
    {
        int hitChance = UnityEngine.Random.Range(1, player.agility + enemy.agility + 1);
            if (hitChance > player.agility)
            {
                if (enemy.enName == "Dragon" && enemy.moveCounter % 3 == 0)
                {
                    player.GetDamage(enemy.weaponDamage + enemy.strength + 3);
                }
                else
                {
                    player.GetDamage(enemy.weaponDamage + enemy.strength);
                }
                player.stateMachine.ChangeState(player.hurtState);
                yield return new WaitForSeconds(waitTime);
            }
            else
            {
                Debug.Log("Enemy Miss");
            }
    }


    
    public bool Win()
    {
        return player.health > -100000 && enemy.health <= 0;
    }

    public bool IsFighting()
    {
        return true;
       // return enemy.health > -10000 && player.health > 0;
    }
}
