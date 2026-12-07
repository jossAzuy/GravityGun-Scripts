/*
 * GamePauseManager
 * Pauses and resumes the game with Esc or P, and shows the pause menu. Pausing is disabled after death.
 * Usage: add it to any object in the scene and assign the pause panel (optional).
 * Other scripts can check GamePauseManager.IsPaused to skip their logic while paused.
 */
using UnityEngine;

public class GamePauseManager : MonoBehaviour
{
    public KeyCode pauseKey1 = KeyCode.Escape;
    public KeyCode pauseKey2 = KeyCode.P;
    public GameObject pauseMenuUI;

    private static bool _isPaused = false;
    public static bool IsPaused
    {
        get => _isPaused;
        set => _isPaused = value;
    }

    void Update()
    {
        if (PlayerHealth.Instance.IsDead) return;

        if (Input.GetKeyDown(pauseKey1) || Input.GetKeyDown(pauseKey2))
        {
            if (_isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        _isPaused = true;
        if (pauseMenuUI != null)
            pauseMenuUI.SetActive(true);
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        _isPaused = false;
        if (pauseMenuUI != null)
            pauseMenuUI.SetActive(false);
    }
}
