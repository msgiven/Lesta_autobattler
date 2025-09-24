using UnityEngine;
using UnityEngine.UI;

public class Pause : MonoBehaviour
{
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button IncreaseSpeed;

    private void Start()
    {
        pauseButton.onClick.AddListener(PauseGame);
        continueButton.onClick.AddListener(ContinueGame);
        IncreaseSpeed.onClick.AddListener(() => { GameManager.Instance.SetWaitTime(0.5f); });
    }

    private void PauseGame()
    {
        pauseButton.gameObject.SetActive(false);
        continueButton.gameObject.SetActive(true);

        Time.timeScale = 0.0f;
    }

    private void ContinueGame()
    {
        continueButton.gameObject.SetActive(false);
        pauseButton.gameObject.SetActive(true);

        Time.timeScale = 1.0f;
    }
}
