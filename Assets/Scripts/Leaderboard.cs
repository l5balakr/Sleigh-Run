
using System.Collections.Generic;
using UnityEngine;

public static class Leaderboard
{
    private const int MaxEntries = 3;
    private const string KeyPrefix = "LeaderboardScore_";

    // Load the saved top scores
    public static List<int> LoadScores()
    {
        List<int> scores = new List<int>();

        for (int i = 0; i < MaxEntries; i++)
        {
            if (PlayerPrefs.HasKey(KeyPrefix + i))
            {
                scores.Add(PlayerPrefs.GetInt(KeyPrefix + i));
            }
        }

        scores.Sort((a, b) => b.CompareTo(a));

        return scores;
    }

    // Add a new score and keep only the top 3
    public static void AddScore(int score)
    {
        List<int> scores = LoadScores();

        scores.Add(score);

        scores.Sort((a, b) => b.CompareTo(a));

        if (scores.Count > MaxEntries)
        {
            scores.RemoveRange(
                MaxEntries,
                scores.Count - MaxEntries
            );
        }

        for (int i = 0; i < scores.Count; i++)
        {
            PlayerPrefs.SetInt(KeyPrefix + i, scores[i]);
        }

        PlayerPrefs.Save();
    }
}
