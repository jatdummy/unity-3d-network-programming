using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

public class BoxSpawner : MonoBehaviour
{
    [SerializeField] private NetworkObject _boxPrefab;
    [SerializeField] private Vector3 _spawnPosition = new Vector3(2f, 0.5f, 0f);
    [SerializeField] private ulong _targetClientId = 1;

    private NetworkObject _lastBox;

    private void Update()
    {
        ReadSpawnKey();
        ReadOwnershipKeys();
    }

    private void ReadSpawnKey()
    {
        if (Keyboard.current.bKey.wasPressedThisFrame)
        {
            SpawnBox();
        }
    }

    private void SpawnBox()
    {
        // 스폰은 서버만 할 수 있으므로 클라이언트 창에서는 아무것도 하지 않음
        if (!NetworkManager.Singleton.IsServer) return;
        NetworkObject box = Instantiate(_boxPrefab, _spawnPosition, Quaternion.identity);
        box.Spawn();
        _lastBox = box;
        Debug.Log($"BoxSpawner: {box.name} 스폰, NetworkObjectId {box.NetworkObjectId}");
    }

    private void ReadOwnershipKeys()
    {
        if (Keyboard.current.oKey.wasPressedThisFrame)
        {
            GiveOwnership();
        }

        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            TakeBackOwnership();
        }
    }

    private void GiveOwnership()
    {
        // 소유자를 바꾸는 것도 서버만 할 수 있음
        if (!NetworkManager.Singleton.IsServer) return;
        if (_lastBox == null) return;
        _lastBox.ChangeOwnership(_targetClientId);
        Debug.Log($"BoxSpawner: 소유자 {_lastBox.OwnerClientId}");
    }

    private void TakeBackOwnership()
    {
        if (!NetworkManager.Singleton.IsServer) return;
        if (_lastBox == null) return;
        _lastBox.RemoveOwnership();
        Debug.Log($"BoxSpawner: 소유자 {_lastBox.OwnerClientId}");
    }
}
