using System;
using UnityEngine;

// The two power-ups a golden present can give.
public enum PowerUpType { None, SleighRush, PresentFrenzy }

// One row of the level table (shown in the Inspector).
[Serializable]
public class LevelSettings
{
    public float fallSpeed = 3f;
    public float spawnInterval = 1.2f;
    [Range(0f, 1f)] public float coalChance = 0.2f;
    [Range(0f, 1f)] public float goldenChance = 0f;

    public LevelSettings() { }

    public LevelSettings(float fallSpeed, float spawnInterval, float coalChance, float goldenChance)
    {
        this.fallSpeed = fallSpeed;
        this.spawnInterval = spawnInterval;
        this.coalChance = coalChance;
        this.goldenChance = goldenChance;
    }
}

// US-14 (score + streak), US-15 (levels), US-18 (game over + best score).
// Person A's sleigh calls PresentCaught, GoldenPresentCaught, CoalHit,
// CandyCaneCaught and SnowballHit.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Points")]
    [SerializeField] int presentPoints = 10;
    [SerializeField] int goldenPoints = 25;
    [SerializeField] int streakLength = 5;
    [SerializeField] int streakBonus = 20;
    [SerializeField] int levelBonus = 50;

    [Header("Rules")]
    [SerializeField] int presentsPerLevel = 10;
    [SerializeField] int maxLives = 3;

    [Header("Power-ups (seconds)")]
    [SerializeField] float sleighRushSeconds = 5f;
    [SerializeField] float presentFrenzySeconds = 8f;

    [Header("Level table: element 0 = level 1")]
    [SerializeField] LevelSettings[] levels =
    {
        new LevelSettings(3.0f, 1.2f, 0.20f, 0.00f),
        new LevelSettings(3.5f, 1.0f, 0.25f, 0.05f),
        new LevelSettings(4.0f, 0.9f, 0.30f, 0.05f),
        new LevelSettings(4.5f, 0.8f, 0.35f, 0.07f),
    };

    [Header("After the last row, each extra level adds")]
    [SerializeField] float fallSpeedStep = 0.3f;
    [SerializeField] float spawnIntervalStep = 0.05f;
    [SerializeField] float minSpawnInterval = 0.5f;
    [SerializeField] float coalChanceStep = 0.02f;
    [SerializeField] float maxCoalChance = 0.45f;

    public int Score { get; private set; }
    public int Level { get; private set; }
    public int Progress { get; private set; }
    public int PresentsPerLevel => presentsPerLevel;
    public int Lives { get; private set; }
    public int MaxLives => maxLives;
    public int Streak { get; private set; }
    public int PresentsCaught { get; private set; }
    public int CoalHits { get; private set; }
    public bool IsPlaying { get; private set; }
    public bool IsNewBest { get; private set; }
    public PowerUpType ActivePowerUp { get; private set; }
    public float PowerUpTimeLeft { get; private set; }
    public float PowerUpDuration { get; private set; }
    public LevelSettings CurrentSettings { get; private set; }
    public int ScoreMultiplier => ActivePowerUp == PowerUpType.PresentFrenzy ? 2 : 1;

    public event Action Changed;                       // refresh the HUD
    public event Action<int> LevelUp;                  // new level number
    public event Action GoldenCaught;                  // opens the shout window
    public event Action StreakBonus;                   // every 5 in a row
    public event Action LastLife;                      // lives dropped to 1
    public event Action SnowballHitSleigh;             // Person A freezes the sleigh
    public event Action<PowerUpType> PowerUpStarted;   // Person A: Sleigh Rush
    public event Action PowerUpEnded;
    public event Action RoundOver;                     // game over screen

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        StartRound();
    }

    void Update()
    {
        if (ActivePowerUp == PowerUpType.None) return;

        PowerUpTimeLeft -= Time.deltaTime;
        if (PowerUpTimeLeft <= 0f) EndPowerUp();
    }

    public void StartRound()
    {
        Score = 0;
        Level = 1;
        Progress = 0;
        Lives = maxLives;
        Streak = 0;
        PresentsCaught = 0;
        CoalHits = 0;
        IsNewBest = false;
        ActivePowerUp = PowerUpType.None;
        PowerUpTimeLeft = 0f;
        CurrentSettings = GetSettings(Level);
        IsPlaying = true;
        Time.timeScale = 1f;
        Changed?.Invoke();
    }

    // ---------- Called by Person A's sleigh ----------

    public void PresentCaught()
    {
        if (!IsPlaying) return;
        Score += presentPoints * ScoreMultiplier;
        CountCatch();
    }

    public void GoldenPresentCaught()
    {
        if (!IsPlaying) return;
        Score += goldenPoints * ScoreMultiplier;
        CountCatch();
        GoldenCaught?.Invoke();
    }

    public void CoalHit()
    {
        if (!IsPlaying) return;
        Lives = Mathf.Max(0, Lives - 1);
        Streak = 0;
        CoalHits++;
        Changed?.Invoke();

        if (Lives == 1) LastLife?.Invoke();
        if (Lives == 0) EndRound();
    }

    public void CandyCaneCaught()
    {
        if (!IsPlaying) return;
        Lives = Mathf.Min(maxLives, Lives + 1);
        Changed?.Invoke();
    }

    public void SnowballHit()
    {
        if (!IsPlaying) return;
        SnowballHitSleigh?.Invoke();
    }

    // ---------- Called by ShoutWindow ----------

    public void StartPowerUp(PowerUpType type)
    {
        if (!IsPlaying || ActivePowerUp != PowerUpType.None || type == PowerUpType.None) return;

        ActivePowerUp = type;
        PowerUpDuration = type == PowerUpType.SleighRush ? sleighRushSeconds : presentFrenzySeconds;
        PowerUpTimeLeft = PowerUpDuration;
        PowerUpStarted?.Invoke(type);
        Changed?.Invoke();
    }

    // ---------- Game over ----------

    public void EndRound()
    {
        if (!IsPlaying) return;
        IsPlaying = false;
        if (ActivePowerUp != PowerUpType.None) EndPowerUp();

        if (Score > HighScore.Load())
        {
            HighScore.Save(Score);
            IsNewBest = true;
        }

        Time.timeScale = 0f;   // freezes falling objects and the sleigh
        RoundOver?.Invoke();
    }

    // ---------- Test helper (key N) ----------

    public void SkipLevel()
    {
        if (!IsPlaying) return;
        DoLevelUp();
        Changed?.Invoke();
    }

    // ---------- Internal ----------

    void CountCatch()
    {
        PresentsCaught++;
        Streak++;
        if (Streak % streakLength == 0)
        {
            Score += streakBonus;
            StreakBonus?.Invoke();
        }

        Progress++;
        if (Progress >= presentsPerLevel) DoLevelUp();

        Changed?.Invoke();
    }

    void DoLevelUp()
    {
        Level++;
        Progress = 0;
        Score += levelBonus;
        CurrentSettings = GetSettings(Level);
        LevelUp?.Invoke(Level);
    }

    void EndPowerUp()
    {
        ActivePowerUp = PowerUpType.None;
        PowerUpTimeLeft = 0f;
        PowerUpEnded?.Invoke();
        Changed?.Invoke();
    }

    public LevelSettings GetSettings(int level)
    {
        int last = levels.Length - 1;
        LevelSettings row = levels[Mathf.Clamp(level - 1, 0, last)];
        int extra = level - levels.Length;
        if (extra <= 0) return row;

        // Past the table: keep getting harder, with limits.
        return new LevelSettings(
            row.fallSpeed + fallSpeedStep * extra,
            Mathf.Max(minSpawnInterval, row.spawnInterval - spawnIntervalStep * extra),
            Mathf.Min(maxCoalChance, row.coalChance + coalChanceStep * extra),
            row.goldenChance);
    }
}