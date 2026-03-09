using UnityEngine;
using TMPro;
using Unity.Netcode;

public class CoinProperty : NetworkBehaviour
{
    // Number of coins player has collected
    private int Coin = 0;

    // Coin UI to display number of coins collected for each player
    public TextMeshProUGUI coinText;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;

        coinText = GameObject.Find("CoinText").GetComponent<TextMeshProUGUI>();
    }

    // When player picks up a coin, increment the amount of coins the player has
    private void OnTriggerEnter(Collider other)
    {
        // Only the current player affects the coin collection UI
        // Each player has a different amount depending on how many coins they collected
        if (!IsOwner) return;

        if (other.CompareTag("Coin"))
        {
            other.gameObject.SetActive(false);
            Coin++;
            coinText.text = "Coin: " + Coin.ToString();
            Debug.Log(Coin);
            NetworkObject coinNetworkObject = other.GetComponent<NetworkObject>();
            if (coinNetworkObject != null)
            {
                // Sending RPC from the client picking up the coin to the server to despawn the coin
                PickupCoinServerRpc(coinNetworkObject.NetworkObjectId);
            }
        }
    }

    // ServerRpc for the server to despawn the coin the client picked up
    [ServerRpc]
    void PickupCoinServerRpc(ulong coinId)
    {
        if (NetworkManager.Singleton.SpawnManager.SpawnedObjects
        .TryGetValue(coinId, out NetworkObject coin))
        {
            if (coin != null && coin.IsSpawned)
            {
                coin.Despawn();
            }
        }
    }
}
