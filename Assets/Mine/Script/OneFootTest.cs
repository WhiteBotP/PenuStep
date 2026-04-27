using UnityEngine;
using System.IO.Ports;

public class OneFootTest : MonoBehaviour
{
    public Transform controller;
    public string portName = "COM18"; 
    private SerialPort serialPort;

    private Vector3 lastPos;
    private float lastTriggerTime = -999f;
    private float cooldown = 1f; 

    void Start()
    {
        serialPort = new SerialPort(portName, 115200);
        serialPort.Open();
        lastPos = controller.position;
    }

    void Update()
    {
        Vector3 currPos = controller.position;
        Vector3 velocity = (currPos - lastPos) / Time.deltaTime;

        if (velocity.y < -1.0f && Time.time - lastTriggerTime > cooldown)
        {
            lastTriggerTime = Time.time;
            SendSignal();
        }

        lastPos = currPos;
    }

    void SendSignal()
    {
        if (serialPort.IsOpen)
        {
            serialPort.WriteLine("start");
            Debug.Log("Sent start to Arduino");
        }
    }

    void OnApplicationQuit()
    {
        if (serialPort.IsOpen) serialPort.Close();
    }
}