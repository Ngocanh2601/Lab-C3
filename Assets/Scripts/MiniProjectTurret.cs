using UnityEngine;
using TMPro;

public class MiniProjectTurret : MonoBehaviour
{
    [Header("Tracking")]
    public Transform target;
    public float rotationSpeed = 5f;
    public bool useSlerp = true;

    [Header("Angle Display (Lab 4)")]
    public TextMeshProUGUI angleLabel;
    public float currentSignedAngle;

    void Update()
    {
        if (target == null) return;

        // 1. ROTATION (Lab 3)
        Vector3 direction = target.position - transform.position;
        direction.y = 0; // Giữ turret xoay ngang trên mặt đất

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            
            if (useSlerp)
            {
                // Xoay mượt (Smooth)
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
            else
            {
                // Xoay trực tiếp (Direct)
                transform.LookAt(target.position);
                // Fix lại y vì transform.LookAt có thể làm turret ngửa lên if y khác nhau
                Vector3 euler = transform.rotation.eulerAngles;
                transform.rotation = Quaternion.Euler(0, euler.y, 0);
            }

            // 2. SIGNED ANGLE (Lab 4)
            // Tính góc giữa hướng Forward của Turret và hướng tới Target
            currentSignedAngle = Vector3.SignedAngle(Vector3.forward, direction, Vector3.up);

            if (angleLabel != null)
            {
                angleLabel.text = $"Turret Angle: {currentSignedAngle:F1}°";
            }
        }
    }

    private void OnDrawGizmos()
    {
        if (target != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, target.position);
        }
    }
}
