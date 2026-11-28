
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverScreen : MonoBehaviour
{
    [SerializeField] GameObject panel;
    [SerializeField] TMP_Text finalScoreText;
    [SerializeField] TMP_Text statsText;
    [SerializeField] TMP_Text bestText;
    [SerializeField] GameObject newBestBadge;
    [SerializeField] GameObject playAgainButton;
    [SerializeField] float delaySeconds = 1f;
    [SerializeField] string mainMenuScene = "StartMenu";

    // NEW: Leaderboard text
    [Header("Leaderboard")]
    [SerializeField] TMP_Text firstPlaceText;
    [SerializeField] TMP_Text secondPlaceText;
    [SerializeField] TMP_Text thirdPlaceText;

    // NEW: Hide gameplay UI
    [Header("Gameplay HUD")]
    [SerializeField] GameObject[] gameplayHUD;

    GameManager gm;

    // Prevent saving the same round twice
    bool roundRecorded = false;

    void Start()
    {
        gm = GameManager.Instance;

        if (gm != null)
            gm.RoundOver += OnRoundOver;

        if (panel != null)
            panel.SetActive(false);
    }

    void OnDestroy()
    {
        if (gm != null)
            gm.RoundOver -= OnRoundOver;
    }

    void OnRoundOver()
    {
        if (roundRecorded) return;

        roundRecorded = true;

        // NEW: Save this round's score
        Leaderboard.AddScore(gm.Score);

        StartCoroutine(Show());
    }

    IEnumerator Show()
    {
        yield return new WaitForSecondsRealtime(delaySeconds);

        if (finalScoreText != null)
            finalScoreText.text = gm.Score.ToString("0000");

        if (statsText != null)
            statsText.text =
                "Level " + gm.Level +
                "  ·  " + gm.PresentsCaught +
                " presents  ·  " + gm.CoalHits +
                " coal hits";

        if (bestText != null)
            bestText.text = HighScore.Format(HighScore.Load());

        if (newBestBadge != null)
            newBestBadge.SetActive(gm.IsNewBest);

        // NEW: Display the top 3
        UpdateLeaderboard();

        // NEW: Hide gameplay HUD
        if (gameplayHUD != null)
        {
            foreach (GameObject obj in gameplayHUD)
            {
                if (obj != null)
                    obj.SetActive(false);
            }
        }

        if (panel != null)
            panel.SetActive(true);

        if (playAgainButton != null &&
            EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(
                playAgainButton
            );
        }
    }

    // NEW: Refresh leaderboard display
    void UpdateLeaderboard()
    {
        List<int> scores = Leaderboard.LoadScores();

        if (firstPlaceText != null)
            firstPlaceText.text = scores.Count > 0
                ? scores[0].ToString("0000")
                : "----";

        if (secondPlaceText != null)
            secondPlaceText.text = scores.Count > 1
                ? scores[1].ToString("0000")
                : "----";

        if (thirdPlaceText != null)
            thirdPlaceText.text = scores.Count > 2
                ? scores[2].ToString("0000")
                : "----";
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(mainMenuScene);
    }
}
