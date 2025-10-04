using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GrabWeaponUI : MonoBehaviour
{
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;

    [SerializeField] private TextMeshProUGUI weponCharacteristic;
    [SerializeField] private Image weaponImage;

    public static GrabWeaponUI Instance;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        GameManager.Instance.OnGrabEnemyWeapon += Instance_OnGrabEnemyWeapon;
        Hide();
    }

    private void Instance_OnGrabEnemyWeapon(object sender, GameManager.OnGrabEnemyWeaponEvent e)
    {
        weponCharacteristic.text = e.weaponSO.weaponName + "\n" + "Урон: " + e.weaponSO.damage.ToString() + "\n" + "Тип урона: " + e.weaponSO.rusType;
        weaponImage.sprite = e.weaponSO.sprite;
        yesButton.onClick.RemoveAllListeners();
        noButton.onClick.RemoveAllListeners();
        yesButton.onClick.AddListener(() => OnYesButtonClicked(e.weaponSO));
        noButton.onClick.AddListener(() => OnNoButtonClicked());
        Show();
    }

    private void OnNoButtonClicked()
    {
        Hide(); 
        SetNewCharacterUI.Instance.Show();
        //GameManager.Instance.StartFight();  
    }

    private void OnYesButtonClicked(WeaponSO weaponSO)
    {
        Player.Instance.ChangeWeapon(weaponSO);
        SetNewCharacterUI.Instance.Show();
        Hide();
        // GameManager.Instance.StartFight();
    }
    private void Show()
    {
        gameObject.SetActive(true);
    }
    private void Hide()
    {
        gameObject.SetActive(false);
    }
}
