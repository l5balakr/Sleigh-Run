
using System;
using System.Globalization;
using System.IO.Ports;
using UnityEngine;
using UnityEngine.InputSystem;

public class SerialTest : MonoBehaviour
{
    public string portName = "/dev/cu.usbmodem1401";
    public int baud = 9600;

    SerialPort port;

    public int x = 512;
    public int y = 50;
    public int boost = 0;

    private bool boostTriggered;
    private bool previousBoost;

    void Start()
    {
        try
        {
            port = new SerialPort(portName, baud);
            port.ReadTimeout = 20;
            port.Open();

            Debug.Log("Arduino connected!");
        }
        catch (Exception e)
        {
            Debug.LogError("Arduino connection failed: " + e.Message);
        }
    }

    void Update()
    {
        if (port == null || !port.IsOpen)
            return;

        // Space simulates catching a golden present
        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            OpenShoutWindow();
        }

        try
        {
            while (port.BytesToRead > 0)
            {
                string line = port.ReadLine().Trim();
                string[] p = line.Split(',');

                if (p.Length != 3)
                    continue;

                if (!int.TryParse(p[0], NumberStyles.Integer,
                    CultureInfo.InvariantCulture, out int newX) ||
                    !int.TryParse(p[1], NumberStyles.Integer,
                    CultureInfo.InvariantCulture, out int newY) ||
                    !int.TryParse(p[2], NumberStyles.Integer,
                    CultureInfo.InvariantCulture, out int newBoost))
                    continue;

                x = newX;
                y = newY;
                boost = newBoost;

                if (boost == 1 && !previousBoost)
                {
                    boostTriggered = true;
                    Debug.Log("BOOST!");
                }

                previousBoost = (boost == 1);
            }
        }
        catch (TimeoutException) { }
        catch (Exception e)
        {
            Debug.LogWarning("Serial error: " + e.Message);
        }
    }

    public void OpenShoutWindow()
    {
        if (port == null || !port.IsOpen)
            return;

        try
        {
            port.Write("W");
            Debug.Log("Shout window opened! HO HO HO!");
        }
        catch (Exception e)
        {
            Debug.LogWarning("Serial write error: " + e.Message);
        }
    }

    public bool ConsumeBoost()
    {
        if (!boostTriggered)
            return false;

        boostTriggered = false;
        return true;
    }

    void OnDestroy()
    {
        if (port != null && port.IsOpen)
            port.Close();
    }
}
