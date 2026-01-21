using UnityEngine;

public class TurretRotation : MonoBehaviour
{
    public Transform target;
    
    [Header("Settings")]
    public bool useSmoothRotation = false;
    public float rotationSpeed = 5f;

    void Update()
    {
        if (target == null) return;

        if (useSmoothRotation)
        {
            // CHẾ ĐỘ 1: XOAY MƯỢT (Smooth Rotation)
            // Tính toán hướng cần nhìn
            Vector3 direction = target.position - transform.position;
            // Tạo Quaternion quay về hướng đó
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            
            // Xoay từ hướng hiện tại sang hướng mục tiêu một cách từ từ
            // Slerp: Xoay theo tỉ lệ % (tạo cảm giác nhanh lúc đầu chậm lúc sau)
            // RotateTowards: Xoay với tốc độ góc bằng định (tạo cảm giác đều)
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * 100f * Time.deltaTime);
            
            Debug.Log($"<color=cyan>[Mode]</color> Smooth Rotation Active");
        }
        else
        {
            // CHẾ ĐỘ 2: XOAY TRỰC TIẾP (Direct Rotation)
            // Nhìn thẳng vào mục tiêu ngay lập tức trong 1 khung hình
            transform.LookAt(target);
            
            Debug.Log($"<color=yellow>[Mode]</color> Direct Rotation (LookAt)");
        }
    }
}
