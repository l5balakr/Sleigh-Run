//HardwareSleighInput.cs
using UnityEngine;

public class HardwareSleighInput : MonoBehaviour
{
    public SerialTest serial;
    public SleighController sleigh;

    [Header("Hand Sensor")]
    public float topPadding = 0.5f;
    public float bottomPadding = 0.5f;

    [Header("Joystick")]
    public float deadzone = 0.12f;

    void Update()
    {
        if (serial == null || sleigh == null)
            return;

        // JOYSTICK: 0-1023 -> -1 to +1
        float xInput = Mathf.Clamp(
            (serial.x - 512f) / 511f, -1f, 1f
        );

        if (Mathf.Abs(xInput) < deadzone)
            xInput = 0f;

        sleigh.Move(new Vector2(xInput, 0f));

        // HAND SENSOR: 0-100 -> screen Y
        Camera cam = Camera.main;

        if (cam == null)
            return;

        float bottom = cam.transform.position.y
                     - cam.orthographicSize
                     + bottomPadding;

        float top = cam.transform.position.y
                  + cam.orthographicSize
                  - topPadding;

        float targetY = Mathf.Lerp(
            bottom,
            top,
            Mathf.Clamp01(serial.y / 100f)
        );

        Vector3 position = sleigh.transform.position;
        position.y = targetY;
        sleigh.transform.position = position;
    }
}
