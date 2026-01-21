using UnityEngine;
using UnityEngine.InputSystem; // Thêm namespace mới

public class TestLifecycle : MonoBehaviour
{
    public GameObject prefabToTest;
    private GameObject spawnedObject;

    void Update()
    {
        // Kiểm tra bàn phím (Input System mới)
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        // Phím I - Instantiate
        if (keyboard.iKey.wasPressedThisFrame)
        {
            if (prefabToTest != null)
            {
                spawnedObject = Instantiate(prefabToTest);
                spawnedObject.name = "Spawned_Debugger";
                Debug.Log("<b>[Test]</b> Instantiated object.");
            }
            else
            {
                Debug.LogError("Please assign a prefab to prefabToTest in the Inspector!");
            }
        }

        // Phím D - Destroy
        if (keyboard.dKey.wasPressedThisFrame)
        {
            if (spawnedObject != null)
            {
                Destroy(spawnedObject);
                Debug.Log("<b>[Test]</b> Destroyed object.");
            }
        }

        // Phím T - Toggle Active
        if (keyboard.tKey.wasPressedThisFrame)
        {
            if (spawnedObject != null)
            {
                bool currentState = spawnedObject.activeSelf;
                spawnedObject.SetActive(!currentState);
                Debug.Log($"<b>[Test]</b> Toggled Active State to: {!currentState}");
            }
        }
    }
}
