// Catching presents logic
// PresentCatch.cs

using UnityEngine;
using TMPro;

public class PresentCatch : MonoBehaviour
{
    [Header("Scoring")]
    [SerializeField] int pointsPerPresent = 10;

    [Header("HUD")]
    [SerializeField] TMP_Text scoreText;

    int score = 0;
    int presentsCaught = 0;

    void Start()
    {
        UpdateScoreText();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Only react when touching a present
        if (!other.CompareTag("Present"))
            return;

        // Add points
        score += pointsPerPresent;

        // Count toward the next level
        presentsCaught++;

        Debug.Log("Present caught! +10 points");
        Debug.Log("Total Score: " + score);
        Debug.Log("Presents Caught: " + presentsCaught);

        // Update score display
        UpdateScoreText();

        // Remove the caught present
        other.gameObject.SetActive(false);
        Destroy(other.gameObject);
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score.ToString("0000");
        }
    }
}
