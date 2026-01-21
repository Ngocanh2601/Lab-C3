using UnityEngine;
using System;
using UnityEngine.Events;

public class MiniProjectHealth : MonoBehaviour
{
    [Header("Stats")]
    public int maxHealth = 100;
    public int currentHealth;

    // C# Event (Lab 5) - Không dùng [Header] được cho event static
    public static event Action<int> OnHealthChanged;

    [Header("Events (UnityEvent - Lab 6)")]
    public UnityEvent<int> onHealthUpdated;
    public UnityEvent onDeath;

    private void Awake()
    {
        currentHealth = maxHealth;
        Debug.Log($"<color=cyan>[MiniProject]</color> {gameObject.name} Initialized.");
    }

    private void Start()
    {
        // Thông báo máu lúc bắt đầu qua cả 2 hệ thống
        OnHealthChanged?.Invoke(currentHealth);
        onHealthUpdated?.Invoke(currentHealth);
    }

    [Header("Testing")]
    public bool enableHKeyTest = true;

    private void Update()
    {
        // Nhấn H để tự trừ máu (Chỉ dùng để test nhanh)
        if (enableHKeyTest && UnityEngine.InputSystem.Keyboard.current != null && 
            UnityEngine.InputSystem.Keyboard.current.hKey.wasPressedThisFrame)
        {
            TakeDamage(10);
        }
    }

    public void TakeDamage(int amount)
    {
        if (currentHealth <= 0) return;

        currentHealth -= amount;
        currentHealth = Mathf.Max(currentHealth, 0);

        Debug.Log($"<color=red>[Damage]</color> {gameObject.name} took {amount} damage. Health: {currentHealth}");

        // Kéo các Observers
        OnHealthChanged?.Invoke(currentHealth);
        onHealthUpdated?.Invoke(currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("<color=black><b>[GAME OVER]</b></color> Target has been destroyed!");
        onDeath?.Invoke();
        // Hiệu ứng có thể thêm ở đây hoặc qua UnityEvent
    }
}
