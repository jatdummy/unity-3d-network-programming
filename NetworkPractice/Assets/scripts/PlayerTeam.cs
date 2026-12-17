using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

public class PlayerTeam : NetworkBehaviour
{
    private NetworkVariable<Team> _team = new NetworkVariable<Team>(
        Team.Red, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

    private Renderer _renderer;

    private void Awake()
    {
        CacheComponents();
    }

    private void Update()
    {
        ChangeTeamOnKey();
        PaintTeamColor();
    }

    // Player 루트에는 Renderer가 없고 자식 Body에 있으므로 자식에서 찾음
    private void CacheComponents()
    {
        _renderer = GetComponentInChildren<Renderer>();
    }

    // 쓰기 권한이 소유자에게 있으므로 소유자 창에서만 바꿈
    private void ChangeTeamOnKey()
    {
        if (!IsOwner) return;
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            if (_team.Value == Team.Red)
            {
                _team.Value = Team.Blue;
            }
            else
            {
                _team.Value = Team.Red;
            }
        }
    }

    private void PaintTeamColor()
    {
        if (_team.Value == Team.Red)
        {
            _renderer.material.color = Color.red;
        }
        else
        {
            _renderer.material.color = Color.blue;
        }
    }
}
