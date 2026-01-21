using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    
    private Vector3 movementVector;
    private Vector3 lastDirection;

    void Update()
    {
        // 1. Lấy input từ bàn phím (New Input System)
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        float moveX = 0f;
        float moveZ = 0f;

        if (keyboard.wKey.isPressed) moveZ = 1f;
        if (keyboard.sKey.isPressed) moveZ = -1f;
        if (keyboard.aKey.isPressed) moveX = -1f;
        if (keyboard.dKey.isPressed) moveX = 1f;

        // 2. Tạo Vector di chuyển
        movementVector = new Vector3(moveX, 0, moveZ);

        // 3. CHUẨN HÓA VECTOR (Normalize) - Rất quan trọng cho Lab 2
        // Nếu không chuẩn hóa, đi chéo sẽ có độ dài là sqrt(1^2 + 1^2) = 1.41 (nhanh hơn 41%)
        if (movementVector.magnitude > 1)
        {
            movementVector.Normalize();
        }

        // 4. Di chuyển nhân vật
        transform.Translate(movementVector * moveSpeed * Time.deltaTime);

        // Lưu lại hướng cuối để vẽ Gizmos
        if (movementVector != Vector3.zero)
        {
            lastDirection = movementVector;
        }
    }

    // 5. Vẽ Gizmos để hiển thị hướng di chuyển trong cửa sổ Scene
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        // Vẽ một đường thẳng từ vị trí nhân vật theo hướng di chuyển
        Gizmos.DrawRay(transform.position, lastDirection * 2f);
        
        // Vẽ một khối cầu nhỏ tại đầu vector
        Gizmos.DrawSphere(transform.position + lastDirection * 2f, 0.2f);
    }
}
