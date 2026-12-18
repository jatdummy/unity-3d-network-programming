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
        coin.Spawn();
    }



    private void OnDrawGizmos()
    {
        Gizmos.color = Color.orange;
        Vector3 center = transform.position + _gizmoOffset;
        Gizmos.DrawWireCube(center, new Vector3(_spawnAreaSize, 0.1f, _spawnAreaSize));
    }
}
