using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Components;

public class HealthRespawn : NetworkBehaviour
{
    private PlayerHealth _health;
    private NetworkTransform _networkTransform;
    // 서버가 스폰한 자리. 서버 창에서만 기억함
    private Vector3 _spawnPosition;

    private void Awake()
    {
        CacheComponents();
    }

    public override void OnNetworkSpawn()
    {
        RememberSpawnPosition();
        BindHealthEvents();
    }

    public override void OnNetworkDespawn()
    {
        UnbindHealthEvents();
    }

    private void CacheComponents()
    {
        _health = GetComponent<PlayerHealth>();
        _networkTransform = GetComponent<NetworkTransform>();
    }

    // 서버에서 스폰된 순간의 위치가 스폰 지점
    private void RememberSpawnPosition()
    {
        if (!IsServer) return;
        _spawnPosition = transform.position;
    }

    // 쓰러짐은 서버 창에서만 알리므로 서버만 스폰과 디스폰에 맞춰 구독과 해제
    private void BindHealthEvents()
    {
        if (!IsServer) return;
        _health.OnDied += HandleDied;
    }

    private void UnbindHealthEvents()
    {
        if (!IsServer) return;
        _health.OnDied -= HandleDied;
    }

    // 체력은 서버가 채우고, 위치는 권한을 가진 소유자 창이 옮김
    private void HandleDied()
    {
        _health.ResetHealth();
        TeleportRpc(_spawnPosition);
        Debug.Log($"HealthRespawn: {name} 소유자 {OwnerClientId} 리스폰");
    }

    [Rpc(SendTo.Owner)]
    private void TeleportRpc(Vector3 position)
    {
        _networkTransform.Teleport(position, transform.rotation, transform.localScale);
        Debug.Log($"HealthRespawn: {name} 스폰 지점 {position}으로 Teleport");
    }
}
