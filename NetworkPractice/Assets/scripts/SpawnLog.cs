using UnityEngine;
using Unity.Netcode;

public class SpawnLog : NetworkBehaviour
{
    private void Awake()
    {
        LogStep("Awake");
    }

    public override void OnNetworkSpawn()
    {
        LogStep("OnNetworkSpawn");
    }

    private void Start()
    {
        LogStep("Start");
    }

    public override void OnNetworkDespawn()
    {
        LogStep("OnNetworkDespawn");
    }

    public override void OnDestroy()
    {
        LogStep("OnDestroy");
        base.OnDestroy();
    }

    private void LogStep(string step)
    {
        Debug.Log($"SpawnLog: {name} {step}");
    }
}
