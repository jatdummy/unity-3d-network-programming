using UnityEngine;
using TMPro;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ResultUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _resultText;
    [SerializeField] private RecordSaver _recordSaver;
    [SerializeField] private Button _confirmButton;
    [SerializeField] private TextMeshProUGUI _confirmText;
    [SerializeField] private string _lobbySceneName;

    private void OnEnable() => BindButtonEvents();
    private void Start() => InitResult();
    private void OnDisable() => BindButtonEvents();
    private void InitResult()
    {
        MatchResult result = ResolveResult();
        ShowResult(result);
        _recordSaver.Save(result);
    }
    private void ShowResult(MatchResult result)
    {
        _resultText.text = $"{result} - My Score : {ResolveMyScore()}";
    }

    private MatchResult ResolveResult()
    {
        int myScore = ResolveMyScore();
        MatchResult result = MatchResult.Win;

        foreach (NetworkObject player in NetworkManager.Singleton.SpawnManager.PlayerObjects)
        {
            if (player.IsOwner) continue;

            int score = player.GetComponent<PlayerStats>().Score;
            if (score > myScore) return MatchResult.Lose;
            if (score == myScore) result = MatchResult.Draw;
        }
        return result;
    }

    private int ResolveMyScore()
    {
        NetworkObject myPlayer = NetworkManager.Singleton.LocalClient.PlayerObject;
        return myPlayer.GetComponent<PlayerStats>().Score;
    }

    private void BindButtonEvents()
    {
        _confirmButton.onClick.AddListener(OnConfirmButtonClicked);
    }

    private void OnConfirmButtonClicked()
    {
        if (NetworkManager.Singleton.IsServer)
        {
            ReturnToRoom();
            return;
        }

        if (!NetworkManager.Singleton.IsListening)
        {
            SceneManager.LoadScene(_lobbySceneName);
            return;
        }

        _confirmText.text = "Wating for host....";
    }

    private void ReturnToRoom()
    {
        SceneEventProgressStatus status =
        NetworkManager.Singleton.SceneManager.LoadScene(_lobbySceneName, LoadSceneMode.Single);
    
        if (status != SceneEventProgressStatus.Started)
        {
            Debug.LogWarning($"ResultUI : 방 복귀 실패 - {status}");
            return;
        }

        DespawnPlayer();
    }

    private void DespawnPlayer()
    {
        foreach (NetworkClient client in NetworkManager.Singleton.ConnectedClientsList)
        {
            if (client.PlayerObject == null) continue;
            client.PlayerObject.Despawn();
        }
    }
}


