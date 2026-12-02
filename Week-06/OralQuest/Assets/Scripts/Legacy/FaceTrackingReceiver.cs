using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Text;

public class FaceTrackingReceiver : MonoBehaviour
{
    private UdpClient client;
    private const int PORT = 5005;
    [SerializeField] private bool showMetrics = true;

    public int Repetitions { get; private set; }

    void OnEnable()
    {
        client = new UdpClient(
            new IPEndPoint(IPAddress.Loopback, PORT)
        );

        Debug.Log("Face Tracking Receiver is ready!");
    }

    void Update()
    {
        if (client == null)
            return;

        while (client.Available > 0)
        {
            IPEndPoint sender = new IPEndPoint(IPAddress.Any, 0);

            byte[] data = client.Receive(ref sender);
            string message = Encoding.UTF8.GetString(data);

            if (int.TryParse(message, out int count) && count >= 0)
            {
                Repetitions = count;
                Debug.Log("Repetitions: " + Repetitions);
            }
        }
    }

    void OnDisable()
    {
        client?.Close();
        client = null;
    }
}
