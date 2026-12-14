using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("PauseMenu")]
    public GameObject pauseMenuPanel;

    [Header("Buttons")]
    public Button resumeButton;
    public Button mainMenuButton;
    public Button quitButton;

    private bool isPaused = false;

    private CursorLockMode previousCursorLock;
    private bool previousCursorVisibility;

    void Start()
    {
        pauseMenuPanel.SetActive(false);
        resumeButton.onClick.AddListener(ResumeGame);
        mainMenuButton.onClick.AddListener(GoToMainMenu);
        quitButton.onClick.AddListener(QuitGame);
        Time.timeScale = 1f;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            ResumeGame();
            else
            PauseGame();
        }
    }
    public void PauseGame()
    {
        if (isPaused) return;

        previousCursorLock = Cursor.lockState;
        previousCursorVisibility = Cursor.visible;
        isPaused = true;
        pauseMenuPanel.SetActive(true);

        Time.timeScale = 0f;
        AudioListener.pause = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void ResumeGame()
    {
        if (!isPaused) return;

        isPaused = false;
        pauseMenuPanel.SetActive(false);
        Time.timeScale = 1f;
        AudioListener.pause = false;

        Cursor.lockState = previousCursorLock;
        Cursor.visible = previousCursorVisibility;
    }
    public void QuitGame()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene("MainMenu");
    }
}