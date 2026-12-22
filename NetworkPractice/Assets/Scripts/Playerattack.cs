using UnityEngine;
using Unity.Netcode;
using UnityEngine.InputSystem;
using Unity.VisualScripting;

public class PlayerAttack : NetworkBehaviour
{
    [SerializeField] private float _fireColldown;
    [SerializeField] private InputActionReference _attackAction;
    [SerializeField] private NetworkObject _projectilePrefab;
    [SerializeField] private Transform _muzzleTransform;
    private float _nextFireTime;

    public override void OnNetworkSpawn()
    {
        InitOwnerAttack();
    }

    public override void OnNetworkDespawn()
    {
        ReleaseOwnerAttack();
    }

    private void InitOwnerAttack()
    {
        if (!IsOwner) return;
        ActivateInputActions();
        BindInputEvents();
    }

    private void ReleaseOwnerAttack()
    {
        if (!IsOwner) return;
        UnbindInputEvents();
        DeactivateInputActions();
    }

    private void ActivateInputActions()
    {
        _attackAction.action.Enable();
    }

    private void DeactivateInputActions()
    {
        _attackAction.action.Disable();
    }

    private void BindInputEvents()
    {
        _attackAction.action.performed += HandleAttack;
    }

    private void UnbindInputEvents()
    {
        _attackAction.action.performed -= HandleAttack;
    }

    // '서버' 만 발사체를 생성 가능
    //      -> 키 입력에 대한 반응이 되, 로직은 서버에서 처리.
    
    private void HandleAttack(InputAction.CallbackContext ctx)
    {
        FireRpc(_muzzleTransform.forward);
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
    private void FireRpc(Vector3 direction)
    {
        // 연사 제한에 걸리면 발사X
        if (!TryUseCooldown()) return;
        SpawnProjectile(direction);
    }

    private void SpawnProjectile(Vector3 direction)
    {
        // NetworkObject projectile = Instantiate(_projectilePrefab, direction, Quaternion.identity);
        // projectile.Spawn();

        NetworkObject projectile = _projectilePrefab.InstantiateAndSpawn(
            NetworkManager,
            NetworkManager.ServerClientId,
            // destroyWithScene: 발사체는 쏜 씬에서만 쓰므로 씬이 바뀌면 함께 거둠
            true,
            false,
            false,
            _muzzleTransform.position,
            Quaternion.LookRotation(direction)
        );
        
        projectile.GetComponent<Projectile>().Init(OwnerClientId);
        // projectile.GetComponent<프로젝타일>().초기화.이동....
    }

    private  bool TryUseCooldown()
    {
        if (Time.time < _nextFireTime) return false;
        _nextFireTime = Time.time + _fireColldown;
        return true;
    }
}
