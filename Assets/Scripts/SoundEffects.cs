using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SoundEffects : MonoBehaviour
{
    [Header("Clips (leave any empty to skip it)")]
    [SerializeField] AudioClip catchPresent;
    [SerializeField] AudioClip coalHit;
    [SerializeField] AudioClip goldenPresent;
    [SerializeField] AudioClip candyCane;
    [SerializeField] AudioClip snowballHit;
    [SerializeField] AudioClip powerUpStart;
    [SerializeField] AudioClip streakBonus;
    [SerializeField] AudioClip levelUp;
    [SerializeField] AudioClip lastLife;
    [SerializeField] AudioClip gameOver;
    [SerializeField] AudioClip newBest;

    [Header("Music ducking")]
    [SerializeField, Range(0f, 1f)] float duckTo = 0.3f;   // music drops to 30% volume
    [SerializeField] float duckSeconds = 0.6f;

    AudioSource source;
    GameManager gm;
    int lastPresents, lastCoal, lastLives;
    PowerUpType lastPowerUp = PowerUpType.None;

    void Start()
    {
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;

        gm = GameManager.Instance;
        if (gm == null) return;
        Remember();

        gm.Changed += OnChanged;
        gm.GoldenCaught += OnGolden;
        gm.SnowballHitSleigh += OnSnowball;
        gm.StreakBonus += OnStreak;
        gm.LevelUp += OnLevelUp;
        gm.LastLife += OnLastLife;
        gm.RoundOver += OnRoundOver;
    }

    void OnDestroy()
    {
        if (gm == null) return;
        gm.Changed -= OnChanged;
        gm.GoldenCaught -= OnGolden;
        gm.SnowballHitSleigh -= OnSnowball;
        gm.StreakBonus -= OnStreak;
        gm.LevelUp -= OnLevelUp;
        gm.LastLife -= OnLastLife;
        gm.RoundOver -= OnRoundOver;
    }

    void Update()
    {
        if (source != null) source.mute = !MusicToggle.MusicOn;

        if (gm.ActivePowerUp != lastPowerUp)
        {
            if (gm.ActivePowerUp != PowerUpType.None) Play(powerUpStart, duck: true);
            lastPowerUp = gm.ActivePowerUp;
        }
    }

    void OnChanged()
    {
        if (gm.CoalHits > lastCoal) Play(coalHit, duck: true);
        else if (gm.Lives > lastLives) Play(candyCane);
        else if (gm.PresentsCaught > lastPresents) Play(catchPresent);
        Remember();
    }

    void Remember()
    {
        lastPresents = gm.PresentsCaught;
        lastCoal = gm.CoalHits;
        lastLives = gm.Lives;
    }

    void OnGolden()                  => Play(goldenPresent);
    void OnSnowball()                => Play(snowballHit);
    void OnStreak()                  => Play(streakBonus);
    void OnLevelUp(int level)        => Play(levelUp, duck: true);
    void OnLastLife()                => Play(lastLife);
    void OnRoundOver()               => Play(gm.IsNewBest && newBest != null ? newBest : gameOver, duck: true);

    void Play(AudioClip clip, bool duck = false)
    {
        if (clip == null || !MusicToggle.MusicOn) return;
        source.PlayOneShot(clip);
        if (duck && MusicPlayer.Instance != null)
            MusicPlayer.Instance.Duck(duckTo, Mathf.Max(duckSeconds, clip.length));
    }
}