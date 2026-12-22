using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Netcode;

public class BattlePlacer : NetworkBehaviour
{
    private const string BATTLE_SCENE = "Battle";
    private const int NO_SPAWN_POINT = -1;

    [SerializeField] private NetworkObject _playerPrefab;
    [SerializeField] private Transform[] _spawnPoints;

    // 클라이언트 ID마다 그 플레이어가 선 스폰 지점 번호
    private Dictionary<ulong, int> _spawnPointByClient = new Dictionary<ulong, int>();

    public override void OnNetworkSpawn()
    {
        BindNetworkEvents();
    }

    public override void OnNetworkDespawn()
    {
        UnbindNetworkEvents();
    }

    // 플레이어는 서버만 세우고, 이 씬이 열려 있는 동안의 이벤트만 받으면 되므로 스폰과 디스폰에 맞춰 구독과 해제
    private void BindNetworkEvents()
    {
        if (!IsServer) return;
        NetworkManager.SceneManager.OnLoadEventCompleted += HandleLoadEventCompleted;
        NetworkManager.OnConnectionEvent += HandleConnectionEvent;
    }

    private void UnbindNetworkEvents()
    {
        if (!IsServer) return;
        NetworkManager.OnConnectionEvent -= HandleConnectionEvent;
        // Shutdown으로 디스폰될 때는 SceneManager가 먼저 사라질 수 있음
        if (NetworkManager.SceneManager == null) return;
        NetworkManager.SceneManager.OnLoadEventCompleted -= HandleLoadEventCompleted;
    }

    // Battle을 다 불러온 클라이언트를 모두 세움
    private void HandleLoadEventCompleted(string sceneName, LoadSceneMode loadSceneMode,
        List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        if (sceneName != BATTLE_SCENE) return;
        foreach (ulong clientId in clientsCompleted)
        {
            SpawnPlayer(clientId);
        }
    }

    // 전투 중에 들어온 클라이언트는 로드 완료 이벤트에 없으므로 접속 이벤트에서 세움
    private void HandleConnectionEvent(NetworkManager networkManager, ConnectionEventData eventData)
    {
        if (eventData.EventType == ConnectionEvent.ClientConnected)
        {
            SpawnPlayer(eventData.ClientId);
        }
        else if (eventData.EventType == ConnectionEvent.ClientDisconnected)
        {
            _spawnPointByClient.Remove(eventData.ClientId);
        }
    }

    private void SpawnPlayer(ulong clientId)
    {
        int index = FindEmptySpawnPoint();
        if (index == NO_SPAWN_POINT)
        {
            Debug.LogWarning($"BattlePlacer: 빈 스폰 지점 없음, 클라이언트 {clientId}");
            return;
        }

        _spawnPointByClient.Add(clientId, index);
        Transform point = _spawnPoints[index];
        NetworkObject player = Instantiate(_playerPrefab, point.position, point.rotation);
        // 전투가 끝나 Battle이 내려가면 플레이어도 함께 거둠
        player.SpawnAsPlayerObject(clientId, true);
        Debug.Log($"BattlePlacer: 클라이언트 {clientId}, 스폰 지점 {index}");
    }

    private int FindEmptySpawnPoint()
    {
        for (int i = 0; i < _spawnPoints.Length; i++)
        {
            if (!_spawnPointByClient.ContainsValue(i)) return i;
        }
        return NO_SPAWN_POINT;
    }
}
