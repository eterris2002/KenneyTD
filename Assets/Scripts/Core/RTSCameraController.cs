using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class RTSCameraController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraTransform;

    [Header("Movement (WASD / Drag / Edge)")]
    [SerializeField] private float moveSpeed = 12f;
    [SerializeField] private float sprintMultiplier = 1.8f;
    [SerializeField] private float dragPanSpeed = 0.025f;
    [SerializeField] private bool enableEdgeScroll = false;
    [SerializeField] private float edgeScrollBorder = 15f;

    [Header("Rotation (Q/E & Right-Click Drag)")]
    [SerializeField] private float keyRotateSpeed = 90f;
    [SerializeField] private float mouseRotateSpeed = 0.25f;

    [Header("Zoom & Dynamic Pitch")]
    [SerializeField] private float zoomStep = 2.5f;
    [SerializeField] private float minZoom = 5f;
    [SerializeField] private float maxZoom = 22f;
    [SerializeField] private float minPitch = 38f;
    [SerializeField] private float maxPitch = 62f;

    [Header("Smoothing & Map Bounds")]
    [SerializeField] private float damping = 12f;
    [SerializeField] private Vector2 boundsMin = new(-2f, -2f);
    [SerializeField] private Vector2 boundsMax = new(14f, 10f);
    [SerializeField] private GridManager gridManager;
    [SerializeField] private bool autoBoundsFromGrid = true;
    [SerializeField] private float boundsPadding = 2.5f;

    private Vector3 _targetPosition;
    private float _targetYaw;
    private float _targetZoom;

    private Vector3 _defaultPosition;
    private float _defaultYaw;
    private float _defaultZoom;

    private void Awake()
    {
        if (cameraTransform == null)
        {
            Camera cam = GetComponentInChildren<Camera>();
            if (cam != null) cameraTransform = cam.transform;
        }

        _targetPosition = ClampToBounds(transform.position);
        _targetYaw = transform.eulerAngles.y;
        _targetZoom = Mathf.Lerp(minZoom, maxZoom, 0.45f);

        _defaultPosition = _targetPosition;
        _defaultYaw = _targetYaw;
        _defaultZoom = _targetZoom;

        SnapToTargets();
    }

    private void Start()
    {
        if (autoBoundsFromGrid)
        {
            ApplyGridBounds();
        }
    }

    public void ApplyGridBounds()
    {
        if (gridManager == null)
            gridManager = FindAnyObjectByType<GridManager>();

        if (gridManager == null) return;

        gridManager.GetWorldBounds(out Vector2 min, out Vector2 max);

        boundsMin = min - Vector2.one * boundsPadding;
        boundsMax = max + Vector2.one * boundsPadding;

        // Center the camera rig over the loaded level
        Vector2 center = (min + max) * 0.5f;
        Vector3 centeredPos = new(center.x, transform.position.y, center.y);
        transform.position = centeredPos;

        _targetPosition = centeredPos;
    }

    private void LateUpdate()
    {
        float dt = Time.unscaledDeltaTime;
        if (dt <= 0f) return;

        HandleResetInput();
        HandleMovement(dt);
        HandleRotation(dt);
        HandleZoom();
        ApplySmoothing(dt);
    }

    private void HandleMovement(float dt)
    {
        // Scale pan speed with current zoom distance so zoomed-out panning feels fast
        float zoomScale = Mathf.Lerp(0.55f, 1.75f, Mathf.InverseLerp(minZoom, maxZoom, _targetZoom));

        // 1. Keyboard (WASD / Arrows) + optional Edge Scroll
        Vector2 moveInput = GetMoveInput();
        if (enableEdgeScroll)
        {
            moveInput += GetEdgeScrollInput();
        }

        if (moveInput.sqrMagnitude > 0.001f)
        {
            float speed = moveSpeed * zoomScale * (IsSprintHeld() ? sprintMultiplier : 1f);
            Vector3 forward = transform.forward;
            Vector3 right = transform.right;
            forward.y = 0f;
            right.y = 0f;

            Vector3 delta = (forward.normalized * moveInput.y + right.normalized * moveInput.x) * (speed * dt);
            _targetPosition += delta;
        }

        // 2. Middle-Mouse Grab Panning
        if (IsMiddleMouseHeld())
        {
            Vector2 mouseDelta = GetMouseDelta();
            Vector3 right = transform.right;
            Vector3 forward = transform.forward;
            right.y = 0f;
            forward.y = 0f;

            Vector3 dragMove = (-right.normalized * mouseDelta.x - forward.normalized * mouseDelta.y)
                               * (dragPanSpeed * zoomScale);
            _targetPosition += dragMove;
        }

        _targetPosition = ClampToBounds(_targetPosition);
    }

    private void HandleRotation(float dt)
    {
        float keyRot = GetKeyRotateInput();
        if (Mathf.Abs(keyRot) > 0.001f)
        {
            _targetYaw += keyRot * keyRotateSpeed * dt;
        }

        if (IsRightMouseHeld())
        {
            _targetYaw += GetMouseDelta().x * mouseRotateSpeed;
        }
    }

    private void HandleZoom()
    {
        float scroll = GetScrollInput();
        if (Mathf.Abs(scroll) > 0.001f)
        {
            _targetZoom = Mathf.Clamp(_targetZoom - scroll * zoomStep, minZoom, maxZoom);
        }
    }

    private void HandleResetInput()
    {
        if (WasResetPressed())
        {
            ResetCamera();
        }
    }

    public void ResetCamera()
    {
        _targetPosition = _defaultPosition;
        _targetYaw = _defaultYaw;
        _targetZoom = _defaultZoom;
    }

    private void ApplySmoothing(float dt)
    {
        float t = 1f - Mathf.Exp(-damping * dt);

        transform.position = Vector3.Lerp(transform.position, _targetPosition, t);
        Quaternion desiredRot = Quaternion.Euler(0f, _targetYaw, 0f);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, t);

        if (cameraTransform == null) return;

        float zoomNormalized = Mathf.InverseLerp(minZoom, maxZoom, _targetZoom);
        float targetPitch = Mathf.Lerp(minPitch, maxPitch, zoomNormalized);

        Vector3 desiredLocalPos = Quaternion.Euler(targetPitch, 0f, 0f) * new Vector3(0f, 0f, -_targetZoom);
        cameraTransform.localPosition = Vector3.Lerp(cameraTransform.localPosition, desiredLocalPos, t);
        cameraTransform.localRotation = Quaternion.Slerp(
            cameraTransform.localRotation,
            Quaternion.Euler(targetPitch, 0f, 0f),
            t
        );
    }

    private void SnapToTargets()
    {
        transform.position = _targetPosition;
        transform.rotation = Quaternion.Euler(0f, _targetYaw, 0f);

        if (cameraTransform == null) return;

        float zoomNormalized = Mathf.InverseLerp(minZoom, maxZoom, _targetZoom);
        float pitch = Mathf.Lerp(minPitch, maxPitch, zoomNormalized);
        cameraTransform.localPosition = Quaternion.Euler(pitch, 0f, 0f) * new Vector3(0f, 0f, -_targetZoom);
        cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private Vector3 ClampToBounds(Vector3 pos)
    {
        pos.x = Mathf.Clamp(pos.x, boundsMin.x, boundsMax.x);
        pos.y = 0f;
        pos.z = Mathf.Clamp(pos.z, boundsMin.y, boundsMax.y);
        return pos;
    }

    private Vector2 GetEdgeScrollInput()
    {
        Vector2 mousePos = GetMousePosition();
        if (mousePos.x < 0 || mousePos.x > Screen.width || mousePos.y < 0 || mousePos.y > Screen.height)
            return Vector2.zero;

        Vector2 dir = Vector2.zero;
        if (mousePos.x <= edgeScrollBorder) dir.x -= 1f;
        else if (mousePos.x >= Screen.width - edgeScrollBorder) dir.x += 1f;

        if (mousePos.y <= edgeScrollBorder) dir.y -= 1f;
        else if (mousePos.y >= Screen.height - edgeScrollBorder) dir.y += 1f;

        return dir;
    }

    // --- Input Wrappers (New Input System + Legacy Fallback) ---

    private static Vector2 GetMoveInput()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard kb = Keyboard.current;
        if (kb == null) return Vector2.zero;
        float x = (kb.dKey.isPressed || kb.rightArrowKey.isPressed ? 1f : 0f)
                - (kb.aKey.isPressed || kb.leftArrowKey.isPressed ? 1f : 0f);
        float y = (kb.wKey.isPressed || kb.upArrowKey.isPressed ? 1f : 0f)
                - (kb.sKey.isPressed || kb.downArrowKey.isPressed ? 1f : 0f);
        return new Vector2(x, y).normalized;
#else
        return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
#endif
    }

    private static float GetKeyRotateInput()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard kb = Keyboard.current;
        if (kb == null) return 0f;
        return (kb.eKey.isPressed ? 1f : 0f) - (kb.qKey.isPressed ? 1f : 0f);
