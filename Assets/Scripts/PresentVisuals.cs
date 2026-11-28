
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PresentVisuals : MonoBehaviour
{
    [SerializeField] private Sprite[] presentSprites;

    void Awake()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        if (presentSprites != null && presentSprites.Length > 0)
        {
            int randomIndex = Random.Range(0, presentSprites.Length);
            sr.sprite = presentSprites[randomIndex];
            sr.color = Color.white;
        }
    }
}
