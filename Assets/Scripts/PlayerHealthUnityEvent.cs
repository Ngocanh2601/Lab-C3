using UnityEngine;
using UnityEngine.Events; // Cần thiết để dùng UnityEvent
using UnityEngine.InputSystem;

public class PlayerHealthUnityEvent : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    // Khai báo UnityEvent có gởi kèm 1 số int
    [Header("Events")]
    public UnityEvent<int> onHealthChanged;

    void Start()
    {
        currentHealth = maxHealth;
        // Kích hoạt sự kiện lúc bắt đầu
        onHealthChanged.Invoke(currentHealth);
    }

    void Update()
    {
        // Nhấn phím H để trừ máu
        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            TakeDamage(10);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        // KÍCH HOẠT SỰ KIỆN TRÊN INSPECTOR
        onHealthChanged.Invoke(currentHealth);
    }
}
