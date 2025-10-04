using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Pause : MonoBehaviour
{
    [SerializeField] private Button homeButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private GameObject pauseMenuContainer;
    private void Start()
    {
        homeButton.onClick.AddListener(PauseGame);
        continueButton.onClick.AddListener(ContinueGame);
        quitButton.onClick.AddListener(QuitGame);

        pauseMenuContainer.SetActive(false);
    }

    private void PauseGame()
    {

        continueButton.gameObject.SetActive(true);
        pauseMenuContainer.SetActive(true);
        Time.timeScale = 0.0f;
    }

    private void ContinueGame()
    {
        pauseMenuContainer.SetActive(false);

        Time.timeScale = 1.0f;
    }

    private void QuitGame()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene("MainMenuScene");
    }
}
