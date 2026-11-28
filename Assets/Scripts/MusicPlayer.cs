using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class MusicPlayer : MonoBehaviour
{
    public static MusicPlayer Instance { get; private set; }

    [SerializeField, Range(0f, 1f)] float volume = 0.5f;   
    [SerializeField] float pitchPerLevel = 0.03f;           
    [SerializeField] float maxPitch = 1.25f;

    AudioSource source;
    GameManager gm;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);           
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        source = GetComponent<AudioSource>();
        source.loop = true;
        source.playOnAwake = false;
        source.volume = volume;
        ApplyMute();
        if (!source.isPlaying) source.Play();

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        if (Instance != this) return;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (gm != null) gm.LevelUp -= OnLevelUp;
    }

    void Start()
    {
        HookGameManager();   
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        HookGameManager();
    }

    void HookGameManager()
    {
        if (gm != null) gm.LevelUp -= OnLevelUp;
        gm = GameManager.Instance;                  
        if (gm != null) gm.LevelUp += OnLevelUp;
        source.pitch = 1f;                          
    }

    void OnLevelUp(int level)
    {
        source.pitch = Mathf.Min(maxPitch, 1f + pitchPerLevel * (level - 1));
    }

    public void Duck(float toVolume, float seconds)
    {
        if (source == null) return;
        if (duckRoutine != null) StopCoroutine(duckRoutine);
        duckRoutine = StartCoroutine(DuckRoutine(toVolume, seconds));
    }

    Coroutine duckRoutine;

    System.Collections.IEnumerator DuckRoutine(float toVolume, float seconds)
    {
        source.volume = volume * toVolume;
        yield return new WaitForSecondsRealtime(seconds);  
        float t = 0f;
        while (t < 0.4f)                                    
        {
            t += Time.unscaledDeltaTime;
            source.volume = Mathf.Lerp(volume * toVolume, volume, t / 0.4f);
            yield return null;
        }
        source.volume = volume;
        duckRoutine = null;
    }

    public void ApplyMute()
    {
        if (source != null) source.mute = !MusicToggle.MusicOn;
    }
}