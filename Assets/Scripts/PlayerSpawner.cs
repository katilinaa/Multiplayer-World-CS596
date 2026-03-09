using UnityEngine;
using Unity.Netcode;

public class PlayerSpawner : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform spawnArea; // Or BoxCollider

    private void Start()
    {
        if (!NetworkManager.Singleton.IsServer) return;

        NetworkManager.Singleton.OnClientConnectedCallback += SpawnPlayerForClient;
    }

    private void SpawnPlayerForClient(ulong clientId)
    {
        // Pick a random position inside the spawn area
        Bounds bounds = spawnArea.GetComponent<BoxCollider>().bounds;
        float x = Random.Range(bounds.min.x, bounds.max.x);
        float z = Random.Range(bounds.min.z, bounds.max.z);
        float y = bounds.max.y + 0.5f;

        transform.position = new Vector3(x, y, z);
        transform.rotation = Quaternion.Euler(0f, 180f, 0f);

        // Instantiate and spawn
        GameObject player = Instantiate(playerPrefab, transform.position, transform.rotation);
        player.GetComponent<NetworkObject>().SpawnAsPlayerObject(clientId);

        Debug.Log("Spawned player for client: " + clientId);
    }
}