using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(LifecycleDebugger))]
public class MiniProjectMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    
    private Vector3 movementVector;
    private Vector3 lastDirection = Vector3.forward;

    void Update()
    {
        // 1. Lấy input (Sử dụng hệ thống cũ hoặc mới tùy máy, ở đây dùng New Input System cho hiện đại)
        float moveX = 0f;
        float moveZ = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) moveZ = 1f;
            if (Keyboard.current.sKey.isPressed) moveZ = -1f;
            if (Keyboard.current.aKey.isPressed) moveX = -1f;
            if (Keyboard.current.dKey.isPressed) moveX = 1f;
        }

        // 2. Vector Di Chuyển
        movementVector = new Vector3(moveX, 0, moveZ);

        // 3. CHUẨN HÓA (Lab 2)
        // Magnitude > 1 khi đi chéo (W + D chẳng hạn)
        if (movementVector.magnitude > 1f)
        {
            movementVector.Normalize();
        }

        // 4. Di chuyển sử dụng Translate (Lab 2)
        transform.Translate(movementVector * moveSpeed * Time.deltaTime, Space.World);

        // Lưu lại hướng để vẽ Gizmos
        if (movementVector != Vector3.zero)
        {
            lastDirection = movementVector;
        }
    }

    // 5. GIZMOS (Lab 2)
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(transform.position, lastDirection * 1.5f);
        Gizmos.DrawWireSphere(transform.position + lastDirection * 1.5f, 0.2f);
    }
}
