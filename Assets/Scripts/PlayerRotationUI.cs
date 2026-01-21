using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class PlayerRotationUI : MonoBehaviour
{
    public TextMeshProUGUI angleText;
    public Transform arrow;

    void Update()
    {
        if (Mouse.current == null || Camera.main == null) return;

        // 1. Lấy vị trí chuột
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePosition);
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);
        float rayDistance;

        if (groundPlane.Raycast(ray, out rayDistance))
        {
            Vector3 targetPoint = ray.GetPoint(rayDistance);
            Vector3 direction = targetPoint - transform.position;
            direction.y = 0;

            if (direction.magnitude > 0.1f)
            {
                // 2. Tính Signed Angle
                float angle = Vector3.SignedAngle(Vector3.forward, direction, Vector3.up);

                // 3. Xoay (Chỉ chạy nếu đã kéo Arrow vào)
                if (arrow != null)
                {
                    arrow.rotation = Quaternion.Euler(0, angle, 0);
                }

                // 4. Hiển thị UI (Chỉ chạy nếu đã kéo Text vào)
                if (angleText != null)
                {
                    angleText.text = $"Current Angle: {angle:F2}°";
                }
            }
        }
    }
}
