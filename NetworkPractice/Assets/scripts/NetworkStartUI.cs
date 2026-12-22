using System.Threading.Tasks;
using TMPro;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;

using System;
using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;
using Unity.VisualScripting;


public class NetworkStartUI : MonoBehaviour
{
    // 호스트를 뺀 최대 접속 인원
    private const int MAX_CONNECTIONS = 3;
    private const string CONNECTION_TYPE = "dtls";

    [SerializeField] private Button _hostButton;
    [SerializeField] private Button _clientButton;
    [SerializeField] private Button _shutdownButton;
    [SerializeField] private TMP_InputField _joinCodeInput;
    [SerializeField] private TextMeshProUGUI _joinCodeText;

    private UnityTransport _transport;

    private void OnEnable() => BindButtonEvents();
    private void Start()
    {
        CacheComponents();
        BindNetworkEvents();
        InitStartButton();
    }
    private void OnDisable() => UnbindButtonEvents();
    private void OnDestroy() => UnbindNetworkEvents();

    private void BindButtonEvents()
    {
        _hostButton.onClick.AddListener(OnHostButtonClicked);
        _clientButton.onClick.AddListener(OnClientButtonClicked);
        _shutdownButton.onClick.AddListener(OnShutdownButtonClicked);
    }

    private void UnbindButtonEvents()
    {
        _hostButton.onClick.RemoveListener(OnHostButtonClicked);
        _clientButton.onClick.RemoveListener(OnClientButtonClicked);
        _shutdownButton.onClick.RemoveListener(OnShutdownButtonClicked);
    }

    private async void OnHostButtonClicked()
    {
        SetButtonsInteractable(false);

        try
        {
            await SignInAsync();
            string joinCode = await StartHostWithRelayAsync();
            _joinCodeText.text = $"join Code : {joinCode}";
            HideStartButton();
            Debug.Log($"NetworkStartUI : 조인 코드 - [{joinCode}]");
        }
        catch (ServicesInitializationException e)
        {
            Debug.LogError($"NetworkStartUI : 서비스 초기화 실패 - [{e.Message}]");
            SetButtonsInteractable(true);
        }
        catch(RequestFailedException e)
        {
            Debug.LogError($"NetworkStartUI : 호스트 시작 실패 - [{e.Message}]");
            SetButtonsInteractable(true);
        }

    }

    private async void OnClientButtonClicked()
    {
        string joinCode = _joinCodeInput.text.Trim();
        if (string.IsNullOrEmpty(joinCode))
        {
            Debug.LogWarning("참가 코드를 입력해야 함.");
            return;
        }

        SetButtonsInteractable(false);

        try
        {
            await SignInAsync();
            await StartClientWithRelayAsync(joinCode);
            _joinCodeText.text = $"join Code : {joinCode}";
            HideStartButton() ;
        }
        catch (ServicesInitializationException e)
        {
            Debug.LogError($"NetworkStartUI : 서비스 초기화 실패 - [{e.Message}]");
            SetButtonsInteractable(true);
        }
        catch (RelayServiceException e)
        {
            Debug.LogError($"NetworkStartUI : 참가 실패 - [{e.Message}]");
            SetButtonsInteractable(true);
        }
        catch (RequestFailedException e)
        {
            Debug.LogError($"NetworkStartUI : 클라이언트 시작 실패 - [{e.Message}]");
            SetButtonsInteractable(true);
        }

    }

    private void OnShutdownButtonClicked()
    {
        NetworkManager.Singleton.Shutdown();
        _joinCodeText.text = "";
        // 다시 접속할 수 있게 숨겨 둔 버튼을 되돌림
        ShowStartButton();
        Debug.Log("NetworkStartUI : 종료");
    }

    private async Task<string> StartHostWithRelayAsync()
    {
        Allocation allocation = await RelayService.Instance.CreateAllocationAsync(MAX_CONNECTIONS);
        string joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

        
        _transport.SetRelayServerData(AllocationUtils.ToRelayServerData(allocation, CONNECTION_TYPE));
        NetworkManager.Singleton.StartHost();
        return joinCode;
    }

    private async Task StartClientWithRelayAsync(string joinCode)
    {
        JoinAllocation allocation = await RelayService.Instance.JoinAllocationAsync(joinCode);
        _transport.SetRelayServerData(AllocationUtils.ToRelayServerData(allocation, CONNECTION_TYPE));
        NetworkManager.Singleton.StartClient();
    }

    private async Task SignInAsync()
    {
        if (UnityServices.State != ServicesInitializationState.Initialized)
        {
            await UnityServices.InitializeAsync();
        }

        if (!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
            Debug.Log($" NetworkStartUI : 로그인 완료 - [PlayerId : {AuthenticationService.Instance.PlayerId}]"); 

        }

    }

    private void CacheComponents()
    {
        _transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
    }

    // Battle에서 접속한 채 돌아온 대기실에서는 접속 버튼을 숨김
    private void InitStartButton()
    {
        if (!NetworkManager.Singleton.IsListening || NetworkManager.Singleton.ShutdownInProgress) return;
        HideStartButton();
    }

    private void ShowStartButton()
    {
        _hostButton.gameObject.SetActive(true);
        _clientButton.gameObject.SetActive(true);
        SetButtonsInteractable(true);
    }

    private void HideStartButton()
    {
        _hostButton.gameObject.SetActive(false);
        _clientButton.gameObject.SetActive(false);
    }

    private void SetButtonsInteractable(bool interactable)
    {
        _hostButton.interactable = interactable;
        _clientButton.interactable = interactable;
    }

    private void BindNetworkEvents()
    {
        NetworkManager.Singleton.OnConnectionEvent += HandleConnetionEvent;
    }

    private void UnbindNetworkEvents()
    {
        if (NetworkManager.Singleton == null) return;
        NetworkManager.Singleton.OnConnectionEvent -= HandleConnetionEvent;
    }

    private void HandleConnetionEvent(NetworkManager networkManager, ConnectionEventData eventData)
    {
        Debug.Log($"NetworkStartUI : 접속 - {eventData.EventType}, 클라이언트 {eventData.ClientId}");
    }
}















