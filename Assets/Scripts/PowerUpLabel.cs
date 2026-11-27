using UnityEngine;
using TMPro;

public class PowerUpLabel : MonoBehaviour
{
    [SerializeField] TMP_Text label;

    GameManager gm;

    void Start()
    {
        gm = GameManager.Instance;
        if (label != null) label.gameObject.SetActive(false);
    }

    void Update()
    {
        if (gm == null || label == null) return;

        bool active = gm.IsPlaying && gm.ActivePowerUp != PowerUpType.None;
        if (label.gameObject.activeSelf != active) label.gameObject.SetActive(active);
        if (!active) return;

        string name = gm.ActivePowerUp == PowerUpType.DoublePoints ? "DOUBLE POINTS!"
            : gm.ActivePowerUp == PowerUpType.SleighRush ? "SLEIGH RUSH!"
            : "PRESENT FRENZY!";
        label.text = name + "  " + Mathf.CeilToInt(gm.PowerUpTimeLeft);
    }
}