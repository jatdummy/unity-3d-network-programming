using Unity.Netcode;
using UnityEngine;
using System.Collections;

public class PlayerHiteEffect : NetworkBehaviour
{
    [SerializeField] private ParticleSystem _particlesystem;

    [Rpc(SendTo.ClientsAndHost)]
    public void PlayEffectRpc()
    {
        _particlesystem.Play();
        // 파티클을 활성화 시키던..
        // 코루틴이나 애니메이션으로 색깔을 바꾸던....
    }
}
