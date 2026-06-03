using UnityEngine;

/// <summary>
/// Maneja la vida del jugador por separado del movimiento.
/// Separar Health de Controller permite reusar la l�gica en enemigos tambi�n.
/// </summary>
public class PlayerHealth : MonoBehaviour
{
    // ---------------------------------------------------------------
    // Inspector
    // ---------------------------------------------------------------
    [SerializeField] private PlayerStats _stats;

    // ---------------------------------------------------------------
    // Estado
    // ---------------------------------------------------------------
    public float CurrentHealth { get; private set; }
    public float MaxHealth => _stats != null ? _stats.maxHealth : 100f;
    public bool IsDead { get; private set; }

    // Otros sistemas se suscriben a estos eventos (la UI, efectos, etc.)
    public event System.Action<float, float> OnHealthChanged; // (current, max)
    public event System.Action               OnDeath;
    public static event System.Action        OnPlayerDied;
    public static event System.Action        OnPlayerHit;

    // ---------------------------------------------------------------
    // Upgrades en runtime
    // ---------------------------------------------------------------
    private float _regenPerSecond  = 0f;
    private float _lifestealOnKill = 0f;

    // ---------------------------------------------------------------
    // Referencias
    // ---------------------------------------------------------------
    private PlayerController _controller;

    // ---------------------------------------------------------------
    // Unity Lifecycle
    // ---------------------------------------------------------------

    private void Awake()
    {
        _controller = GetComponent<PlayerController>();
    }

    private void OnEnable()
    {
        EnemyHealth.OnAnyEnemyDied += OnEnemyKilled;
    }

    private void OnDisable()
    {
        EnemyHealth.OnAnyEnemyDied -= OnEnemyKilled;
    }

    private void Start()
    {
        CurrentHealth = MaxHealth;
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    private void Update()
    {
        if (IsDead) return;
        if (_regenPerSecond > 0f)
            Heal(_regenPerSecond * Time.deltaTime);
    }

    // ---------------------------------------------------------------
    // API p�blica
    // ---------------------------------------------------------------

    public void TakeDamage(float amount)
    {
        if (IsDead) return;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
        OnPlayerHit?.Invoke();

        Debug.Log($"[PlayerHealth] Da�o recibido: {amount}. Vida actual: {CurrentHealth}/{MaxHealth}");

        if (CurrentHealth <= 0f)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (IsDead) return;

        CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + amount);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    private void Die()
    {
        if (IsDead) return;

        IsDead = true;
        OnDeath?.Invoke();
        OnPlayerDied?.Invoke();
        _controller?.Die();

        Debug.Log("[PlayerHealth] Jugador muerto.");
    }

    // ---------------------------------------------------------------
    // Colisiones con enemigos
    // ---------------------------------------------------------------

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag(GameConstants.TAG_ENEMY)) return;

        float dmg = _stats.contactDamage; // fallback si el enemigo no tiene EnemyController
        var ec = collision.gameObject.GetComponent<EnemyController>();
        if (ec != null) dmg = ec.ContactDamage;

        TakeDamage(dmg * Time.fixedDeltaTime);
    }

    private void OnEnemyKilled()
    {
        if (_lifestealOnKill > 0f)
            Heal(_lifestealOnKill);
    }

    public void AddRegen(float amount)
    {
        _regenPerSecond += amount;
        Debug.Log($"[PlayerHealth] Regeneración: {_regenPerSecond}/s");
    }

    public void AddLifesteal(float amount)
    {
        _lifestealOnKill += amount;
        Debug.Log($"[PlayerHealth] Vampirismo: {_lifestealOnKill} HP/kill");
    }

    public void AddMaxHealth(float amount)
    {
        // Aumentamos la vida m�xima y tambi�n la actual
        var newMax = _stats.maxHealth + amount;
        _stats.maxHealth = newMax;
        CurrentHealth = Mathf.Min(CurrentHealth + amount, newMax);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
        Debug.Log($"[PlayerHealth] Vida m�xima aumentada a {newMax}");
    }
}