using UnityEngine;
using Unity.Netcode;
using System.Collections;

public class Projectile : NetworkBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private float _lifetime;
    [SerializeField] private int _damage;

    private ulong _shooterClientId;

    private void OnTriggerEnter(Collider other)
    {
        TryHit(other);
    }
    public override void OnNetworkSpawn()
    {
        StartLifetime();
    }

    public void Update()
    {
        MoveForward();
    }

    public void Init(ulong shooterId)
    {
        _shooterClientId = shooterId;
    }

    private void TryHit(Collider other)
    {
        if (!IsServer || !IsSpawned) return;
        if (other.isTrigger) return;

        if(other.TryGetComponent(out PlayerStats stats))
        {
            if (stats.OwnerClientId == _shooterClientId) return;

            stats.TakeDamage(_damage);
            Debug.Log($"{_shooterClientId} 공격 -> {stats.OwnerClientId}");
            // 효과 출력.
            // 맞은 플레이어의 알림 RPC를 불러 모든 창에서 피격 연출을 재생
            if (other.TryGetComponent(out PlayerHiteEffect hitEffect)) hitEffect.PlayEffectRpc();
        }

        NetworkObject.Despawn();
    }

    private void MoveForward()
    {
        if (!IsServer) return;
        transform.position += transform.forward * _speed * Time.deltaTime;
    }
    private void StartLifetime()
    {
        if (!IsServer) return;
        // 코루틴으로 일정 시간 후 파괴.
        StartCoroutine(DespawnAfterLifetime());
    }

    private IEnumerator DespawnAfterLifetime()
    {
        yield return new WaitForSeconds(_lifetime);
        if (!IsSpawned) yield break;
        NetworkObject.Despawn();
    }

}