#else
        return (Input.GetKey(KeyCode.E) ? 1f : 0f) - (Input.GetKey(KeyCode.Q) ? 1f : 0f);
#endif
    }

    private static bool IsSprintHeld()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;
#else
        return Input.GetKey(KeyCode.LeftShift);
#endif
    }

    private static bool WasResetPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.R);
#endif
    }

    private static bool IsMiddleMouseHeld()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null && Mouse.current.middleButton.isPressed;
#else
        return Input.GetMouseButton(2);
#endif
    }

    private static bool IsRightMouseHeld()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null && Mouse.current.rightButton.isPressed;
#else
        return Input.GetMouseButton(1);
#endif
    }

    private static Vector2 GetMouseDelta()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null ? Mouse.current.delta.ReadValue() : Vector2.zero;
#else
        return new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 15f;
#endif
    }

    private static Vector2 GetMousePosition()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
#else
        return Input.mousePosition;
#endif
    }

    private static float GetScrollInput()
    {
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current == null) return 0f;
        float raw = Mouse.current.scroll.ReadValue().y;
        // Windows mice report ±120 per notch in the New Input System
        return Mathf.Abs(raw) > 10f ? raw / 120f : raw;
#else
        return Input.GetAxis("Mouse ScrollWheel") * 10f;
#endif
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 center = new((boundsMin.x + boundsMax.x) * 0.5f, 0.1f, (boundsMin.y + boundsMax.y) * 0.5f);
        Vector3 size = new(boundsMax.x - boundsMin.x, 0.1f, boundsMax.y - boundsMin.y);
        Gizmos.DrawWireCube(center, size);
    }
}