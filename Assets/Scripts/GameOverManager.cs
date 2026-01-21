using UnityEngine;

public class GameOverManager : MonoBehaviour
{
    private void OnEnable()
    {
        PlayerHealth.OnHealthChanged += CheckGameOver;
    }

    private void OnDisable()
    {
        PlayerHealth.OnHealthChanged -= CheckGameOver;
    }

    private void CheckGameOver(int health)
    {
        if (health <= 0)
        {
            Debug.LogError("GAME OVER! (Hết máu rồi bạn ơi)");
            // Bạn có thể kích hoạt một tấm Screen Game Over ở đây
        }
    }
}
