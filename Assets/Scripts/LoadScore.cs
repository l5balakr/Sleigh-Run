using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

// Temp test keys, will remove in M2
public class LoadScore : MonoBehaviour
{
    [SerializeField] int testScore = 420;
    [SerializeField] TMP_Text bestLabel;  

    void Start()
    {
        RefreshLabel();
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.kKey.wasPressedThisFrame)
        {
            HighScore.Save(testScore);
            Debug.Log("Saved test score: " + testScore);
            RefreshLabel();
        }

        if (kb.lKey.wasPressedThisFrame)
            Debug.Log("Loaded best score: " + HighScore.Load());
    }

    void RefreshLabel()
    {
        if (bestLabel != null)
            bestLabel.text = HighScore.Format(HighScore.Load());
    }
}