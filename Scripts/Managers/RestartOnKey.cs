/*
 * RestartOnKey
 * Reloads the current scene when the restart key (R) is pressed, only after the player has died.
 * Usage: no setup needed. PlayerHealth adds it to the leaderboard panel automatically on death.
 */
using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartOnKey : MonoBehaviour
{
    public KeyCode restartKey = KeyCode.R;

    void Update()
    {
        if (PlayerHealth.Instance == null || !PlayerHealth.Instance.IsDead) return;

        if (Input.GetKeyDown(restartKey))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
