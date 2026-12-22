using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Unity.Netcode;

public class PlayerHealth : NetworkBehaviour
{
    private const int MAX_HEALTH = 100;

    [SerializeField] private Slider _healthSlider;

    private NetworkVariable<int> _health = new NetworkVariable<int>(MAX_HEALTH);

    // 체력은 서버만 바꾸므로 서버 창에서만 알림
    public event Action OnDied;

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
            TakeDamage(10);
        }
        if (Keyboard.current.jKey.wasPressedThisFrame)
        {
            ResetHealth();
        }
    }

    /// <summary>
    /// 체력을 최대로 채움 (서버에서만 호출)
    /// </summary>
    public void ResetHealth()
    {
        _health.Value = MAX_HEALTH;
    }

    private void TakeDamage(int amount)
    {
        _health.Value -= amount;
        if (_health.Value > 0) return;
        OnDied?.Invoke();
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
