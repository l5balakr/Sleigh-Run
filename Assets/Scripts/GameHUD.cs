//GameHUD.cs
using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class GameHUD : MonoBehaviour
{
    [Header("HUD Text")]
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text livesText;
    [SerializeField] TMP_Text levelText;
    [SerializeField] TMP_Text progressText;
    [SerializeField] TMP_Text warningText;
    [SerializeField] Image progressFill;

    GameManager gm;
    Coroutine warningCoroutine;

    void Start()
    {
        gm = GameManager.Instance;

        if (gm == null)
        {
            Debug.LogError("GameManager not found!");
            return;
        }

        // Listen for changes in score, lives, and level.
        gm.Changed += UpdateHUD;

        // Listen for the last-life warning.
        gm.LastLife += ShowLastLifeWarning;

        // Display the initial values.
        UpdateHUD();

        if (warningText != null)
            warningText.text = "";
    }

    void UpdateHUD()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + gm.Score.ToString("0000");

        if (livesText != null)
            livesText.text = "Lives: " + gm.Lives;

        if (levelText != null)
            levelText.text = "Level: " + gm.Level;

        if (progressText != null)
            progressText.text =
                "Presents: " + gm.Progress + "/" + gm.PresentsPerLevel;
        if (progressFill != null)
        {
            progressFill.fillAmount =
                (float)gm.Progress / gm.PresentsPerLevel;
        }
    }

    void ShowLastLifeWarning()
    {
        if (warningCoroutine != null)
            StopCoroutine(warningCoroutine);

        warningCoroutine = StartCoroutine(LastLifeWarning());
    }

    IEnumerator LastLifeWarning()
    {
        if (warningText != null)
            warningText.text = "Last life!";

        yield return new WaitForSeconds(1.5f);

        if (warningText != null)
            warningText.text = "";

        warningCoroutine = null;
    }

    void OnDestroy()
    {
        if (gm == null) return;

        gm.Changed -= UpdateHUD;
        gm.LastLife -= ShowLastLifeWarning;
    }
}
