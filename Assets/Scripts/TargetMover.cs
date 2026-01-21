using UnityEngine;

public class TargetMover : MonoBehaviour
{
    public float speed = 3f;
    public float distance = 5f;
    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // Làm cho Target bay qua bay lại theo hình tròn hoặc sin
        float x = Mathf.Sin(Time.time * speed) * distance;
        float z = Mathf.Cos(Time.time * speed) * distance;
        transform.position = startPos + new Vector3(x, 0, z);
    }
}
