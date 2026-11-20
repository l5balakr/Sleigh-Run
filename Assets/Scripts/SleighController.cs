using UnityEngine;

using UnityEngine.InputSystem;

void Start()
{
    if (GameManager.Instance != null)
    {
        GameManager.Instance.PowerUpStarted += OnPowerUpStarted;
        GameManager.Instance.PowerUpEnded += OnPowerUpEnded;
    }
}

void OnPowerUpStarted(PowerUpType type)
{
    if (type == PowerUpType.SleighRush)
        speedMultiplier = 2f;
}

void OnPowerUpEnded()
{
    speedMultiplier = 1f;
}

void OnDestroy()
{
    if (GameManager.Instance != null)
    {
        GameManager.Instance.PowerUpStarted -= OnPowerUpStarted;
        GameManager.Instance.PowerUpEnded -= OnPowerUpEnded;
    }
}

// US-2: move the sleigh with the keyboard. US-3: keep it on screen. 

public class SleighController : MonoBehaviour

{

    [SerializeField] float speed = 6f;   // can be changed in the Inspector 
    float speedMultiplier = 1f;


    void Update()

    {

        Move(ReadKeyboard());

    }



    // The joystick will call this same method later (US-5). 

    public void Move(Vector2 input)

    {

        // Diagonal is not faster than straight (TC-07) 

        if (input.sqrMagnitude > 1f) input = input.normalized;



        // Time.deltaTime = same speed at any frame rate (TC-08) 

        Vector3 next = transform.position + (Vector3)(input * speed * speedMultiplier * Time.deltaTime);

        transform.position = ClampToScreen(next);

    }



    Vector2 ReadKeyboard()

    {

        var kb = Keyboard.current;

        if (kb == null) return Vector2.zero;



        float x = 0f, y = 0f;

        if (kb.leftArrowKey.isPressed || kb.aKey.isPressed) x -= 1f;

        if (kb.rightArrowKey.isPressed || kb.dKey.isPressed) x += 1f;

        if (kb.downArrowKey.isPressed || kb.sKey.isPressed) y -= 1f;

        if (kb.upArrowKey.isPressed || kb.wKey.isPressed) y += 1f;

        return new Vector2(x, y);

    }



    // Screen edges come from the camera, so any aspect ratio works (TC-09 to TC-11) 

    Vector3 ClampToScreen(Vector3 pos)

    {

        Camera cam = Camera.main;
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;
        Vector2 half = GetComponent<SpriteRenderer>().bounds.extents;
        Vector3 c = cam.transform.position;



        pos.x = Mathf.Clamp(pos.x, c.x - halfWidth + half.x, c.x + halfWidth - half.x);

        pos.y = Mathf.Clamp(pos.y, c.y - halfHeight + half.y, c.y + halfHeight - half.y);

        return pos;

    }

}

