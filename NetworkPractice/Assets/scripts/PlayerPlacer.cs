using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;

public class PlayerPlacer : MonoBehaviour
{
    private const int NO_SPAWN_POINT = -1;

    [SerializeField] private NetworkObject _playerPrefab;
    [SerializeField] private Transform[] _spawnPoints;

    // 클라이언트 ID마다 그 플레이어가 선 스폰 지점 번호
    private Dictionary<ulong, int> _spawnPointByClient = new Dictionary<ulong, int>();

    private void Start()
    {
        // NetworkManager.Singleton이 정해진 뒤인 Start에서 구독
        BindNetworkEvents();
    }

    private void OnDestroy()
    {
        UnbindNetworkEvents();
    }

    private void BindNetworkEvents()
    {
        NetworkManager.Singleton.OnConnectionEvent += HandleConnectionEvent;
    }

    private void UnbindNetworkEvents()
    {
        // 씬을 닫을 때 NetworkManager가 먼저 파괴될 수 있음
        if (NetworkManager.Singleton == null) return;
        NetworkManager.Singleton.OnConnectionEvent -= HandleConnectionEvent;
    }

    private void HandleConnectionEvent(NetworkManager networkManager, ConnectionEventData eventData)
    {
        // 플레이어 스폰과 자리 관리는 서버만 하므로 클라이언트 창에서는 아무것도 하지 않음
        if (!networkManager.IsServer) return;
        if (eventData.EventType == ConnectionEvent.ClientConnected)
        {
            SpawnPlayer(eventData.ClientId);
        }
        else if (eventData.EventType == ConnectionEvent.ClientDisconnected)
        {
            ReleaseSpawnPoint(eventData.ClientId);
        }
    }

    private void SpawnPlayer(ulong clientId)
    {
        int index = FindEmptySpawnPoint();
        if (index == NO_SPAWN_POINT)
        {
            Debug.LogWarning($"PlayerPlacer: 빈 스폰 지점 없음, 클라이언트 {clientId}");
            return;
        }

        _spawnPointByClient.Add(clientId, index);
        Transform point = _spawnPoints[index];
        NetworkObject player = Instantiate(_playerPrefab, point.position, point.rotation);
        // 대기실의 캐릭터가 Battle로 따라가도록 destroyWithScene은 false
        player.SpawnAsPlayerObject(clientId, false);
        Debug.Log($"PlayerPlacer: 클라이언트 {clientId}, 스폰 지점 {index}");
    }

    // 나간 플레이어의 오브젝트는 이미 디스폰되었으므로 자리 기록만 지움
    private void ReleaseSpawnPoint(ulong clientId)
    {
        if (!_spawnPointByClient.Remove(clientId)) return;
        Debug.Log($"PlayerPlacer: 클라이언트 {clientId}의 자리 반환");
    }

    // 클라이언트 ID는 나갔다 들어오면 커지므로 ID가 아니라 비어 있는 지점을 고름
    private int FindEmptySpawnPoint()
    {
        for (int i = 0; i < _spawnPoints.Length; i++)
        {
            if (!_spawnPointByClient.ContainsValue(i)) return i;
        }
        return NO_SPAWN_POINT;
    }
}
