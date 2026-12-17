using UnityEngine;
using Unity.Netcode;

public class RoleLog : NetworkBehaviour
{
    public override void OnNetworkSpawn()
    {
        LogRole();
        LogOwnership();
    }

    private void LogRole()
    {
        Debug.Log($"RoleLog: {name} IsServer {IsServer}, IsClient {IsClient}, IsHost {IsHost}");
    }

    private void LogOwnership()
    {
        Debug.Log($"RoleLog: {name} 소유자 {OwnerClientId}, IsOwner {IsOwner}, IsLocalPlayer {IsLocalPlayer}");
    }
}
