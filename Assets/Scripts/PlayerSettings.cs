using UnityEngine;
using Unity.Netcode;
using TMPro;
using Unity.Collections;

public class PlayerSettings : NetworkBehaviour
{
    // Setting up player name for each player spawned in
    [SerializeField] private TextMeshProUGUI playerName;
    private NetworkVariable<FixedString128Bytes> networkPlayerName = new NetworkVariable<FixedString128Bytes>(
        "Player: 0", NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    // Displaying player number
    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            networkPlayerName.Value = "Player: " + (OwnerClientId + 1);
        }
        playerName.text = networkPlayerName.Value.ToString();
    }
}
