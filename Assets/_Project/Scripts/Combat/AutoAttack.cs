using UnityEngine;

/// <summary>
/// Ataque automático del jugador.
/// Si tiene un prefab de proyectil asignado, dispara al enemigo más cercano.
/// Si no, usa un ataque de área invisible (fallback).
/// Expone métodos para que UpgradeSystem pueda modificar los stats.
/// </summary>
public class AutoAttack : MonoBehaviour
{
    // ---------------------------------------------------------------
    // Inspector
    // ---------------------------------------------------------------
    [Header("Attack Settings")]
    [SerializeField] private float _damage         = 20f;
    [SerializeField] private float _attackInterval = 1f;
    [SerializeField] private int   _projectileCount = 1;

    [Header("Projectile")]
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private float      _projectileSpeed = 10f;
    [SerializeField] private float      _detectRange     = 20f;
    [SerializeField] private Transform  _bulletContainer;

    [Header("Fallback Melee (sin prefab)")]
    [SerializeField] private float _attackRange = 2f;

    // ---------------------------------------------------------------
    // Eventos y propiedades públicas
    // ---------------------------------------------------------------
    public static event System.Action OnStatsChanged;
    public float Damage          => _damage;
    public float Interval        => _attackInterval;
    public float DetectRange     => _detectRange;
    public int   ProjectileCount => _projectileCount;

    // ---------------------------------------------------------------
    // Privados
    // ---------------------------------------------------------------
    private float _timer;

    // ---------------------------------------------------------------
    // Unity Lifecycle
    // ---------------------------------------------------------------

    private void Update()
    {
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;

        _timer -= Time.deltaTime;

        if (_timer <= 0f)
        {
            PerformAttack();
            _timer = _attackInterval;
        }
    }

    // ---------------------------------------------------------------
    // Ataque
    // ---------------------------------------------------------------

    private void PerformAttack()
    {
        if (_bulletPrefab != null)
            FireProjectile();
        else
            MeleeAttack();
    }

    private void FireProjectile()
    {
        Collider2D nearest = FindNearestEnemy(_detectRange);

        Vector2 baseDirection = nearest != null
            ? ((Vector2)nearest.transform.position - (Vector2)transform.position).normalized
            : Vector2.up;

        float baseAngle    = Mathf.Atan2(baseDirection.y, baseDirection.x) * Mathf.Rad2Deg;
        float spreadAngle  = 360f / _projectileCount;

        for (int i = 0; i < _projectileCount; i++)
        {
            float   angle = baseAngle + spreadAngle * i;
            float   rad   = angle * Mathf.Deg2Rad;
            Vector2 dir   = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
            SpawnBullet(dir);
        }
    }

    private void SpawnBullet(Vector2 direction)
    {
        GameObject bullet = ObjectPool.Instance.Get(_bulletPrefab, transform.position, Quaternion.identity, _bulletContainer);
        Projectile proj   = bullet.GetComponent<Projectile>();
        if (proj != null)
            proj.Init(direction, _projectileSpeed, _damage);
    }

    private void MeleeAttack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            _attackRange,
            LayerMask.GetMask(GameConstants.LAYER_ENEMY)
        );

        foreach (Collider2D hit in hits)
        {
            EnemyHealth enemyHealth = hit.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
                enemyHealth.TakeDamage(_damage, transform.position);
        }
    }

    private Collider2D FindNearestEnemy(float range)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            range,
            LayerMask.GetMask(GameConstants.LAYER_ENEMY)
        );

        Collider2D nearest     = null;
        float      nearestDist = float.MaxValue;

        foreach (Collider2D hit in hits)
        {
            float dist = Vector2.Distance(transform.position, hit.transform.position);
            if (dist < nearestDist)
            {
                nearestDist = dist;
                nearest     = hit;
            }
        }

        return nearest;
    }

    // ---------------------------------------------------------------
    // API pública para upgrades
    // ---------------------------------------------------------------

    public void AddDamage(float amount)
    {
        _damage += amount;
        Debug.Log($"[AutoAttack] Daño aumentado a {_damage}");
        OnStatsChanged?.Invoke();
    }

    public void AddRange(float amount)
    {
        _detectRange  += amount;
        _attackRange  += amount;
        Debug.Log($"[AutoAttack] Rango aumentado a {_detectRange}");
        OnStatsChanged?.Invoke();
    }

    public void ReduceInterval(float amount)
    {
        _attackInterval = Mathf.Max(0.1f, _attackInterval - amount);
        Debug.Log($"[AutoAttack] Intervalo reducido a {_attackInterval}");
        OnStatsChanged?.Invoke();
    }

    public void AddProjectile()
    {
        _projectileCount++;
        OnStatsChanged?.Invoke();
    }

    public void AddProjectileSpeed(float amount)
    {
        _projectileSpeed += amount;
        OnStatsChanged?.Invoke();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _detectRange);

        if (_bulletPrefab == null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, _attackRange);
        }
    }
}
