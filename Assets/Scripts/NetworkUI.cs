using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

public class NetworkUI : NetworkBehaviour
{
    // Variables for the host, client, and server buttons along with player count
    [SerializeField] private Button hostButton;
    [SerializeField] private Button clientButton;
    [SerializeField] private Button serverButton;
    [SerializeField] private TextMeshProUGUI playerCount;

    // Variable to display the number of players to be read by everyone
    private NetworkVariable<int> playersNum = new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone);

    private void Awake()
    {
        // Buttons to start host, client, or server
        hostButton.onClick.AddListener(() =>
        {
            NetworkManager.Singleton.StartHost();

        });
        clientButton.onClick.AddListener(() =>
        {
            UnityTransport transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
            transport.ConnectionData.Address = "192.168.1.133"; // host IP
            transport.ConnectionData.Port = 7777;
            NetworkManager.Singleton.StartClient();

        });
        serverButton.onClick.AddListener(() =>
        {
            NetworkManager.Singleton.StartServer();
        });
    }

    private void Update()
    {
        // Displays the number of players
        playerCount.text = "Players: " + playersNum.Value.ToString();

        if (!IsServer) return;
        playersNum.Value = NetworkManager.Singleton.ConnectedClients.Count;
       
    }
}
