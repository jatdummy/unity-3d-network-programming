using Unity.Netcode;
using UnityEngine;

public class PlayerHitEffect : NetworkBehaviour
{
    [Rpc(SendTo.ClientsAndHost)]
    public void PlayEffectRpc()
    {
        Debug.Log($"{OwnerClientId}-{gameObject.name} : 피격, 효과 출력");
    }
}
