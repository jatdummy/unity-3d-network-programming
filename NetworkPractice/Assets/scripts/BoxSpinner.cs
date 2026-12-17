using UnityEngine;
using Unity.Netcode;

public class BoxSpinner : NetworkBehaviour
{
    [SerializeField] private float _rotateSpeed = 90f;

    private void Update()
    {
        Spin();
    }

    // 서버 권한 오브젝트이므로 서버에서만 돌림
    private void Spin()
    {
        if (!IsServer) return;
        transform.Rotate(0f, _rotateSpeed * Time.deltaTime, 0f);
    }
}
