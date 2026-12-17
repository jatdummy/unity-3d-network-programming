using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

public class BoxRemover : MonoBehaviour
{
    private NetworkObject _networkObject;

    private void Awake()
    {
        CacheComponents();
    }

    private void Update()
    {
        ReadRemoveKey();
    }

    private void CacheComponents()
    {
        _networkObject = GetComponent<NetworkObject>();
    }

    private void ReadRemoveKey()
    {
        if (Keyboard.current.xKey.wasPressedThisFrame)
        {
            RemoveBox();
        }
    }

    private void RemoveBox()
    {
        // 디스폰도 서버만 할 수 있음
        if (!NetworkManager.Singleton.IsServer) return;
        _networkObject.Despawn();
    }
}
