using UnityEngine;

public class ObjectsDropper : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] FallingObjects presentPrefab;
    [SerializeField] FallingObjects coalPrefab;
    [SerializeField] FallingObjects goldenPrefab;      // tag: GoldenPresent
    [SerializeField] FallingObjects candyCanePrefab;   // tag: CandyCane
    [SerializeField] FallingObjects snowballPrefab;    // tag: Snowball

    [Header("Unlock levels")]
    [SerializeField] int goldenFromLevel = 2;
    [SerializeField] int candyCaneFromLevel = 3;
    [SerializeField] int snowballFromLevel = 4;

    [Header("Chances for the extras")]
    [SerializeField, Range(0f, 1f)] float candyCaneChance = 0.05f;
    [SerializeField, Range(0f, 1f)] float snowballChance = 0.10f;

    GameManager gm;
    float timer;

    void Start()
    {
        gm = GameManager.Instance;
    }

    void Update()
    {
        if (gm == null || !gm.IsPlaying) return;

        LevelSettings s = gm.CurrentSettings;
        bool frenzy = gm.ActivePowerUp == PowerUpType.PresentFrenzy;
        float interval = frenzy ? s.spawnInterval * 0.5f : s.spawnInterval;

        timer += Time.deltaTime;
        if (timer >= interval)
        {
            timer = 0f;
            Spawn(Pick(s, frenzy));
        }

        foreach (Transform child in transform)
            if (child.TryGetComponent(out FallingObjects f)) f.fallSpeed = s.fallSpeed;
    }

    FallingObjects Pick(LevelSettings s, bool frenzy)
    {
        if (frenzy) return presentPrefab;
        if (Random.value < s.coalChance) return coalPrefab;

        int level = gm.Level;

        bool goldenAllowed = goldenPrefab != null
            && level >= goldenFromLevel
            && gm.ActivePowerUp == PowerUpType.None
            && !ShoutWindow.IsOpen
            && !GoldenOnScreen();
        if (goldenAllowed && Random.value < s.goldenChance) return goldenPrefab;

        if (candyCanePrefab != null && level >= candyCaneFromLevel
            && gm.Lives < gm.MaxLives && Random.value < candyCaneChance)
            return candyCanePrefab;

        if (snowballPrefab != null && level >= snowballFromLevel && Random.value < snowballChance)
            return snowballPrefab;

        return presentPrefab;
    }

    bool GoldenOnScreen()
    {
        foreach (Transform child in transform)
            if (child.CompareTag("GoldenPresent")) return true;
        return false;
    }

    void Spawn(FallingObjects prefab)
    {
        if (prefab == null)
        {
            Debug.LogWarning("ObjectsDropper: a prefab slot is empty in the Inspector.");
            return;
        }

        Camera cam = Camera.main;
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;
        Vector3 c = cam.transform.position;

        FallingObjects obj = Instantiate(prefab, transform);
        Vector2 half = obj.GetComponent<SpriteRenderer>().bounds.extents;

        float x = Random.Range(c.x - halfWidth + half.x, c.x + halfWidth - half.x);
        obj.transform.position = new Vector3(x, c.y + halfHeight + half.y, 0f);
        obj.fallSpeed = gm.CurrentSettings.fallSpeed;
    }
}