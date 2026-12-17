using UnityEngine;
using TMPro;
using Unity.Collections;
using Unity.Netcode;

public class PlayerName : NetworkBehaviour
{
    [SerializeField] private TextMeshProUGUI _nameText;

    private NetworkVariable<FixedString32Bytes> _playerName = new NetworkVariable<FixedString32Bytes>();

    public override void OnNetworkSpawn()
    {
        SetDefaultName();
    }

    private void Update()
    {
        ShowName();
    }

    // 이름은 서버가 정하는 값이므로 서버 창에서만 정함
    private void SetDefaultName()
    {
        if (!IsServer) return;
        _playerName.Value = $"Player {OwnerClientId}";
    }

    private void ShowName()
    {
        _nameText.text = _playerName.Value.ToString();
    }
}
