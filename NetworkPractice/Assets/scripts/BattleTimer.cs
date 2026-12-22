using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Unity.Netcode;

public class BattleTimer : NetworkBehaviour
{
    private const string BATTLE_SCENE = "Battle";
    private const string WAITING_ROOM_SCENE = "WaitingRoom";

    [SerializeField] private int _roundSeconds = 10;
    [SerializeField] private TextMeshProUGUI _timerText;

    private NetworkVariable<int> _remainingSeconds = new NetworkVariable<int>();

    public override void OnNetworkSpawn()
    {
        BindValueEvents();
        ShowRemainingSeconds(_remainingSeconds.Value);
        InitServerTimer();
    }

    public override void OnNetworkDespawn()
    {
        UnbindValueEvents();
        UnbindSceneEvents();
    }

    // 남은 시간은 서버가 정하는 값이므로 서버 창에서만 정하고 씬 이벤트를 구독
    private void InitServerTimer()
    {
        if (!IsServer) return;
        _remainingSeconds.Value = _roundSeconds;
        BindSceneEvents();
    }

    // 값은 스폰된 동안에만 오므로 스폰과 디스폰에 맞춰 구독과 해제
    private void BindValueEvents()
    {
        _remainingSeconds.OnValueChanged += OnRemainingSecondsChanged;
    }

    private void UnbindValueEvents()
    {
        _remainingSeconds.OnValueChanged -= OnRemainingSecondsChanged;
    }

    private void BindSceneEvents()
    {
        NetworkManager.SceneManager.OnLoadEventCompleted += HandleLoadEventCompleted;
    }

    private void UnbindSceneEvents()
    {
        if (!IsServer) return;
        // Shutdown으로 디스폰될 때는 SceneManager가 먼저 사라질 수 있음
        if (NetworkManager.SceneManager == null) return;
        NetworkManager.SceneManager.OnLoadEventCompleted -= HandleLoadEventCompleted;
    }

    // 모든 클라이언트가 Battle을 다 불러온 뒤에 카운트 시작
    private void HandleLoadEventCompleted(string sceneName, LoadSceneMode loadSceneMode,
        List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        if (sceneName != BATTLE_SCENE) return;
        StartCoroutine(CountDown());
    }

    private IEnumerator CountDown()
    {
        while (_remainingSeconds.Value > 0)
        {
            yield return new WaitForSeconds(1f);
            _remainingSeconds.Value--;
        }
        LoadWaitingRoom();
    }

    private void LoadWaitingRoom()
    {
        SceneEventProgressStatus status =
            NetworkManager.SceneManager.LoadScene(WAITING_ROOM_SCENE, LoadSceneMode.Single);
        Debug.Log($"BattleTimer: 시간 끝, {WAITING_ROOM_SCENE} 로드 {status}");
    }

    private void OnRemainingSecondsChanged(int previous, int current)
    {
        ShowRemainingSeconds(current);
    }

    private void ShowRemainingSeconds(int seconds)
    {
        _timerText.text = $"Time: {seconds}";
    }
}
