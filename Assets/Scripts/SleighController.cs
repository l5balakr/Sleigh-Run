
using UnityEngine;
using UnityEngine.InputSystem;

// US-2: Keyboard movement
// US-3: Keep sleigh on screen
// US-13: Sleigh Rush power-up

public class SleighController : MonoBehaviour
{
    [SerializeField] float speed = 6f;

    float speedMultiplier = 1f;

    void Start()
    {
        // Listen for power-up events from GameManager.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.PowerUpStarted += OnPowerUpStarted;
            GameManager.Instance.PowerUpEnded += OnPowerUpEnded;
        }
    }

    void Update()
    {
        // Stop movement when the round ends.
        if (GameManager.Instance != null &&
            !GameManager.Instance.IsPlaying)
            return;

        Move(ReadKeyboard());
    }

    // The joystick can call this method.
    public void Move(Vector2 input)
    {
        if (GameManager.Instance != null &&
            !GameManager.Instance.IsPlaying)
            return;

        // Diagonal movement is not faster than straight.
        if (input.sqrMagnitude > 1f)
            input = input.normalized;

        Vector3 next = transform.position +
            (Vector3)(input * speed * speedMultiplier * Time.deltaTime);

        transform.position = ClampToScreen(next);
    }

    Vector2 ReadKeyboard()
    {
        var kb = Keyboard.current;

        if (kb == null)
            return Vector2.zero;

        float x = 0f, y = 0f;

        if (kb.leftArrowKey.isPressed || kb.aKey.isPressed)
            x -= 1f;

        if (kb.rightArrowKey.isPressed || kb.dKey.isPressed)
            x += 1f;

        if (kb.downArrowKey.isPressed || kb.sKey.isPressed)
            y -= 1f;

        if (kb.upArrowKey.isPressed || kb.wKey.isPressed)
            y += 1f;

        return new Vector2(x, y);
    }

    Vector3 ClampToScreen(Vector3 pos)
    {
        Camera cam = Camera.main;
        if (cam == null) return pos;

        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;
        Vector2 half = GetComponent<SpriteRenderer>().bounds.extents;
        Vector3 c = cam.transform.position;

        pos.x = Mathf.Clamp(
            pos.x,
            c.x - halfWidth + half.x,
            c.x + halfWidth - half.x
        );

        pos.y = Mathf.Clamp(
            pos.y,
            c.y - halfHeight + half.y,
            c.y + halfHeight - half.y
        );

        return pos;
    }

    void OnPowerUpStarted(PowerUpType type)
    {
        if (type == PowerUpType.SleighRush)
        {
            speedMultiplier = 2f;
            Debug.Log("Sleigh Rush activated!");
        }
    }

    void OnPowerUpEnded()
    {
        speedMultiplier = 1f;
        Debug.Log("Sleigh Rush ended.");
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.PowerUpStarted -= OnPowerUpStarted;
            GameManager.Instance.PowerUpEnded -= OnPowerUpEnded;
        }
    }
}
