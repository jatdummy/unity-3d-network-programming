using System.Collections;
using UnityEngine;
using Unity.Netcode;

public class CoinSpawner : MonoBehaviour
{
    [SerializeField] private float _spawnAreaSize;
    [SerializeField] private Vector3 _gizmoOffset;
    [SerializeField] private NetworkObject _coinPrefab;
    [SerializeField] private float _spawnInterval;
    
    private Coroutine _spawnCoroutine;

    private void Start() => BindNetworkEvents();
    private void OnDestroy() => UnbindNetworkEvents();

    private void BindNetworkEvents()
    {
        NetworkManager.Singleton.OnServerStarted += HandleServerStarted;
        NetworkManager.Singleton.OnServerStopped += HandleServerStopped;
        // Battle에서 돌아오면 서버가 이미 시작된 상태라 OnServerStarted가 다시 오지 않으므로 바로 시작
        if (NetworkManager.Singleton.IsServer) HandleServerStarted();
    }

    private void UnbindNetworkEvents()
    {
        if (NetworkManager.Singleton == null) return;
        NetworkManager.Singleton.OnServerStarted -= HandleServerStarted;
        NetworkManager.Singleton.OnServerStopped -= HandleServerStopped;
    }

    private void HandleServerStarted()
    {
        if (_spawnCoroutine != null) return;
        _spawnCoroutine = StartCoroutine(SpawnRoutine());
    }

    private void HandleServerStopped(bool wasHost)
    {
        if(_spawnCoroutine == null) return;
        StopCoroutine(_spawnCoroutine);
        _spawnCoroutine = null;
    }

    private IEnumerator SpawnRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(_spawnInterval);
        while (true)
        {
            yield return wait;
            Spawn();
        }
    }

    private void Spawn()
    {
        float half = _spawnAreaSize / 2;
        float x = Random.Range(-half, half);
        float z = Random.Range(-half, half);
        Vector3 position = new Vector3(x, 0f, z);
        
        NetworkObject coin = Instantiate(_coinPrefab, position, Quaternion.identity);
        // 대기실 씬이 내려가면 코인도 함께 거둠
        coin.Spawn(true);
    }



    private void OnDrawGizmos()
    {
        Gizmos.color = Color.orange;
        Vector3 center = transform.position + _gizmoOffset;
        Gizmos.DrawWireCube(center, new Vector3(_spawnAreaSize, 0.1f, _spawnAreaSize));
    }
}
