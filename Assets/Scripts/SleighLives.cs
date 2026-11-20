// Lives logic and coal logic 

using System.Collections;
using UnityEngine;
using TMPro;

public class SleighLives : MonoBehaviour
{
    [Header("Lives")]
    [SerializeField] int startingLives = 3;

    [Header("HUD")]
    [SerializeField] TMP_Text livesText;
    [SerializeField] TMP_Text warningText;
    [SerializeField] TMP_Text gameOverText;

    int currentLives;
    bool gameOver = false;

    void Start()
    {
        currentLives = startingLives;

        UpdateLivesText();

        if (warningText != null)
            warningText.text = "";

        if (gameOverText != null)
            gameOverText.text = "";
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Ignore anything that isn't coal.
        if (!other.CompareTag("Coal"))
            return;

        // Ignore collisions after game over.
        if (gameOver)
            return;

        // Prevent repeated hits from the same coal.
        other.gameObject.SetActive(false);
        Destroy(other.gameObject);

        // Lose exactly one life.
        currentLives--;

        Debug.Log("Coal hit! Lives remaining: " + currentLives);

        UpdateLivesText();

        if (currentLives == 1)
        {
            StartCoroutine(ShowLastLifeWarning());
        }

        if (currentLives <= 0)
        {
            currentLives = 0;
            gameOver = true;
            UpdateLivesText();

            if (gameOverText != null)
                gameOverText.text = "GAME OVER!";

            Debug.Log("Game Over!");
        }
    }

    void UpdateLivesText()
    {
        if (livesText != null)
            livesText.text = "Lives: " + currentLives;
    }

    IEnumerator ShowLastLifeWarning()
    {
        if (warningText != null)
            warningText.text = "Last life!";

        yield return new WaitForSeconds(1.5f);

        if (warningText != null)
            warningText.text = "";
    }
}
