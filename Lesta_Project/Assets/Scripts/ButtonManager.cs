using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonManager : MonoBehaviour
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
    public static ButtonManager Instance { get; private set; }


    private void Awake()
    {
        Instance = this;

        warriorButton.onClick.AddListener(() => PlayClick(warrior, warriorSO, new WarriorFeature()));
        barbarianButton.onClick.AddListener(() => PlayClick(barbarian, barbarianSO, new BarbarianFeature()));
        banditButton.onClick.AddListener(() => PlayClick(bandit, banditSO, new BanditFeature()));
    }

    private void PlayClick(AnimatorOverrideController animatorType, CharacterSO characterTypeSO, IClassFeature feature)
    {
        classFeature = feature;
        selectedAnimator = animatorType;
        selectedCharacterSO = characterTypeSO;
        SceneManager.LoadScene("SampleScene");

    }


}
