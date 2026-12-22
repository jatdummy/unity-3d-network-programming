using UnityEngine;
using Unity.Netcode;

public class SpawnApproval : MonoBehaviour
{
    [SerializeField] private Transform[] _spawnPoints;

    private void Start()
    {
        // 호스트 자신의 승인도 이 메서드를 거치도록 Host를 누르기 전에 대입
        SetApprovalCallback();
    }

    private void OnDestroy()
    {
        ClearApprovalCallback();
    }

    private void SetApprovalCallback()
    {
        NetworkManager.Singleton.ConnectionApprovalCallback = ApproveConnection;
    }

    private void ClearApprovalCallback()
    {
        // 씬을 닫을 때 NetworkManager가 먼저 파괴될 수 있음
        if (NetworkManager.Singleton == null) return;
        NetworkManager.Singleton.ConnectionApprovalCallback = null;
    }

    private void ApproveConnection(NetworkManager.ConnectionApprovalRequest request,
        NetworkManager.ConnectionApprovalResponse response)
    {
        // 지금 접속해 있는 클라이언트 수를 다음 스폰 지점 번호로 씀
        int index = NetworkManager.Singleton.ConnectedClientsIds.Count;
        if (index >= _spawnPoints.Length)
        {
            response.Approved = false;
            response.Reason = "빈자리가 없습니다";
            Debug.Log($"SpawnApproval: 클라이언트 {request.ClientNetworkId} 거절");
            return;
        }

        Transform point = _spawnPoints[index];
        response.Approved = true;
        response.CreatePlayerObject = true;
        response.Position = point.position;
        response.Rotation = point.rotation;
        Debug.Log($"SpawnApproval: 클라이언트 {request.ClientNetworkId} 승인, 스폰 지점 {index}");
    }
}
