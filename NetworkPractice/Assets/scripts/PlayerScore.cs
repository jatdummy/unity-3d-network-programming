using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using Unity.Netcode;

public class PlayerScore : NetworkBehaviour
{
    [SerializeField] private TextMeshProUGUI _scoreText;

    private NetworkVariable<int> _score = new NetworkVariable<int>();

    private void Update()
    {
        AddScoreOnKey();
        ShowScore();
    }

    // 점수는 서버가 정하는 값이므로 서버 창에서만 올림
    private void AddScoreOnKey()
    {
        if (!IsServer) return;
        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            _score.Value += 1;
        }
    }

    private void ShowScore()
    {
        _scoreText.text = $"Score {_score.Value}";
    }
}
