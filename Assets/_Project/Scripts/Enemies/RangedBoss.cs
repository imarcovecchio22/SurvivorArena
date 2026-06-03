using System.Collections;
using UnityEngine;

/// <summary>
/// Jefe a distancia: mantiene rango preferido y dispara proyectiles al jugador.
/// Si el jugador se acerca demasiado, retrocede. Si está muy lejos, se acerca.
/// Usa el pack DuskBorne-Elf (Animator con IsMoving, Attack, Hurt, Die).
/// </summary>
public class RangedBoss : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float _moveSpeed    = 2.5f;
    [SerializeField] private float _preferredMin = 4f;
    [SerializeField] private float _preferredMax = 8f;

    [Header("Attack")]
    [SerializeField] private float _shootInterval      = 2f;
    [SerializeField] private float _projectileSpeed    = 6f;
    [SerializeField] private float _projectileDamage   = 18f;
    [SerializeField] private int   _projectilesPerBurst = 3;

    private Rigidbody2D    _rb;
    private Animator       _animator;
    private SpriteRenderer _sr;
    private EnemyHealth    _health;
    private Transform      _player;

    private bool  _isDead;
    private float _shootTimer;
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
        GameObject p = GameObject.FindWithTag(GameConstants.TAG_PLAYER);
        if (p != null) _player = p.transform;

        if (_health != null)
        {
            _health.OnDamageTaken += OnHurt;
            _health.OnDeath       += OnDied;
        }

        transform.localScale = Vector3.one * 1.4f;
    }

    private void OnDestroy()
    {
        if (_health != null)
        {
            _health.OnDamageTaken -= OnHurt;
            _health.OnDeath       -= OnDied;
        }
    }

    private void FixedUpdate()
    {
        if (_isDead || _player == null) return;
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;

        HandleMovement();
    }

    private void Update()
    {
        if (_isDead || _player == null) return;
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;

        CheckRagePhase();

        _shootTimer -= Time.deltaTime;
        if (_shootTimer <= 0f)
        {
            StartCoroutine(ShootBurst());
            _shootTimer = _shootInterval;
        }
    }

    private void CheckRagePhase()
    {
        if (_rageActivated || _health == null) return;
        if (_health.CurrentHealth / _health.MaxHealth > 0.25f) return;

        _rageActivated       = true;
        _shootInterval      *= 0.5f;
        _projectilesPerBurst += 2;
        _moveSpeed           *= 1.3f;
        Debug.Log("[RangedBoss] ¡Fase de rabia activada!");
    }

    // ---------------------------------------------------------------
    // Movimiento
    // ---------------------------------------------------------------

    private void HandleMovement()
    {
        float dist = Vector2.Distance(transform.position, _player.position);
        Vector2 dir = ((Vector2)_player.position - (Vector2)transform.position).normalized;

        if (dist < _preferredMin)
        {
            _rb.velocity = -dir * _moveSpeed;
            _sr.flipX    = dir.x > 0;
            _animator?.SetBool(IsMovingHash, true);
        }
        else if (dist > _preferredMax)
        {
            _rb.velocity = dir * _moveSpeed;
            _sr.flipX    = dir.x < 0;
            _animator?.SetBool(IsMovingHash, true);
        }
        else
        {
            // Strafe lateral en zona preferida
            Vector2 lateral = new Vector2(-dir.y, dir.x);
            _rb.velocity = lateral * (_moveSpeed * 0.5f);
            _sr.flipX    = lateral.x < 0;
            _animator?.SetBool(IsMovingHash, _rb.velocity.sqrMagnitude > 0.01f);
        }
    }

    // ---------------------------------------------------------------
    // Disparo en ráfaga
    // ---------------------------------------------------------------

    private IEnumerator ShootBurst()
    {
        if (_player == null) yield break;

        _animator?.SetTrigger(AttackHash);

        // Flash antes de disparar
        if (_sr != null) _sr.color = new Color(1f, 0.4f, 0.4f);
        yield return new WaitForSeconds(0.2f);
        if (_sr != null) _sr.color = Color.white;

        float spreadStep = 15f;
        float baseAngle  = Mathf.Atan2(
            _player.position.y - transform.position.y,
            _player.position.x - transform.position.x) * Mathf.Rad2Deg;

        for (int i = 0; i < _projectilesPerBurst; i++)
        {
            float   angle = baseAngle + spreadStep * (i - _projectilesPerBurst / 2);
            Vector2 dir   = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
            BossProjectile.Spawn(transform.position, dir, _projectileSpeed, _projectileDamage);
            yield return new WaitForSeconds(0.1f);
        }
    }

    // ---------------------------------------------------------------
    // Eventos de salud
    // ---------------------------------------------------------------

    private void OnHurt()
    {
        if (_isDead) return;
        _animator?.SetTrigger(HurtHash);
    }

    private void OnDied(Vector2 _)
    {
        _isDead      = true;
        _rb.velocity = Vector2.zero;
        _animator?.SetBool(IsMovingHash, false);
        _animator?.SetTrigger(DieHash);
    }
}
