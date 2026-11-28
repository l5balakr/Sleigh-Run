using System.Collections;
using UnityEngine;

public class SnowballFreeze : MonoBehaviour
{
    [SerializeField] float freezeSeconds = 1f;
    [SerializeField] MonoBehaviour[] movementScripts;            // drag in: Hardware Sleigh Input, Sleigh Controller
    [SerializeField] Color frozenColor = new Color(0.6f, 0.85f, 1f);
    // new snowfreeze png addition
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite frozenSprite;

    GameManager gm;
    SpriteRenderer sr;
    Rigidbody2D rb;
    Color normalColor;
    Coroutine running;

    void Start()
    {
        gm = GameManager.Instance;
        if (gm != null) gm.SnowballHitSleigh += Freeze;

        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        if (sr != null && normalSprite == null)
            normalSprite = sr.sprite;
    }

    void OnDestroy()
    {
        if (gm != null) gm.SnowballHitSleigh -= Freeze;
    }

    void Freeze()
    {
        if (running != null) StopCoroutine(running);   // a second snowball restarts the timer
        running = StartCoroutine(FreezeRoutine());
    }

    IEnumerator FreezeRoutine()
    {
        SetMovement(false);
        if (rb != null) rb.linearVelocity = Vector2.zero;
        if (sr != null && frozenSprite != null)
        {
            sr.sprite = frozenSprite;
            sr.color = Color.white;
        }

        yield return new WaitForSeconds(freezeSeconds);

        SetMovement(true);
         // NEW: Restore normal sprite
        if (sr != null && normalSprite != null)
        {
            sr.sprite = normalSprite;
            sr.color = Color.white;
        }
        running = null;
    }

    void SetMovement(bool on)
    {
        foreach (MonoBehaviour m in movementScripts)
            if (m != null) m.enabled = on;
    }
}