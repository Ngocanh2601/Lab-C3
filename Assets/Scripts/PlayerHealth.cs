using UnityEngine;
using System; // Cần thiết để dùng Action (Sự kiện)
using UnityEngine.InputSystem;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    // Sự kiện phát đi khi máu thay đổi (Action gởi kèm 1 số int đại diện cho máu hiện tại)
    public static event Action<int> OnHealthChanged;

    void Start()
    {
        currentHealth = maxHealth;
        // Thông báo máu lúc bắt đầu
        OnHealthChanged?.Invoke(currentHealth);
    }

    void Update()
    {
        // Nhấn phím H để trừ 10 máu (để test)
        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            TakeDamage(10);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0); // Không cho máu âm

        Debug.Log($"<color=red>[Player]</color> Health: {currentHealth}");

        // PHÁT SỰ KIỆN: "Alo, máu tôi đã thay đổi rồi nè!"
        OnHealthChanged?.Invoke(currentHealth);

        if (currentHealth <= 0)
        {
            Debug.Log("<color=black><b>PLAYER DIED!</b></color>");
        }
    }
}
