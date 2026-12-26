using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlanetGravityCharacterController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform gravityCenter;
    [SerializeField] private Transform cameraTransform;

    [Header("Planet")]
    [SerializeField] private float planetRadius = 10f;
    [SerializeField] private float surfaceOffset = 1.0f;
    [SerializeField] private float surfaceStickForce = 6f;

    [Header("Move")]
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float rotationSpeed = 12f;

    [Header("Gravity / Jump")]
    [SerializeField] private float gravityForce = 30f;
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private float groundStickForce = 2f;

    [Header("Camera")]
    [SerializeField] private float cameraDistance = 6f;
    [SerializeField] private float cameraHeight = 2f;
    [SerializeField] private float cameraSmooth = 10f;

    private CharacterController characterController;
    private Vector3 velocity;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    private void Update()
    {
        if (gravityCenter == null)
            return;

        if (SettingsUI.IsSettingsOpen)
            return;

        UpdateGravityAlignment();
        HandleMovement();
        UpdateCameraFollow();
    }

    private void UpdateGravityAlignment()
    {
        Vector3 fromCenter = transform.position - gravityCenter.position;
        if (fromCenter.sqrMagnitude < 0.0001f)
            return;

        Vector3 surfaceNormal = fromCenter.normalized;
        Vector3 targetUp = surfaceNormal;

        transform.up = Vector3.Slerp(transform.up, targetUp, Time.deltaTime * rotationSpeed);

        if (characterController.isGrounded && velocity.magnitude < 0.1f)
        {
            Vector3 gravityDir = -surfaceNormal;
            velocity = gravityDir * groundStickForce;
        }

        // 球体表面に近づける補正
        float currentDistance = fromCenter.magnitude;
        float targetDistance = planetRadius + surfaceOffset;

        if (currentDistance > 0.001f)
        {
            float deltaToSurface = currentDistance - targetDistance;
            Vector3 correction = -surfaceNormal * deltaToSurface;

            characterController.Move(correction * surfaceStickForce * Time.deltaTime);
        }
    }

    private void HandleMovement()
    {
        if (Keyboard.current == null)
            return;

        float x = 0f;
        float z = 0f;

        if (Keyboard.current.wKey.isPressed) z += 1f;
        if (Keyboard.current.sKey.isPressed) z -= 1f;
        if (Keyboard.current.dKey.isPressed) x += 1f;
        if (Keyboard.current.aKey.isPressed) x -= 1f;

        Vector2 input = new Vector2(x, z);
        if (input.sqrMagnitude > 1f)
            input.Normalize();

        Vector3 fromCenter = transform.position - gravityCenter.position;
        if (fromCenter.sqrMagnitude < 0.0001f)
            return;

        Vector3 surfaceNormal = fromCenter.normalized;
        Vector3 gravityDir = -surfaceNormal;

        Vector3 camForward = cameraTransform != null ? cameraTransform.forward : transform.forward;
        Vector3 camRight = cameraTransform != null ? cameraTransform.right : transform.right;

        // 球体表面に沿うように平面へ射影
        Vector3 forward = Vector3.ProjectOnPlane(camForward, surfaceNormal).normalized;
        Vector3 right = Vector3.ProjectOnPlane(camRight, surfaceNormal).normalized;

        Vector3 moveDir = (forward * input.y) + (right * input.x);

        if (moveDir.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir, surfaceNormal);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * rotationSpeed);
        }

        Vector3 move = moveDir.normalized * moveSpeed;

        // 重力
        velocity += gravityDir * gravityForce * Time.deltaTime;

        // 接地時の押し付け
        if (characterController.isGrounded && velocity.magnitude < 0.1f)
        {
            velocity = gravityDir * groundStickForce;
        }

        // ジャンプ
        if (Keyboard.current.spaceKey.wasPressedThisFrame && characterController.isGrounded)
        {
            velocity = surfaceNormal * jumpForce;
        }

        characterController.Move((move + velocity) * Time.deltaTime);
    }

    private void UpdateCameraFollow()
    {
        if (cameraTransform == null)
            return;

        Vector3 up = transform.up;
        Vector3 back = -transform.forward;
        Vector3 desiredPosition = transform.position + up * cameraHeight + back * cameraDistance;

        cameraTransform.position = Vector3.Lerp(
            cameraTransform.position,
            desiredPosition,
            Time.deltaTime * cameraSmooth
        );

        Quaternion desiredRot = Quaternion.LookRotation(
            transform.position + up * cameraHeight - cameraTransform.position,
            up
        );

        cameraTransform.rotation = Quaternion.Slerp(
            cameraTransform.rotation,
            desiredRot,
            Time.deltaTime * cameraSmooth
        );
    }
}