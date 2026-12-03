using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] float speed = 6f;
    [SerializeField] float gravity = -20f;
    [SerializeField] Transform cameraTransform;

    CharacterController controller;
    float verticalSpeed;

    void Awake()
    {
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        controller = GetComponent<CharacterController>();
        if (controller == null)
            controller = gameObject.AddComponent<CharacterController>();

        SetupControllerSize();

        controller.stepOffset = 0.4f;
        controller.slopeLimit = 45f;
        controller.minMoveDistance = 0f;
    }

    void SetupControllerSize()
    {
        var capsule = GetComponent<CapsuleCollider>();
        if (capsule != null)
        {
            controller.height = capsule.height;
            controller.radius = capsule.radius;
            controller.center = capsule.center;
            capsule.enabled = false;
            return;
        }

        // Cubo padrão (altura 1).
        controller.height = 1f;
        controller.radius = 0.45f;
        controller.center = new Vector3(0f, 0.5f, 0f);

        var boxes = GetComponents<BoxCollider>();
        for (int i = 0; i < boxes.Length; i++)
            boxes[i].enabled = false;
    }

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        Vector3 input = new Vector3(x, 0f, z);

        Vector3 move = Vector3.zero;
        if (input.sqrMagnitude > 0.0001f)
        {
            Vector3 dir = CameraRelative(input.normalized);
            if (dir.sqrMagnitude > 0.0001f)
            {
                move = dir * speed;
                transform.forward = dir;
            }
        }

        if (controller.isGrounded && verticalSpeed < 0f)
            verticalSpeed = -2f;

        verticalSpeed += gravity * Time.deltaTime;
        move.y = verticalSpeed;

        controller.Move(move * Time.deltaTime);
    }

    Vector3 CameraRelative(Vector3 input)
    {
        if (cameraTransform == null)
            return input;

        Vector3 forward = cameraTransform.forward;
        forward.y = 0f;
        Vector3 right = cameraTransform.right;
        right.y = 0f;

        if (forward.sqrMagnitude < 0.0001f || right.sqrMagnitude < 0.0001f)
            return input;

        forward.Normalize();
        right.Normalize();
        return (right * input.x + forward * input.z).normalized;
    }
}
