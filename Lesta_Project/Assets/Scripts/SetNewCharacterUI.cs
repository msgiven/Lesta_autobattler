using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SetNewCharacterUI : MonoBehaviour
{

    [SerializeField] private CharacterSO warriorSO;
    [SerializeField] private CharacterSO banditSO;
    [SerializeField] private CharacterSO barbarianSO;

    [SerializeField] private Button warriorButton;
    [SerializeField] private Button barbarianButton;
    [SerializeField] private Button banditButton;

    [SerializeField] private AnimatorOverrideController warrior;
    [SerializeField] private AnimatorOverrideController bandit;
    [SerializeField] private AnimatorOverrideController barbarian;

    public static AnimatorOverrideController selectedAnimator { get; private set; }
    public static CharacterSO selectedCharacterSO { get; private set; }
    public static IClassFeature classFeature { get; private set; }
    public static SetNewCharacterUI Instance { get; private set; }


    private void Awake()
    {
        Instance = this;



        warriorButton.onClick.AddListener(() => PlayClick(warrior, warriorSO, new WarriorFeature()));
        barbarianButton.onClick.AddListener(() => PlayClick(barbarian, barbarianSO, new BarbarianFeature()));
        banditButton.onClick.AddListener(() => PlayClick(bandit, banditSO, new BanditFeature()));

        Hide();
    }


    private void GrabWeaponUI_AfterAnyButtonPressed(object sender, System.EventArgs e)
    {
        Show();
    }

    private void PlayClick(AnimatorOverrideController animatorType, CharacterSO characterTypeSO, IClassFeature feature)
    {
        Player.Instance.SetNewCharacter(characterTypeSO, animatorType, feature);
        GameManager.Instance.StartFight();
        Hide();
    }

    public void Show()
    {
        gameObject.SetActive(true); 
    }
    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
