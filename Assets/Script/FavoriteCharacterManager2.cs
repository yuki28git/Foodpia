using UnityEngine;
using UnityEngine.InputSystem;

public class FavoriteCharacterManager2 : MonoBehaviour
{
    [Header("Spawn")]
    [SerializeField] private Transform spawnRoot;
    [SerializeField] private float modelYOffset = 0f;

    [Header("Move")]
    [SerializeField] private float moveSpeed = 4f;

    [Header("Jump / Gravity")]
    [SerializeField] private float jumpHeight = 1.2f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float groundedStickForce = -2f;

    [Header("Mouse Look")]
    [SerializeField] private float mouseSensitivityX = 180f;
    [SerializeField] private float mouseSensitivityY = 120f;
    [SerializeField] private float minPitch = -10f;
    [SerializeField] private float maxPitch = 65f;
    [SerializeField] private float lookSmoothTime = 0.06f;

    [Header("Camera Follow (TPS)")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float cameraHeight = 2.2f;
    [SerializeField] private float cameraDistance = 6.5f;
    // [SerializeField] private float cameraSideOffset = 0.35f;
    // [SerializeField] private float cameraPositionSmooth = 14f;
    // [SerializeField] private float cameraRotationSmooth = 18f;
    [SerializeField] private float inputSmoothTime = 0.06f;
    [SerializeField] private float turnSpeed = 720f; // deg/sec

    [Header("Respawn")]
    [SerializeField] private Transform respawnPoint;   // 初期地点(空オブジェクト)
    [SerializeField] private float fallY = -100000f;        // これより下に落ちたら戻す

    private Vector2 currentMoveInput;
    private Vector2 moveInputVelocity;

    private GameObject currentModel;
    private CharacterController characterController;
    private float verticalVelocity;

    // カメラ角
    private float yaw = 0f;      // 目標角
    private float pitch = 10f;   // 目標角

    private float currentYaw;    // 実角(補間後)
    private float currentPitch;  // 実角(補間後)
    private float yawVelocity;
    private float pitchVelocity;

    private void Start()
    {
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        SpawnFavoriteCharacter();

        if (cameraTransform != null)
        {
            Vector3 camEuler = cameraTransform.eulerAngles;
            yaw = camEuler.y;
            pitch = NormalizePitch(camEuler.x);
        }

        currentYaw = yaw;
        currentPitch = pitch;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (currentModel == null || characterController == null)
            return;

        if (SettingsUI.IsSettingsOpen)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            currentMoveInput = Vector2.zero;
            moveInputVelocity = Vector2.zero;
            return;
        }

        HandleCursorLock();
        HandleMouseLook();
        MoveWithGravityAndJump();
        CheckFallRespawn();
    }

    private void LateUpdate()
    {
        if (SettingsUI.IsSettingsOpen)
            return;

        UpdateCameraFollow();
    }

    private void SpawnFavoriteCharacter()
    {
        string favoriteId = FavoriteCharacterService.GetFavorite();
        if (string.IsNullOrEmpty(favoriteId))
        {
            Debug.Log("お気に入りキャラが未設定です");
            return;
        }

        if (spawnRoot == null)
        {
            Debug.LogWarning("spawnRoot が未設定です");
            return;
        }

        if (currentModel != null)
            Destroy(currentModel);

        string path = $"Charactors/3D/{favoriteId}";
        GameObject prefab = Resources.Load<GameObject>(path);
        if (prefab == null)
        {
            Debug.LogWarning($"Prefabが見つかりません: {path}");
            return;
        }

        currentModel = Instantiate(prefab, spawnRoot, false);
        currentModel.tag = "Player";

        Vector3 p = currentModel.transform.localPosition;
        p.y += modelYOffset;
        currentModel.transform.localPosition = p;

        CharacterAnimationHelper.PlayIdle(currentModel);
        SetupCharacterController();

        // ← ここで付ける（Instantiate後）
        if (currentModel.GetComponent<PlayerCollisionReward>() == null)
            currentModel.AddComponent<PlayerCollisionReward>();
    }

    private void SetupCharacterController()
    {
        characterController = currentModel.GetComponent<CharacterController>();
        if (characterController == null)
            characterController = currentModel.AddComponent<CharacterController>();

        var renderers = currentModel.GetComponentsInChildren<Renderer>();
        if (renderers.Length > 0)
        {
            Bounds b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);

            float height = Mathf.Max(0.5f, b.size.y);
            float radius = Mathf.Max(0.2f, Mathf.Max(b.extents.x, b.extents.z) * 0.35f);

            characterController.height = height;
            characterController.radius = radius;
            characterController.center = currentModel.transform.InverseTransformPoint(b.center);
        }

