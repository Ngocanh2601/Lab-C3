using UnityEngine;

public class LifecycleDebugger : MonoBehaviour
{
    [Header("Settings")]
    public bool logUpdateMethods = false;

    private void Awake()
    {
        Debug.Log($"<color=cyan>[Lifecycle]</color> {gameObject.name}: <b>Awake</b> - Called when script instance is loaded.");
    }

    private void OnEnable()
    {
        Debug.Log($"<color=green>[Lifecycle]</color> {gameObject.name}: <b>OnEnable</b> - Called when object becomes enabled and active.");
    }

    private void Start()
    {
        Debug.Log($"<color=white>[Lifecycle]</color> {gameObject.name}: <b>Start</b> - Called before the first frame update.");
    }

    private void Update()
    {
        if (logUpdateMethods)
            Debug.Log($"<color=yellow>[Lifecycle]</color> {gameObject.name}: <b>Update</b> - Called every frame.");
    }

    private void FixedUpdate()
    {
        if (logUpdateMethods)
            Debug.Log($"<color=orange>[Lifecycle]</color> {gameObject.name}: <b>FixedUpdate</b> - Called at fixed time intervals (Physics).");
    }

    private void LateUpdate()
    {
        if (logUpdateMethods)
            Debug.Log($"<color=magenta>[Lifecycle]</color> {gameObject.name}: <b>LateUpdate</b> - Called every frame after all Update methods.");
    }

    private void OnDisable()
    {
        Debug.Log($"<color=red>[Lifecycle]</color> {gameObject.name}: <b>OnDisable</b> - Called when object becomes disabled or inactive.");
    }

    private void OnDestroy()
    {
        Debug.Log($"<color=black>[Lifecycle]</color> {gameObject.name}: <b>OnDestroy</b> - Called before object is destroyed.");
    }
}
