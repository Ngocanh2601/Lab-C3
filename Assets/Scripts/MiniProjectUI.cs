using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class MiniProjectUI : MonoBehaviour
{
    public TextMeshProUGUI healthText;
    public Slider healthSlider;

    private void OnEnable()
    {
        // Đăng ký nhận sự kiện (Lab 5)
        MiniProjectHealth.OnHealthChanged += UpdateUI;
    }

    private void OnDisable()
    {
        // Hủy đăng ký để tránh memory leak
        MiniProjectHealth.OnHealthChanged -= UpdateUI;
    }

    private void UpdateUI(int newHealth)
    {
        if (healthText != null)
        {
            healthText.text = $"Health: {newHealth}";
        }

        if (healthSlider != null)
        {
            healthSlider.value = newHealth;
        }
    }
}
