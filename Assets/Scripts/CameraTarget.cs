using UnityEngine;
using Unity.Netcode;
using Unity.Cinemachine;

public class CameraTarget : NetworkBehaviour
{
    [SerializeField] private Transform cameraTarget;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;

        CinemachineCamera freeLook = FindFirstObjectByType<CinemachineCamera>();

        freeLook.Follow = cameraTarget;
        freeLook.LookAt = cameraTarget;
    }
}
