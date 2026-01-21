using UnityEngine;
using TMPro;

public class HealthUI : MonoBehaviour
{
    public TextMeshProUGUI healthText;

    private void OnEnable()
    {
        // Đăng ký lắng nghe sự kiện
        PlayerHealth.OnHealthChanged += UpdateHealthText;
    }

    private void OnDisable()
    {
        // Hủy đăng ký khi đối tượng bị ẩn (tránh rò rỉ bộ nhớ)
        PlayerHealth.OnHealthChanged -= UpdateHealthText;
    }

    public void UpdateHealthText(int health)
    {
        if (healthText != null)
        {
            healthText.text = $"Health: {health}";
        }
    }
}
