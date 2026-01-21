using UnityEngine;

public class DamageZone : MonoBehaviour
{
    [Header("Damage Settings")]
    public int damageAmount = 5;
    public float damageInterval = 0.5f; // Thời gian giãn cách giữa các lần trừ máu

    private float nextDamageTime;

    private void OnTriggerStay(Collider other)
    {
        // Kiểm tra xem đối tượng va chạm có script MiniProjectHealth không
        MiniProjectHealth health = other.GetComponent<MiniProjectHealth>();

        if (health != null)
        {
            // Trừ máu theo thời gian (Damage over time)
            if (Time.time >= nextDamageTime)
            {
                health.TakeDamage(damageAmount);
                nextDamageTime = Time.time + damageInterval;
            }
        }
    }
}
