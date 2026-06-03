using System.Collections;
using UnityEngine;

/// <summary>
/// Controla el jefe DuskBorne-Druid.
/// Movimiento, ataque cuerpo a cuerpo con windup y animaciones.
/// EnemyHealth en el mismo GameObject gestiona HP y muerte.
/// </summary>
public class BossEnemy : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float _moveSpeed = 1.5f;

    [Header("Attack")]
    [SerializeField] private float _attackRange    = 1.8f;
    [SerializeField] private float _attackDamage   = 20f;
    [SerializeField] private float _attackCooldown = 2.5f;
    [SerializeField] private float _attackWindup   = 0.5f;  // delay before damage lands

    private Rigidbody2D    _rb;
    private Animator       _animator;
    private SpriteRenderer _sr;
    private EnemyHealth    _health;
    private Transform      _playerTransform;
    private PlayerHealth   _playerHealth;

    private bool  _isDead;
    private bool  _isAttacking;
    private float _attackTimer;
    private bool  _rageActivated;

    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
    private static readonly int AttackHash   = Animator.StringToHash("Attack");
    private static readonly int HurtHash     = Animator.StringToHash("Hurt");
    private static readonly int DieHash      = Animator.StringToHash("Die");

    // ---------------------------------------------------------------
    // Unity Lifecycle
    // ---------------------------------------------------------------

    private void Awake()
    {
        _rb       = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _sr       = GetComponent<SpriteRenderer>();
        _health   = GetComponent<EnemyHealth>();

    }

    private void Start()
    {
        GameObject player = GameObject.FindWithTag(GameConstants.TAG_PLAYER);
        if (player != null)
        {
            _playerTransform = player.transform;
            _playerHealth    = player.GetComponent<PlayerHealth>();
        }

        if (_health != null)
        {
            _health.OnDamageTaken += OnHurt;
            _health.OnDeath       += OnBossDeath;
        }
    }

    private void OnDestroy()
    {
        if (_health != null)
        {
            _health.OnDamageTaken -= OnHurt;
            _health.OnDeath       -= OnBossDeath;
        }
    }

    // ---------------------------------------------------------------
    // Physics update
    // ---------------------------------------------------------------

    private void FixedUpdate()
    {
        if (_isDead || _playerTransform == null) return;
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;

        CheckRagePhase();

        float dist = Vector2.Distance(transform.position, _playerTransform.position);

        if (dist > _attackRange || _isAttacking)
        {
            if (!_isAttacking)
            {
                Vector2 dir = ((Vector2)_playerTransform.position - (Vector2)transform.position).normalized;
                _rb.velocity = dir * _moveSpeed;
                _sr.flipX    = dir.x < 0;
                _animator.SetBool(IsMovingHash, true);
            }
            else
            {
                _rb.velocity = Vector2.zero;
                _animator.SetBool(IsMovingHash, false);
            }
        }
        else
        {
            _rb.velocity = Vector2.zero;
            _animator.SetBool(IsMovingHash, false);
            TryAttack();
        }
    }

    // ---------------------------------------------------------------
    // Attack logic
    // ---------------------------------------------------------------

    private void TryAttack()
    {
        _attackTimer -= Time.fixedDeltaTime;
        if (_attackTimer <= 0f && !_isAttacking)
        {
            StartCoroutine(AttackRoutine());
            _attackTimer = _attackCooldown;
        }
    }

    private IEnumerator AttackRoutine()
    {
        _isAttacking = true;
        _animator.SetTrigger(AttackHash);

        yield return new WaitForSeconds(_attackWindup);

        // Deal damage at animation midpoint
        if (!_isDead && _playerHealth != null &&
            Vector2.Distance(transform.position, _playerTransform.position) <= _attackRange * 1.5f)
        {
            _playerHealth.TakeDamage(_attackDamage);
        }

        // Wait for rest of attack animation
        yield return new WaitForSeconds(_attackCooldown * 0.3f);

        _isAttacking = false;
    }

    // ---------------------------------------------------------------
    // Event handlers
    // ---------------------------------------------------------------

    private void CheckRagePhase()
    {
        if (_rageActivated || _health == null) return;
        if (_health.CurrentHealth / _health.MaxHealth > 0.25f) return;

        _rageActivated   = true;
        _moveSpeed      *= 1.6f;
        _attackCooldown *= 0.55f;
        _attackDamage   *= 1.4f;
        Debug.Log("[BossEnemy] ¡Fase de rabia activada!");
    }

    private void OnHurt()
    {
        if (_isDead) return;
        _animator.SetTrigger(HurtHash);
    }

    private void OnBossDeath(Vector2 _)
    {
        _isDead      = true;
        _isAttacking = false;
        _rb.velocity = Vector2.zero;
        _animator.SetTrigger(DieHash);
    }
}
