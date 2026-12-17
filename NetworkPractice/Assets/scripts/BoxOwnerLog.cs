using UnityEngine;
using Unity.Netcode;

public class BoxOwnerLog : NetworkBehaviour
{
    public override void OnGainedOwnership()
    {
        LogCallback("OnGainedOwnership");
    }

    public override void OnLostOwnership()
    {
        LogCallback("OnLostOwnership");
    }

    protected override void OnOwnershipChanged(ulong previous, ulong current)
    {
        LogOwnerChange(previous, current);
    }

    private void LogCallback(string callbackName)
    {
        Debug.Log($"BoxOwnerLog: {callbackName}");
    }

    private void LogOwnerChange(ulong previous, ulong current)
    {
        Debug.Log($"BoxOwnerLog: 소유자 변경 {previous} -> {current}");
    }
}
