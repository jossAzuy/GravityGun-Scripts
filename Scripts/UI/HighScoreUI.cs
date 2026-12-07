/*
 * HighScoreUI
 * Shows the best score of the leaderboard on the HUD (e.g. "HI:523324") and updates it when the ranking changes.
 * Usage: add it to the HUD and assign the TMP_Text.
 */
using UnityEngine;
using TMPro;

public class HighScoreUI : MonoBehaviour
{
    public TMP_Text highScoreText;
    public string prefix = "HI:";

    void Start()
    {
        // Start (not OnEnable) so LeaderboardManager has already loaded its data in Awake
        if (LeaderboardManager.Instance != null)
        {
            LeaderboardManager.Instance.OnLeaderboardChanged += Refresh;
        }

        Refresh();
    }

    void OnDestroy()
    {
        if (LeaderboardManager.Instance != null)
        {
            LeaderboardManager.Instance.OnLeaderboardChanged -= Refresh;
        }
    }

    public void Refresh()
    {
        if (highScoreText == null) return;

        int topScore = 0;

        if (LeaderboardManager.Instance != null)
        {
            var entries = LeaderboardManager.Instance.GetEntries();
            if (entries.Count > 0)
            {
                topScore = entries[0].score; // The list is sorted from highest to lowest
            }
        }

        highScoreText.text = $"{prefix}{topScore}";
    }
}