        characterController.minMoveDistance = 0f;
        characterController.stepOffset = 0.3f;
        characterController.skinWidth = 0.08f;
        characterController.slopeLimit = 45f;
    }

    private void HandleCursorLock()
    {
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void HandleMouseLook()
    {
        if (Mouse.current == null || Cursor.lockState != CursorLockMode.Locked)
            return;

        Vector2 delta = Mouse.current.delta.ReadValue();
        yaw += delta.x * mouseSensitivityX * Time.deltaTime;
        pitch -= delta.y * mouseSensitivityY * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
    }

    private void MoveWithGravityAndJump()
    {
        if (Keyboard.current == null) return;

        float x = 0f;
        float z = 0f;
        if (Keyboard.current.wKey.isPressed) z += 1f;
        if (Keyboard.current.sKey.isPressed) z -= 1f;
        if (Keyboard.current.dKey.isPressed) x += 1f;
        if (Keyboard.current.aKey.isPressed) x -= 1f;

        Vector2 rawInput = new Vector2(x, z);
        if (rawInput.sqrMagnitude > 1f) rawInput.Normalize();

        // 入力を滑らかに
        currentMoveInput = Vector2.SmoothDamp(
            currentMoveInput,
            rawInput,
            ref moveInputVelocity,
            inputSmoothTime
        );

        if (currentMoveInput.sqrMagnitude < 0.0004f)
            currentMoveInput = Vector2.zero;

        Quaternion yawRot = Quaternion.Euler(0f, currentYaw, 0f);
        Vector3 camForward = yawRot * Vector3.forward;
        Vector3 camRight = yawRot * Vector3.right;
        Vector3 moveDir = (camForward * currentMoveInput.y) + (camRight * currentMoveInput.x);

        // 向きも補間
        if (moveDir.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir.normalized, Vector3.up);
            currentModel.transform.rotation = Quaternion.RotateTowards(
                currentModel.transform.rotation,
                targetRot,
                turnSpeed * Time.deltaTime
            );
        }

        Vector3 horizontalMove = moveDir.normalized * (moveSpeed * currentMoveInput.magnitude);

        if (characterController.isGrounded && verticalVelocity < 0f)
            verticalVelocity = groundedStickForce;

        if (Keyboard.current.spaceKey.wasPressedThisFrame && characterController.isGrounded)
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = horizontalMove;
        velocity.y = verticalVelocity;
        characterController.Move(velocity * Time.deltaTime);
    }

    private void UpdateCameraFollow()
    {
        if (cameraTransform == null || currentModel == null)
            return;

        // 角度だけ滑らかに
        currentYaw = Mathf.SmoothDampAngle(currentYaw, yaw, ref yawVelocity, lookSmoothTime);
        currentPitch = Mathf.SmoothDampAngle(currentPitch, pitch, ref pitchVelocity, lookSmoothTime);
        currentPitch = Mathf.Clamp(currentPitch, minPitch, maxPitch);

        Vector3 focus = currentModel.transform.position + Vector3.up * cameraHeight;
        Quaternion orbitRot = Quaternion.Euler(currentPitch, currentYaw, 0f);

        // 距離一定・常に中央
        Vector3 desiredPos = focus + orbitRot * (Vector3.back * cameraDistance);
        cameraTransform.position = desiredPos;
        cameraTransform.rotation = Quaternion.LookRotation(focus - cameraTransform.position, Vector3.up);
    }

    private float NormalizePitch(float xAngle)
    {
        if (xAngle > 180f) xAngle -= 360f;
        return xAngle;
    }

    private void OnDestroy()
    {
        if (currentModel != null) Destroy(currentModel);
    }
    private void CheckFallRespawn()
    {
        if (currentModel == null) return;
        if (currentModel.transform.position.y > fallY) return;

        RespawnToStart();
    }

    private void RespawnToStart()
    {
        Vector3 pos = respawnPoint != null ? respawnPoint.position : spawnRoot.position;
        Quaternion rot = respawnPoint != null ? respawnPoint.rotation : spawnRoot.rotation;

        characterController.enabled = false;
        currentModel.transform.SetPositionAndRotation(pos, rot);
        characterController.enabled = true;

        verticalVelocity = 0f;
        currentMoveInput = Vector2.zero;
        moveInputVelocity = Vector2.zero;
    }
}