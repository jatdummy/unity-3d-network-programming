using UnityEngine;
using Unity.Netcode;

public class PlayerColor : NetworkBehaviour
{
    [SerializeField] private Color _ownerColor = Color.yellow;

    private Renderer _renderer;

    private void Awake()
    {
        CacheComponents();
    }

    // 스폰된 뒤 소유자가 정해진 시점에 칠함
    public override void OnNetworkSpawn()
    {
        PaintOwnerColor();
    }

    // Player 루트에는 Renderer가 없고 자식 Body에 있으므로 자식에서 찾음
    private void CacheComponents()
    {
        _renderer = GetComponentInChildren<Renderer>();
    }

    private void PaintOwnerColor()
    {
        if (!IsOwner) return;
        _renderer.material.color = _ownerColor;
    }
}
