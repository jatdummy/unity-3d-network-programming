using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;

public class NetworkStartUI : MonoBehaviour
{
    [SerializeField] private Button _hostButton;
    [SerializeField] private Button _clientButton;

    private void OnEnable() => BindButtonEvents();
    private void Start() => BindNetworkEvents();
    private void OnDisable() => UnBindButtonEvents();
    private void OnDestroy() => UnBindNetworkEvents();

    private void BindButtonEvents()
    {
        _hostButton.onClick.AddListener(OnHostButtonClicked);
        _clientButton.onClick.AddListener(OnClientButtonClicked);
    }

    private void UnBindButtonEvents()
    {
        _hostButton.onClick.RemoveListener(OnHostButtonClicked);
        _clientButton.onClick.RemoveListener(OnClientButtonClicked);
    }

    private void OnHostButtonClicked()
    {
        // 호스트 시작
        // 게임 오브젝트 비활성화

        if (!NetworkManager.Singleton.StartHost()) return;
        gameObject.SetActive(false);
    }

    private void OnClientButtonClicked()
    {
        // 클라이언트 시작
        // 게임 오브젝트 비활성화

        if (!NetworkManager.Singleton.StartClient()) return;
        gameObject.SetActive(false);
    }

    private void BindNetworkEvents()
    {
        NetworkManager.Singleton.OnConnectionEvent += HandleConnetionEvent;
    }

    private void UnBindNetworkEvents()
    {
        if (NetworkManager.Singleton == null) return;
        NetworkManager.Singleton.OnConnectionEvent -= HandleConnetionEvent;
    }

    private void HandleConnetionEvent(NetworkManager networkManager, ConnectionEventData eventData)
    {
        Debug.Log($"NetworkStartUI : 접속 - {eventData}, 클라이언트 {eventData.ClientId}");
    }
}
