using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Unity.Netcode;

public class StartBattleUI : MonoBehaviour
{
    private const string BATTLE_SCENE = "Battle";

    [SerializeField] private Button _startButton;

    private void OnEnable()
    {
        BindButtonEvents();
    }

    private void OnDisable()
    {
        UnbindButtonEvents();
    }

    private void BindButtonEvents()
    {
        _startButton.onClick.AddListener(OnStartButtonClicked);
    }

    private void UnbindButtonEvents()
    {
        _startButton.onClick.RemoveListener(OnStartButtonClicked);
    }

    private void OnStartButtonClicked()
    {
        // 씬을 바꾸는 것은 서버만 할 수 있으므로 클라이언트 창에서는 아무것도 하지 않음
        if (!NetworkManager.Singleton.IsServer)
        {
            Debug.LogWarning("StartBattleUI: 호스트만 시작할 수 있습니다");
            return;
        }

        SceneEventProgressStatus status =
            NetworkManager.Singleton.SceneManager.LoadScene(BATTLE_SCENE, LoadSceneMode.Single);
        // 실패해도 예외가 나지 않으므로 반환값으로 시작 여부를 확인
        if (status != SceneEventProgressStatus.Started)
        {
            Debug.LogWarning($"StartBattleUI: {BATTLE_SCENE} 로드 실패 {status}");
            return;
        }
        Debug.Log($"StartBattleUI: {BATTLE_SCENE} 로드 시작");
    }
}
