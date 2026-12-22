using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Unity.Netcode;

public class LeaveBattleUI : MonoBehaviour
{
    private const string WAITING_ROOM_SCENE = "WaitingRoom";

    [SerializeField] private Button _leaveButton;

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
        _leaveButton.onClick.AddListener(OnLeaveButtonClicked);
    }

    private void UnbindButtonEvents()
    {
        _leaveButton.onClick.RemoveListener(OnLeaveButtonClicked);
    }

    private void OnLeaveButtonClicked()
    {
        NetworkManager.Singleton.Shutdown();
        // 네트워크를 끄는 중이므로 네트워크 씬 전환을 쓰지 않고 이 창만 바꿈
        SceneManager.LoadScene(WAITING_ROOM_SCENE);
    }
}
