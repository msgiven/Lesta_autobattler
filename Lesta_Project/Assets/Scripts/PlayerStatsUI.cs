using TMPro;
using UnityEngine;

public class PlayerStatsUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI playerStats;

    private void Start()
    {
        Player.Instance.OnStatsChanged += Player_OnStatsChanged;

        UpdateStatsUI();
    }

    private void Player_OnStatsChanged(object sender, System.EventArgs e)
    {
        UpdateStatsUI();
    }

    private void UpdateStatsUI()
    {
        if (Player.Instance != null)
        {
            playerStats.text = $"здоровье: {Player.Instance.health} " +
                              $"выносливость: {Player.Instance.agility} " +
                              $"урон: {Player.Instance.damage + Player.Instance.weaponDamage} " +
                              $"стамина: {Player.Instance.stamina}" +
                              $"уровень: {Player.Instance.classProgress[Player.Instance.currentFeature.ClassName].level}";
        }
    }

    private void OnEnable()
    {
        UpdateStatsUI();
    }

}