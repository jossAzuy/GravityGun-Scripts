/*
 * LeaderboardUI
 * Fills the leaderboard rows (rank, name, score) and refreshes automatically when the ranking changes.
 * Usage: add it to the leaderboard panel and assign one row of TMP_Texts per position, from 1st to 10th.
 */
using System;
using UnityEngine;
using TMPro;

public class LeaderboardUI : MonoBehaviour
{
    [Serializable]
    public class Row
    {
        public TMP_Text rankText;
        public TMP_Text nameText;
        public TMP_Text scoreText;
    }

    [Tooltip("One row per position, from top (1st) to bottom (10th)")]
    public Row[] rows;

    [Header("Empty Row Text")]
    public string emptyName = "---";
    public string emptyScore = "0";

    void OnEnable()
    {
        if (LeaderboardManager.Instance != null)
            LeaderboardManager.Instance.OnLeaderboardChanged += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        if (LeaderboardManager.Instance != null)
            LeaderboardManager.Instance.OnLeaderboardChanged -= Refresh;
    }

    public void Refresh()
    {
        if (LeaderboardManager.Instance == null) return;
        var entries = LeaderboardManager.Instance.GetEntries();

        for (int i = 0; i < rows.Length; i++)
        {
            rows[i].rankText.text = (i + 1).ToString();

            if (i < entries.Count)
            {
                rows[i].nameText.text = entries[i].name;
                rows[i].scoreText.text = entries[i].score.ToString();
            }
            else
            {
                rows[i].nameText.text = emptyName;
                rows[i].scoreText.text = emptyScore;
            }
        }
    }
}
