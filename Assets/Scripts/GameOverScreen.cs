using System.Collections;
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

    GameManager gm;

    void Start()
    {
        gm = GameManager.Instance;
        gm.RoundOver += OnRoundOver;
        if (panel != null) panel.SetActive(false);
    }

    void OnDestroy()
    {
        if (gm != null) gm.RoundOver -= OnRoundOver;
    }

    void OnRoundOver()
    {
        StartCoroutine(Show());
    }

    IEnumerator Show()
    {
        yield return new WaitForSecondsRealtime(delaySeconds);

        if (finalScoreText != null) finalScoreText.text = gm.Score.ToString("0000");
        if (statsText != null)
            statsText.text = "Level " + gm.Level + "  ·  " + gm.PresentsCaught + " presents  ·  " + gm.CoalHits + " coal hits";
        if (bestText != null) bestText.text = HighScore.Format(HighScore.Load());
        if (newBestBadge != null) newBestBadge.SetActive(gm.IsNewBest);

        panel.SetActive(true);

        if (playAgainButton != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(playAgainButton);
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }
}