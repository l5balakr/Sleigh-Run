using System.Globalization;
using System.IO.Ports;
using System.Threading;
using UnityEngine;

public class JoystickSerial : MonoBehaviour
{
    [SerializeField] string portName = "COM3";   // Mac: /dev/cu.usbmodemXXXX
    [SerializeField] int baudRate = 9600;        // must match Serial.begin()
    [SerializeField] SleighController sleigh;
    [SerializeField] bool invertY = false;       // tick if up/down is reversed

    public bool ButtonPressed { get; private set; }

    SerialPort port;
    Thread readThread;
    volatile bool running;
    readonly object lockObj = new object();
    Vector2 latestInput;
    bool latestButton;

    void Start()
    {
        if (sleigh == null) sleigh = GetComponent<SleighController>();

        try
        {
            port = new SerialPort(portName, baudRate);
            port.NewLine = "\n";
            port.ReadTimeout = 100;
            port.DtrEnable = true;   
            port.Open();
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"Joystick not connected on {portName}: {e.Message}. Keyboard still works.");
            return;
        }

        running = true;
        readThread = new Thread(ReadLoop) { IsBackground = true };
        readThread.Start();
    }

    void ReadLoop()
    {
        while (running)
        {
            try
            {
                string[] parts = port.ReadLine().Trim().Split(',');
                if (parts.Length != 3) continue;

                if (float.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float x) &&
                    float.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float y))
                {
                    lock (lockObj)
                    {
                        latestInput = new Vector2(x, y);
                        latestButton = parts[2] == "1";
                    }
                }
            }
            catch (System.TimeoutException) { }      // no line yet, keep waiting
            catch (System.Exception) { if (!running) break; }
        }
    }

    void Update()
    {
        Vector2 input;
        lock (lockObj)
        {
            input = latestInput;
            ButtonPressed = latestButton;
        }
        if (invertY) input.y = -input.y;

        if (sleigh != null) sleigh.Move(input);   // same method the keyboard uses
    }

    void OnDestroy()
    {
        running = false;
        readThread?.Join(200);
        if (port != null && port.IsOpen) port.Close();
    }
}