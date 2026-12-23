using UnityEngine;
using TMPro;
using Unity.Netcode;

public class ResultUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _resultText;

    private void Start() => ShowMySocre();
    
    private void ShowMySocre()
    {
        NetworkObject player = NetworkManager.Singleton.LocalClient.PlayerObject;
        PlayerStats stats = player.GetComponent<PlayerStats>();
        _resultText.text = $"My Score : {stats.Score}";
    }
}
