using Unity.Netcode;
using UnityEngine;
using System.Collections;

public class PlayerHiteEffect : NetworkBehaviour
{
    [SerializeField] private ParticleSystem _particlesystem;

    [Rpc(SendTo.ClientsAndHost)]
    public void PlayEffectRpc()
    {
        // 연결된 파티클은 프리팹 에셋이므로 창마다 복제본을 만들어 재생하고, 끝나면 제거
        ParticleSystem effect = Instantiate(_particlesystem, transform.position + Vector3.up, Quaternion.identity);
        effect.Play();
        Destroy(effect.gameObject, 1f);
        Debug.Log($"PlayerHitEffect : 소유자 {OwnerClientId} 피격 연출 재생");
        // 파티클을 활성화 시키던..
        // 코루틴이나 애니메이션으로 색깔을 바꾸던....
    }
}
