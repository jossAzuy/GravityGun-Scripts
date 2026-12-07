/*
 * SceneSwitcher
 * Loads scenes by name or by build order, and makes sure the game is unpaused before switching.
 * Usage: add it to any object and link its methods to UI buttons (e.g. LoadSceneByName("MainMenu")).
 */
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    public void LoadSceneByName(string sceneName)
    {
        ResetPause();
        SceneManager.LoadScene(sceneName);
    }

    public void LoadNextScene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int totalScenes = SceneManager.sceneCountInBuildSettings;
        if (currentSceneIndex + 1 < totalScenes)
        {
            ResetPause();
            SceneManager.LoadScene(currentSceneIndex + 1);
        }
        else
        {
            Debug.LogWarning("There are no more scenes to load.");
        }
    }

    public void LoadPreviousScene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (currentSceneIndex > 0)
        {
            SceneManager.LoadScene(currentSceneIndex - 1);
        }
    }

    // A paused game would load the new scene frozen
    private void ResetPause()
    {
        GamePauseManager.IsPaused = false;
        Time.timeScale = 1f;
    }
}
