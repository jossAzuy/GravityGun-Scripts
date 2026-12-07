/*
 * LeaderboardManager
 * Local top-10 leaderboard saved with PlayerPrefs (as JSON). Sorts entries, trims names
 * and notifies the UI when the ranking changes.
 * Usage: add it to an object in the first scene (it persists between scenes).
 * Use QualifiesForLeaderboard(score) and AddEntry(name, score); subscribe to OnLeaderboardChanged to refresh UI.
 */
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ScoreEntry
{
    public string name;
    public int score;
}

[Serializable]
class ScoreEntryList
{
    public List<ScoreEntry> entries = new List<ScoreEntry>();
}

public class LeaderboardManager : MonoBehaviour
{
    public static LeaderboardManager Instance { get; private set; }

    public int maxEntries = 10;
    public int maxNameLength = 8;
    public string defaultName = "PLAYER";

    const string SaveKey = "LeaderboardData";

    private List<ScoreEntry> entries = new List<ScoreEntry>();

    // Raised every time the ranking changes
    public event Action OnLeaderboardChanged;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load();
    }

    /// <summary>Saves the current PlayerScore with the given name.</summary>
    public void SubmitCurrentScore(string playerName)
    {
        if (PlayerScore.Instance == null) return;
        AddEntry(playerName, PlayerScore.Instance.CurrentScore);
    }

    public void AddEntry(string playerName, int score)
    {
        playerName = string.IsNullOrWhiteSpace(playerName) ? defaultName : playerName.Trim();
        if (playerName.Length > maxNameLength) playerName = playerName.Substring(0, maxNameLength);

        entries.Add(new ScoreEntry { name = playerName, score = score });

        // Highest to lowest. List.Sort is not stable, so ties are broken by insertion order
        // (older entries stay above newer ones with the same score).
        var indexed = new List<KeyValuePair<int, ScoreEntry>>();
        for (int i = 0; i < entries.Count; i++)
            indexed.Add(new KeyValuePair<int, ScoreEntry>(i, entries[i]));

        indexed.Sort((a, b) =>
        {
            int cmp = b.Value.score.CompareTo(a.Value.score);
            return cmp != 0 ? cmp : a.Key.CompareTo(b.Key);
        });

        entries.Clear();
        for (int i = 0; i < indexed.Count && i < maxEntries; i++)
            entries.Add(indexed[i].Value);

        Save();
        OnLeaderboardChanged?.Invoke();
    }

    /// <summary>Would this score make it into the top entries?</summary>
    public bool QualifiesForLeaderboard(int score)
    {
        if (entries.Count < maxEntries) return true;
        return score > entries[entries.Count - 1].score;
    }

    public IReadOnlyList<ScoreEntry> GetEntries() => entries;

    public void Clear()
    {
        entries.Clear();
        Save();
        OnLeaderboardChanged?.Invoke();
    }

    void Save()
    {
        var wrapper = new ScoreEntryList { entries = entries };
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(wrapper));
        PlayerPrefs.Save();
    }

    void Load()
    {
        string json = PlayerPrefs.GetString(SaveKey, "");
        if (string.IsNullOrEmpty(json)) return;

        var wrapper = JsonUtility.FromJson<ScoreEntryList>(json);
        if (wrapper != null && wrapper.entries != null)
            entries = wrapper.entries;
    }
}
