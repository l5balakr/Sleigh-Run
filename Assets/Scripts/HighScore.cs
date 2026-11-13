using UnityEngine;

public static class HighScore
{
    const string Key = "BestScore";

    public static void Save(int score)
    {
        PlayerPrefs.SetInt(Key, score);
        PlayerPrefs.Save();
    }

    public static int Load() => PlayerPrefs.GetInt(Key, 0);

    public static string Format(int score) => "Best: " + score.ToString("0000");
}