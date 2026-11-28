using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HeaderBar : MonoBehaviour
{
    [Header("Numbers")]
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text levelText;
    [SerializeField] TMP_Text progressText;
    [SerializeField] Image progressFill;
    [SerializeField] TMP_Text livesText;

    [Header("Level-up banner")]
    [SerializeField] GameObject levelUpBanner;
    [SerializeField] TMP_Text levelUpText;
    [SerializeField] float bannerSeconds = 1.5f;

    [Header("Life Icons")]
    [SerializeField] Image[] lifeIcons;
    [SerializeField] Sprite lifeFull;
    [SerializeField] Sprite lifeLast;
    [SerializeField] Sprite lifeLost;

    GameManager gm;


    void UpdateLifeIcons()
    {
        if (lifeIcons == null) return;

        for (int i = 0; i < lifeIcons.Length; i++)
        {
            if (lifeIcons[i] == null) continue;

            if (i >= gm.Lives)
            {
                // Life has been lost
                lifeIcons[i].sprite = lifeLost;
            }
            else if (gm.Lives == 1)
            {
                // Only one life remaining
                lifeIcons[i].sprite = lifeLast;
            }
            else
            {
                // Healthy life
                lifeIcons[i].sprite = lifeFull;
            }
        }
    }


    void Start()
    {
        gm = GameManager.Instance;
        gm.Changed += Refresh;
        gm.LevelUp += ShowBanner;
        if (levelUpBanner != null) levelUpBanner.SetActive(false);
        Refresh();
    }

    void OnDestroy()
    {
        if (gm == null) return;
        gm.Changed -= Refresh;
        gm.LevelUp -= ShowBanner;
    }


    void Refresh()
    {
        if (scoreText != null)
            scoreText.text = gm.Score.ToString("0000");

        if (levelText != null)
            levelText.text = "Level " + gm.Level;

        if (progressText != null)
            progressText.text =
                $"{gm.Progress} / {gm.PresentsPerLevel} presents to Level {gm.Level + 1}";

        if (progressFill != null)
            progressFill.fillAmount = gm.PresentsPerLevel > 0
                ? Mathf.Clamp01((float)gm.Progress / gm.PresentsPerLevel)
                : 0f;

        if (livesText != null)
            livesText.text = "LIVES";

        // Update the three life sprites
        UpdateLifeIcons();
    }


    void ShowBanner(int level)
    {
        if (levelUpBanner == null) return;
        StopAllCoroutines();
        StartCoroutine(Banner(level));
    }

    IEnumerator Banner(int level)
    {
        if (levelUpText != null) levelUpText.text = "LEVEL " + level + "!";
        levelUpBanner.SetActive(true);
        yield return new WaitForSeconds(bannerSeconds);
        levelUpBanner.SetActive(false);
    }
}