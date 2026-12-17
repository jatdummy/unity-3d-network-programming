using UnityEngine;
using Unity.Netcode;

public class PositionChangeLog : NetworkBehaviour
{
    private Vector3 _lastPosition;
    private int _frameCount;
    private int _changedCount;
    private float _elapsed;

    private void Update()
    {
        CountFrame();
        LogEverySecond();
    }

    // 다른 창이 움직이는 캡슐에서 위치가 바뀐 프레임 수를 셈
    private void CountFrame()
    {
        if (IsOwner) return;
        _frameCount++;
        if (transform.position != _lastPosition)
        {
            _changedCount++;
        }
        _lastPosition = transform.position;
    }

    private void LogEverySecond()
    {
        if (IsOwner) return;
        _elapsed += Time.deltaTime;
        if (_elapsed < 1f) return;
        if (_changedCount > 0)
        {
            Debug.Log($"PositionChangeLog: {name} 소유자 {OwnerClientId}, 프레임 {_frameCount}, 위치가 바뀐 프레임 {_changedCount}");
        }
        _frameCount = 0;
        _changedCount = 0;
        _elapsed = 0f;
    }
}
