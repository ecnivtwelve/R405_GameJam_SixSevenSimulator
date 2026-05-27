using UnityEngine;
using UnityEngine.InputSystem;

public class SphereController : MonoBehaviour
{
    public float speed = 35f;
    public float punchForce = 1f;
    public float inactiveScale = 1.5f;
    public float activeScale = 2.5f;
    public float scaleTransitionSpeed = 10f;
    public Material inactiveMaterial;
    public Material activeMaterial;
    public bool isActive = false;

    Camera mainCamera;
    Rigidbody rb;
    Vector3 targetPosition;
    Collider[] colliders;
    MeshRenderer[] meshRenderers;
    float targetScale;

    void Start()
    {
        mainCamera = Camera.main;
        rb = GetComponent<Rigidbody>();
        colliders = GetComponentsInChildren<Collider>(true);
        meshRenderers = GetComponentsInChildren<MeshRenderer>(true);
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
        SetActiveState(false);
    }

    void Update()
    {
        bool spacePressed = Keyboard.current != null && Keyboard.current.spaceKey.isPressed;
        bool leftClickPressed = Mouse.current != null && Mouse.current.leftButton.isPressed;
        bool shouldBeActive = spacePressed || leftClickPressed;
        if (isActive != shouldBeActive)
        {
            SetActiveState(shouldBeActive);
        }

        float scale = Mathf.Lerp(transform.localScale.x, targetScale, scaleTransitionSpeed * Time.deltaTime);
        transform.localScale = new Vector3(scale, scale, scale);

        if (Mouse.current == null || mainCamera == null) return;

        Vector2 mouse = Mouse.current.position.ReadValue();
        float z = Mathf.Abs(rb.position.z - mainCamera.transform.position.z);
        Vector3 world = mainCamera.ScreenToWorldPoint(new Vector3(mouse.x, mouse.y, z));

        targetPosition = new Vector3(world.x, world.y, rb.position.z);

    }

    void FixedUpdate()
    {
        Vector3 next = Vector3.MoveTowards(rb.position, targetPosition, speed * Time.fixedDeltaTime);
        rb.MovePosition(next);
    }

    void OnCollisionEnter(Collision collision)
    {
        Rigidbody other = collision.rigidbody;
        if (other == null || other.isKinematic) return;

        Vector3 direction = (collision.GetContact(0).point - rb.position).normalized;
        other.AddForce(direction * punchForce, ForceMode.Impulse);
    }

    void SetActiveState(bool active)
    {
        isActive = active;
        targetScale = active ? activeScale : inactiveScale;
        if (transform.localScale == Vector3.zero)
        {
            transform.localScale = new Vector3(targetScale, targetScale, targetScale);
        }

        Material stateMaterial = active ? activeMaterial : inactiveMaterial;
        if (stateMaterial != null)
        {
            for (int i = 0; i < meshRenderers.Length; i++)
            {
                meshRenderers[i].material = stateMaterial;
            }
        }

        for (int i = 0; i < colliders.Length; i++)
        {
            colliders[i].enabled = active;
        }
    }
}
