using UnityEngine;

public class HardwareSleighInput : MonoBehaviour
{
    public SerialTest serial;
    public SleighController sleigh;

    [Header("Hand Sensor")]
    public float topPadding = 0.5f;
    public float bottomPadding = 0.5f;
    [Tooltip("Higher = smoother but slower to follow the hand")]
    public float smoothTime = 0.15f;
    [Tooltip("Ignore height changes smaller than this (world units)")]
    public float deadband = 0.08f;

    [Header("Joystick")]
    public float deadzone = 0.12f;

    float yVelocity;

    void Update()
    {
        if (serial == null || sleigh == null)
            return;

        // JOYSTICK: 0-1023 -> -1 to +1
        float xInput = Mathf.Clamp((serial.x - 512f) / 511f, -1f, 1f);
        if (Mathf.Abs(xInput) < deadzone)
            xInput = 0f;

        sleigh.Move(new Vector2(xInput, 0f));

        // HAND SENSOR: 0-100 -> screen Y, smoothed
        Camera cam = Camera.main;
        if (cam == null)
            return;

        float bottom = cam.transform.position.y - cam.orthographicSize + bottomPadding;
        float top    = cam.transform.position.y + cam.orthographicSize - topPadding;
        float targetY = Mathf.Lerp(bottom, top, Mathf.Clamp01(serial.y / 100f));

        Vector3 position = sleigh.transform.position;

        // Small wobbles in the reading are ignored; bigger moves glide smoothly.
        if (Mathf.Abs(targetY - position.y) > deadband)
            position.y = Mathf.SmoothDamp(position.y, targetY, ref yVelocity, smoothTime);
        else
            yVelocity = 0f;

        sleigh.transform.position = position;
    }
}