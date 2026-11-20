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

    GameManager gm;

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
        if (scoreText != null) scoreText.text = "Score: " + gm.Score.ToString("0000");
        if (levelText != null) levelText.text = "Level " + gm.Level;
        if (progressText != null) progressText.text = gm.Progress + " / " + gm.PresentsPerLevel;
        if (progressFill != null) progressFill.fillAmount = (float)gm.Progress / gm.PresentsPerLevel;
        if (livesText != null) livesText.text = "Lives: " + gm.Lives;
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