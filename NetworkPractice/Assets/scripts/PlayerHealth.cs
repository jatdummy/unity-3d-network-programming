using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Unity.Netcode;

public class PlayerHealth : NetworkBehaviour
{
    private const int MAX_HEALTH = 100;

    [SerializeField] private Slider _healthSlider;

    private NetworkVariable<int> _health = new NetworkVariable<int>(MAX_HEALTH);

    // 구독과 함께 지금 값으로 한 번 그림
    public override void OnNetworkSpawn()
    {
        BindHealthEvents();
        ShowHealth(_health.Value);
    }

    private void Update()
    {
        ChangeHealthOnKey();
    }

    public override void OnNetworkDespawn()
    {
        UnbindHealthEvents();
    }

    // 체력은 서버가 정하는 값이므로 서버 창에서만 바꿈
    private void ChangeHealthOnKey()
    {
        if (!IsServer) return;
        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            _health.Value -= 10;
        }
        if (Keyboard.current.jKey.wasPressedThisFrame)
        {
            _health.Value = MAX_HEALTH;
        }
    }

    // 값은 스폰된 동안에만 오므로 스폰과 디스폰에 맞춰 구독과 해제
    private void BindHealthEvents()
    {
        _health.OnValueChanged += OnHealthChanged;
    }

    private void UnbindHealthEvents()
    {
        _health.OnValueChanged -= OnHealthChanged;
    }

    private void OnHealthChanged(int previous, int current)
    {
        ShowHealth(current);
        LogHealthChange(previous, current);
    }

    private void ShowHealth(int health)
    {
        _healthSlider.value = health;
    }

    private void LogHealthChange(int previous, int current)
    {
        if (current < previous)
        {
            Debug.Log($"PlayerHealth: {name} 소유자 {OwnerClientId}, 피해 {previous} -> {current}");
        }
        else
        {
            Debug.Log($"PlayerHealth: {name} 소유자 {OwnerClientId}, 회복 {previous} -> {current}");
        }
    }
}
