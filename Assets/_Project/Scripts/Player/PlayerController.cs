using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Controla el movimiento del jugador.
/// Usa el New Input System para soportar teclado y touch con el mismo c�digo.
/// Separa input, movimiento y orientaci�n en m�todos distintos (Single Responsibility).
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    // ---------------------------------------------------------------
    // Inspector
    // ---------------------------------------------------------------
    [Header("Movement")]
    [SerializeField] private float _moveSpeed = 5f;

    [Header("Dash")]
    [SerializeField] private float _dashSpeed    = 18f;
    [SerializeField] private float _dashDuration = 0.18f;
    [SerializeField] private float _dashCooldown = 1.2f;

    [Header("World Bounds")]
    [SerializeField] private Vector2 _worldMin = new Vector2(-45f, -30f);
    [SerializeField] private Vector2 _worldMax = new Vector2( 45f,  30f);

    [Header("References")]
    [SerializeField] private SpriteRenderer _spriteRenderer;

    // ---------------------------------------------------------------
    // Privados
    // ---------------------------------------------------------------
    private Rigidbody2D _rb;
    private PlayerInputActions _inputActions;
    private Vector2 _moveInput;
    private bool _isAlive   = true;
    private Animator _animator;
    private Camera _camera;

    // Dash
    private bool    _isDashing        = false;
    private float   _dashCooldownTimer = 0f;
    private float   _lastTapTime      = 0f;
    private Vector2 _lastMoveDir      = Vector2.right;

    // ---------------------------------------------------------------
    // Unity Lifecycle
    // ---------------------------------------------------------------

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _inputActions = new PlayerInputActions();
        _animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        _inputActions.Player.Enable();
        // Suscribimos al evento de movimiento
        _inputActions.Player.Move.performed += OnMovePerformed;
        _inputActions.Player.Move.canceled += OnMoveCanceled;
    }

    private void OnDisable()
    {
        // MUY IMPORTANTE: siempre desuscribirse para evitar memory leaks
        _inputActions.Player.Move.performed -= OnMovePerformed;
        _inputActions.Player.Move.canceled -= OnMoveCanceled;
        _inputActions.Player.Disable();
    }

    private void FixedUpdate()
    {
        if (!_isAlive) return;
        HandleMovement();
    }

    private void LateUpdate()
    {
        if (!_isAlive) return;
        ClampToCameraBounds();
    }

    private void Update()
    {
        if (!_isAlive) return;
        HandleSpriteFlip();
        UpdateAnimator();
        DetectDoubleTap();
        if (_dashCooldownTimer > 0f)
            _dashCooldownTimer -= Time.deltaTime;
    }

    // ---------------------------------------------------------------
    // Input callbacks
    // ---------------------------------------------------------------

    private void OnMovePerformed(InputAction.CallbackContext ctx)
    {
        _moveInput = ctx.ReadValue<Vector2>();
    }

    private void OnMoveCanceled(InputAction.CallbackContext ctx)
    {
        _moveInput = Vector2.zero;
    }

    // ---------------------------------------------------------------
    // Movimiento
    // ---------------------------------------------------------------

    /// <summary>
    /// Aplica velocidad al Rigidbody. Se llama en FixedUpdate para f�sica consistente.
    /// Normalizamos el input para evitar que diagonal sea m�s r�pido (bug cl�sico).
    /// </summary>
    private void ClampToCameraBounds()
    {
        Vector2 pos      = _rb.position;
        float clampedX   = Mathf.Clamp(pos.x, _worldMin.x, _worldMax.x);
        float clampedY   = Mathf.Clamp(pos.y, _worldMin.y, _worldMax.y);

        Vector2 vel = _rb.velocity;
        if (!Mathf.Approximately(clampedX, pos.x)) vel.x = 0f;
        if (!Mathf.Approximately(clampedY, pos.y)) vel.y = 0f;

        _rb.velocity = vel;
        _rb.position = new Vector2(clampedX, clampedY);
    }

    private void HandleMovement()
    {
        if (_isDashing) return; // el dash controla la velocidad
        Vector2 normalizedInput = EffectiveMoveInput.normalized;
        if (normalizedInput != Vector2.zero)
            _lastMoveDir = normalizedInput;
        _rb.velocity = normalizedInput * _moveSpeed;
    }

    /// <summary>
    /// Flipea el sprite seg�n la direcci�n horizontal.
    /// Evita rotar el transform completo (rompe colisiones en algunos casos).
    /// </summary>
    private void HandleSpriteFlip()
    {
        if (_spriteRenderer == null) return;

        Vector2 input = EffectiveMoveInput;
        if (input.x > 0.01f)
            _spriteRenderer.flipX = false;
        else if (input.x < -0.01f)
            _spriteRenderer.flipX = true;
    }

    // Combina input del teclado/gamepad con el joystick móvil.
    // El teclado tiene prioridad; si no hay input, usa el joystick.
    private Vector2 EffectiveMoveInput =>
        _moveInput != Vector2.zero ? _moveInput :
        (MobileJoystick.Instance != null ? MobileJoystick.Instance.Direction : Vector2.zero);

    // ---------------------------------------------------------------
    // API p�blica (otros sistemas la usan)
    // ---------------------------------------------------------------

    /// <summary>
    /// Llamado por el sistema de salud cuando el jugador muere.
    /// </summary>
    public void Die()
    {
        _isAlive = false;
        _rb.velocity = Vector2.zero;
        _inputActions.Player.Disable();
        GameManager.Instance.TriggerGameOver();
    }

    public bool IsAlive => _isAlive;

    public float MoveSpeed => _moveSpeed;

    public void AddMoveSpeed(float amount)
    {
        _moveSpeed += amount;
        Debug.Log($"[PlayerController] Velocidad aumentada a {_moveSpeed}");
    }

    private void UpdateAnimator()
    {
        if (_animator == null) return;
        Vector2 input = EffectiveMoveInput;
        _animator.SetFloat("MoveX", input.x);
        _animator.SetFloat("MoveY", input.y);
    }

    // ---------------------------------------------------------------
    // Dash
    // ---------------------------------------------------------------

    private void DetectDoubleTap()
    {
        // Touch en mobile
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == UnityEngine.TouchPhase.Began)
        {
            if (Time.time - _lastTapTime < 0.3f)
                TryDash();
            _lastTapTime = Time.time;
        }

        // Espacio en editor para testear
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.Space))
            TryDash();
#endif
    }

    private void TryDash()
    {
        if (_isDashing || _dashCooldownTimer > 0f) return;
        Vector2 dir = EffectiveMoveInput.normalized;
        if (dir == Vector2.zero) dir = _lastMoveDir;
        StartCoroutine(DashRoutine(dir));
    }

    private IEnumerator DashRoutine(Vector2 dir)
    {
        _isDashing         = true;
        _dashCooldownTimer = _dashCooldown;
        _rb.velocity       = dir * _dashSpeed;
        yield return new WaitForSeconds(_dashDuration);
        _isDashing = false;
    }
}