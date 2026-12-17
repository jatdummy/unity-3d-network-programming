using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

public class PlayerMover : NetworkBehaviour
{
    [SerializeField] private InputActionReference _moveActionReference;
    [SerializeField] private float _moveSpeed = 5f;

    public override void OnNetworkSpawn()
    {
        EnableOwnerInput();
    }

    private void Update()
    {
        Move();
    }

    private void EnableOwnerInput()
    {
        if (!IsOwner) return;
        _moveActionReference.action.Enable();
    }

    // 창마다 플레이어가 둘이므로 내가 소유한 플레이어만 움직임
    private void Move()
    {
        if (!IsOwner) return;
        Vector2 input = _moveActionReference.action.ReadValue<Vector2>();
        Vector3 direction = new Vector3(input.x, 0f, input.y);
        transform.position += direction * _moveSpeed * Time.deltaTime;
    }
}
