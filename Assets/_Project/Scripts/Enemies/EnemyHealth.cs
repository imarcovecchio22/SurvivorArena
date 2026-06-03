using System.Collections;
using UnityEngine;

/// <summary>
/// Maneja la vida de un enemigo.
/// Cuando llega a 0, suelta XP y se destruye.
/// </summary>
public class EnemyHealth : MonoBehaviour
{
    // ---------------------------------------------------------------
    // Inspector
    // ---------------------------------------------------------------
    [Header("Stats")]
    [SerializeField] private float _maxHealth = 30f;
    [SerializeField] private int   _xpValue   = 5;

    [Header("Death")]
    [SerializeField] private GameObject _xpPickupPrefab;
    [SerializeField] private float      _destroyDelay = 0f;
    [SerializeField] private int        _coinValue    = 0;   // monedas extra al morir (usar en bosses)

    [Header("Knockback")]
    [SerializeField] private float _knockbackForce    = 4f;
    [SerializeField] private float _knockbackDuration = 0.12f;

    // ---------------------------------------------------------------
    // Estado
    // ---------------------------------------------------------------
    public float CurrentHealth { get; private set; }
    public float MaxHealth     => _maxHealth;
    public bool  IsDead        { get; private set; }

    public event System.Action<Vector2> OnDeath;
    public event System.Action          OnDamageTaken;
    public static event System.Action   OnAnyEnemyDied;
    public static event System.Action   OnAnyEnemyHit;

    private SpriteRenderer _sr;
    private Rigidbody2D    _rb;
    private Coroutine      _flashCoroutine;
    private Coroutine      _knockbackCoroutine;

    // ---------------------------------------------------------------
    // Unity Lifecycle
    // ---------------------------------------------------------------

    private void Start()
    {
        CurrentHealth = _maxHealth;
        _sr = GetComponentInChildren<SpriteRenderer>();
        _rb = GetComponent<Rigidbody2D>();
    }

    /// <summary>
    /// Llamado por EnemyController.Awake() cuando tiene un EnemyDataSO asignado.
    /// Debe ejecutarse antes de Start() para que CurrentHealth sea correcto.
    /// </summary>
    public void SetData(float maxHealth, int xpValue)
    {
        _maxHealth = maxHealth;
        _xpValue   = xpValue;
    }

    // ---------------------------------------------------------------
    // API pública
    // ---------------------------------------------------------------

    public void TakeDamage(float amount) => TakeDamage(amount, Vector2.zero);

    public void TakeDamage(float amount, Vector2 sourcePosition)
    {
        if (IsDead) return;

        CurrentHealth -= amount;

        if (_flashCoroutine != null) StopCoroutine(_flashCoroutine);
        _flashCoroutine = StartCoroutine(HitFlash());

        if (sourcePosition != Vector2.zero && _rb != null && _knockbackForce > 0f)
        {
            Vector2 dir = ((Vector2)transform.position - sourcePosition).normalized;
            if (_knockbackCoroutine != null) StopCoroutine(_knockbackCoroutine);
            _knockbackCoroutine = StartCoroutine(ApplyKnockback(dir));
        }

        OnDamageTaken?.Invoke();
        OnAnyEnemyHit?.Invoke();

        if (CurrentHealth <= 0f) Die();
    }

    // ---------------------------------------------------------------
    // Coroutines
    // ---------------------------------------------------------------

    private IEnumerator HitFlash()
    {
        if (_sr == null) yield break;
        _sr.color = new Color(1f, 0.2f, 0.2f, 1f);
        yield return new WaitForSeconds(0.1f);
        _sr.color = Color.white;
    }

    private IEnumerator ApplyKnockback(Vector2 dir)
    {
        _rb.AddForce(dir * _knockbackForce, ForceMode2D.Impulse);
        yield return new WaitForSeconds(_knockbackDuration);
        // No reseteamos velocity — el enemy controller la sobreescribe en FixedUpdate
    }

    // ---------------------------------------------------------------
    // Private helpers
    // ---------------------------------------------------------------

    private void Die()
    {
        if (IsDead) return;

        IsDead = true;

        // Soltamos el XP en la posición donde murió el enemigo
        if (_xpPickupPrefab != null)
        {
            var pickup = ObjectPool.Instance.Get(_xpPickupPrefab, transform.position, Quaternion.identity);
            pickup.GetComponent<XPPickup>()?.SetAmount(_xpValue);
        }

        if (_coinValue > 0)
            MetaProgression.AwardCoins(_coinValue);

        OnDeath?.Invoke(transform.position);
        OnAnyEnemyDied?.Invoke();
        GameManager.Instance.AddEnemyKill();

        DeathEffect.Spawn(transform.position);

        // Disable physics so the dead enemy doesn't block anything
        var rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.velocity = Vector2.zero;
        var col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        Destroy(gameObject, _destroyDelay);
    }
}
