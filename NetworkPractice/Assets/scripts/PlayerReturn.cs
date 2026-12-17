using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Components;

public class PlayerReturn : NetworkBehaviour
{
    [SerializeField] private Vector3 _startPosition = new Vector3(0f, 1f, 0f);
    [SerializeField] private float _returnDistance = 8f;

    private NetworkTransform _networkTransform;

    private void Awake()
    {
        CacheComponents();
    }

    private void Update()
    {
        CheckDistance();
    }

    private void CacheComponents()
    {
        _networkTransform = GetComponent<NetworkTransform>();
    }

    private void CheckDistance()
    {
        if (!IsOwner) return;
        if (Vector3.Distance(transform.position, _startPosition) > _returnDistance)
        {
            ReturnToStart();
        }
    }

    // 다른 창에서도 보간 없이 바로 시작 위치에 놓임
    private void ReturnToStart()
    {
        _networkTransform.Teleport(_startPosition, transform.rotation, transform.localScale);
        Debug.Log($"PlayerReturn: {name} 시작 위치로 이동");
    }
}
