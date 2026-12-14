using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour{
    [Header("Scene Settings")]
    public string gameplaySceneName = "Floor1";

    public void PlayGame()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;

        SceneManager.LoadScene(gameplaySceneName);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}