using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class CameraController : MonoBehaviour
{
    [SerializeField] private float moveAmount = 0.3f;

    private Vector3 basePosition;

    private void Start()
    {
        basePosition = transform.position;
    }

    private void LateUpdate()
    {
        Vector2 pointer = GetMouseFromCenter();
        transform.position = basePosition + new Vector3(-pointer.x * moveAmount, -pointer.y * moveAmount, 0f);
        transform.LookAt(Vector3.zero);
    }

    private Vector2 GetMouseFromCenter()
    {
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current == null) return Vector2.zero;
        Vector2 pos = Mouse.current.position.ReadValue();
        float x = (pos.x / Screen.width) * 2f - 1f;
        float y = (pos.y / Screen.height) * 2f - 1f;
        return new Vector2(Mathf.Clamp(x, -1f, 1f), Mathf.Clamp(y, -1f, 1f));
#else
        return Vector2.zero;
#endif
    }
}
