using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ShoutWindow : MonoBehaviour
{
    public static bool IsOpen { get; private set; }
    static bool shoutHeard;

    // Called by the sound sensor script when it hears a shout.
    public static void ReportShout()
    {
        if (IsOpen) shoutHeard = true;
    }

    [SerializeField] float windowSeconds = 4f;            // hidden limit: too slow = no power-up
    [SerializeField] GameObject shoutPanel;               // the box on screen
    [SerializeField] TMP_Text shoutText;                  // the text inside the box
    [SerializeField] string message = "SHOUT\nHO HO HO!";
    [SerializeField] bool pulse = true;                   // text gently grows and shrinks
    [SerializeField] bool spaceKeyCountsAsShout = true;   // backup for testing without hardware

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
        if (gm.ActivePowerUp != PowerUpType.None) return;   // one power-up at a time
        IsOpen = true;
        shoutHeard = false;
        timeLeft = windowSeconds;
        if (shoutText != null) shoutText.text = message;
        if (shoutPanel != null) shoutPanel.SetActive(true);
    }

    void Close()
    {
        IsOpen = false;
        shoutHeard = false;
        if (shoutText != null) shoutText.transform.localScale = Vector3.one;
        if (shoutPanel != null) shoutPanel.SetActive(false);
    }

    void Update()
    {
        if (!IsOpen) return;

        if (spaceKeyCountsAsShout && Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            shoutHeard = true;

        if (shoutHeard)
        {
            PowerUpType[] options = { PowerUpType.SleighRush, PowerUpType.DoublePoints, PowerUpType.PresentFrenzy };
            PowerUpType type = options[Random.Range(0, options.Length)];
            Close();
            gm.StartPowerUp(type);
            return;
        }

        if (pulse && shoutText != null)
            shoutText.transform.localScale = Vector3.one * (1f + 0.08f * Mathf.Sin(Time.time * 10f));

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f) Close();   // too slow: points kept, no power-up
    }
}