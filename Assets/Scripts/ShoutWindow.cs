using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ShoutWindow : MonoBehaviour
{
    public static bool IsOpen { get; private set; }
    static bool shoutHeard;

    public static void ReportShout()
    {
        if (IsOpen) shoutHeard = true;
    }

    [SerializeField] float windowSeconds = 3f;
    [SerializeField] GameObject shoutPanel;
    [SerializeField] TMP_Text countdownText;
    [SerializeField] bool spaceKeyCountsAsShout = true;

    GameManager gm;
    float timeLeft;

    void Start()
    {
        gm = GameManager.Instance;
        gm.GoldenCaught += Open;
        gm.RoundOver += Close;
        Close();
    }

    void OnDestroy()
    {
        IsOpen = false;
        if (gm == null) return;
        gm.GoldenCaught -= Open;
        gm.RoundOver -= Close;
    }

    void Open()
    {
        if (gm.ActivePowerUp != PowerUpType.None) return;
        IsOpen = true;
        shoutHeard = false;
        timeLeft = windowSeconds;
        if (shoutPanel != null) shoutPanel.SetActive(true);
    }

    void Close()
    {
        IsOpen = false;
        shoutHeard = false;
        if (shoutPanel != null) shoutPanel.SetActive(false);
    }

    void Update()
    {
        if (!IsOpen) return;

        if (spaceKeyCountsAsShout && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            shoutHeard = true;

        if (shoutHeard)
        {
            PowerUpType type = Random.value < 0.5f ? PowerUpType.SleighRush : PowerUpType.PresentFrenzy;
            Close();
            gm.StartPowerUp(type);
            return;
        }

        timeLeft -= Time.deltaTime;
        if (countdownText != null)
            countdownText.text = "HO HO HO!\n" + Mathf.CeilToInt(Mathf.Max(0f, timeLeft));

        if (timeLeft <= 0f) Close();
    }
}