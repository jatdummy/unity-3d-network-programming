using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Netcode;

public class SceneEventLog : MonoBehaviour
{
    private void Start()
    {
        // NetworkManager.Singleton이 정해진 뒤인 Start에서 구독
        BindNetworkEvents();
    }

    private void OnDestroy()
    {
        UnbindNetworkEvents();
    }

    private void BindNetworkEvents()
    {
        NetworkManager.Singleton.OnClientStarted += HandleClientStarted;
    }

    private void UnbindNetworkEvents()
    {
        // 씬을 닫을 때 NetworkManager가 먼저 파괴될 수 있음
        if (NetworkManager.Singleton == null) return;
        NetworkManager.Singleton.OnClientStarted -= HandleClientStarted;
    }

    // SceneManager는 시작할 때마다 새로 만들어지므로 시작 직후에 구독
    private void HandleClientStarted()
    {
        NetworkManager.Singleton.SceneManager.OnSceneEvent += HandleSceneEvent;
        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += HandleLoadEventCompleted;
    }

    private void HandleSceneEvent(SceneEvent sceneEvent)
    {
        Debug.Log($"SceneEventLog: {sceneEvent.SceneEventType}, {sceneEvent.SceneName}, 클라이언트 {sceneEvent.ClientId}");
    }

    private void HandleLoadEventCompleted(string sceneName, LoadSceneMode loadSceneMode,
        List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        int completed = clientsCompleted.Count;
        int timedOut = clientsTimedOut.Count;
        Debug.Log($"SceneEventLog: {sceneName} 로드 완료, 마친 클라이언트 {completed}명, 시간 초과 {timedOut}명");
    }
}
