using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using TMPro;

public class StartScreen : MonoBehaviour
{
    [SerializeField] string gameScene = "DroppingObjectsScene";  
    [SerializeField] TMP_Text bestText;
    [SerializeField] GameObject howToPlayPanel;
    [SerializeField] GameObject startButton;          
    [SerializeField] GameObject howToPlayBackButton;

    void Start()
    {
        Time.timeScale = 1f;
        if (bestText != null) bestText.text = HighScore.Format(HighScore.Load());
        if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
        Select(startButton);
    }

    public void StartGame()
    {
        SceneManager.LoadScene(gameScene);
    }

    public void ShowHowToPlay()
    {
        howToPlayPanel.SetActive(true);
        Select(howToPlayBackButton);
    }

    public void HideHowToPlay()
    {
        howToPlayPanel.SetActive(false);
        Select(startButton);
    }

    void Select(GameObject button)
    {
        if (button != null && EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(button);
    }
}