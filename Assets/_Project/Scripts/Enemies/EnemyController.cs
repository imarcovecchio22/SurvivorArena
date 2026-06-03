using UnityEngine;

/// <summary>
/// Controla el comportamiento de un enemigo individual.
/// La velocidad aumenta levemente con el tiempo de juego.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyController : MonoBehaviour
{
    [Header("Datos del enemigo (opcional)")]
    [SerializeField] private EnemyDataSO _data;

    [Header("Movement")]
    [SerializeField] private float _moveSpeed    = 3f;
    [SerializeField] private float _maxSpeed     = 6f;
    [SerializeField] private float _speedScaling = 0.1f;

    [Header("Combat")]
    [SerializeField] private float _contactDamage = 10f; // daño por segundo al jugador

    public float ContactDamage => _contactDamage;

    private Rigidbody2D    _rb;
    private Animator       _animator;
    private SpriteRenderer _spriteRenderer;
    private Transform      _playerTransform;
    private bool           _isActive = false;

    private void Awake()
    {
        _rb             = GetComponent<Rigidbody2D>();
        _animator       = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

        if (_data != null)
            ApplyData();
    }

    private void ApplyData()
    {
        _moveSpeed     = _data.moveSpeed;
        _maxSpeed      = _data.maxSpeed;
        _speedScaling  = _data.speedScaling;
        _contactDamage = _data.contactDamage;

        // Escala visual
        transform.localScale = Vector3.one * _data.scale;

        // Efecto de partículas diferenciador
        if (_data.particleEffect != EnemyParticleType.None)
        {
            var fx = gameObject.AddComponent<EnemyParticleEffect>();
            fx.Init(_data.particleEffect);
        }

        // Propagar stats a EnemyHealth antes de que corra Start()
        GetComponent<EnemyHealth>()?.SetData(_data.maxHealth, _data.xpValue);

        // Comportamiento especial: añadir componente dinámicamente
        if (_data.behavior == EnemyBehaviorType.Explosive)
        {
            var explosive = gameObject.AddComponent<ExplosiveOnDeath>();
            explosive.Init(_data.explosionRadius, _data.explosionDamage);
        }
    }

    private void Start()
    {
        GameObject player = GameObject.FindWithTag(GameConstants.TAG_PLAYER);
        if (player != null)
        {
            _playerTransform = player.transform;
            _isActive = true;

            // La velocidad escala con el tiempo de supervivencia
            float survivalMinutes = GameManager.Instance.SurvivalTime / 60f;
            _moveSpeed = Mathf.Min(_maxSpeed, _moveSpeed + _speedScaling * survivalMinutes);
        }
        else
        {
            Debug.LogWarning("[EnemyController] No se encontr� el Player.");
        }
    }

    private void FixedUpdate()
    {
        if (!_isActive) return;
        ChasePlayer();
    }

    private void ChasePlayer()
    {
        Vector2 direction = ((Vector2)_playerTransform.position
                            - (Vector2)transform.position).normalized;
        _rb.velocity = direction * _moveSpeed;
        UpdateAnimator(direction);
    }

    private void UpdateAnimator(Vector2 direction)
    {
        if (_animator == null) return;
        _animator.SetFloat("MoveX", direction.x);
        _animator.SetFloat("MoveY", direction.y);
    }

    public void SetTarget(Transform target)
    {
        _playerTransform = target;
        _isActive = true;
    }

    public void Stop()
    {
        _isActive = false;
        _rb.velocity = Vector2.zero;
    }
}