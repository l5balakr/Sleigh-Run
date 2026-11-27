using UnityEngine;

// Connects the Arduino sound sensor (SerialTest) to the shout window (ShoutWindow).
// Put this on ArduinoManager (same object as SerialTest).
public class ShoutSensorLink : MonoBehaviour
{
    [SerializeField] SerialTest serial;   // leave empty, it finds SerialTest itself

    GameManager gm;

    void Start()
    {
        if (serial == null) serial = GetComponent<SerialTest>();
        gm = GameManager.Instance;
        if (gm != null) gm.GoldenCaught += OnGoldenCaught;
    }

    void OnDestroy()
    {
        if (gm != null) gm.GoldenCaught -= OnGoldenCaught;
    }

    void OnGoldenCaught()
    {
        if (serial != null && gm.ActivePowerUp == PowerUpType.None)
            serial.OpenShoutWindow();          // tells the Arduino: listen for a shout
    }

    void Update()
    {
        if (serial == null) return;

        bool shouted = serial.ConsumeBoost();  // true once per shout
        if (shouted && ShoutWindow.IsOpen)
        {
            Debug.Log("Shout heard from the sensor!");
            ShoutWindow.ReportShout();
        }
    }
}