using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [Header("UI & Gameplay References")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private ComboController playerComboController;
    [SerializeField] private bool pauseGameOnDeath = true;

    private bool isGameOver = false;

    private void Awake()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    public void ShowGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        if (playerComboController != null)
            playerComboController.enabled = false;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (pauseGameOnDeath)
            Time.timeScale = 0f;
    }

    public void RestartScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToTitleScreen(string titleSceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(titleSceneName);
    }
}
