using UnityEngine;

/// <summary>
/// Añadido dinámicamente por EnemyController a enemigos de tipo Explosive.
/// Al morir, causa daño en área y muestra un efecto visual de explosión.
/// </summary>
public class ExplosiveOnDeath : MonoBehaviour
{
    private float       _radius;
    private float       _damage;
    private EnemyHealth _health;

    public void Init(float radius, float damage)
    {
        _radius = radius;
        _damage = damage;
    }

    private void Start()
    {
        _health = GetComponent<EnemyHealth>();
        if (_health != null)
            _health.OnDeath += OnEnemyDied;
    }

    private void OnDestroy()
    {
        if (_health != null)
            _health.OnDeath -= OnEnemyDied;
    }

    private void OnEnemyDied(Vector2 position)
    {
        // Daño en área al jugador
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            position, _radius,
            LayerMask.GetMask(GameConstants.LAYER_PLAYER));

        foreach (Collider2D hit in hits)
        {
            PlayerHealth ph = hit.GetComponent<PlayerHealth>();
            if (ph != null) ph.TakeDamage(_damage);
        }

        SpawnExplosionEffect(position);
    }

    private void SpawnExplosionEffect(Vector2 position)
    {
        GameObject fx = new GameObject("ExplosionFX");
        fx.transform.position = position;
        fx.AddComponent<ExplosionEffect>().Init(_radius);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.4f, 0f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, _radius);
    }
}

// ---------------------------------------------------------------------------
// Efecto visual de explosión: círculo naranja/rojo que se expande y desvanece
// ---------------------------------------------------------------------------

/// <summary>
/// Expansión procedural de explosión. Más grande y agresiva que AuraPulseEffect.
/// </summary>
public class ExplosionEffect : MonoBehaviour
{
    private float          _maxRadius;
    private const float    Duration = 0.5f;
    private float          _elapsed;
    private SpriteRenderer _sr;

    public void Init(float radius)
    {
        _maxRadius = radius;

        _sr              = gameObject.AddComponent<SpriteRenderer>();
        _sr.sprite       = BuildFilledCircle();
        _sr.color        = new Color(1f, 0.4f, 0.05f, 0.75f);
        _sr.sortingOrder = 6;

        transform.localScale = Vector3.one * 0.05f;
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;
        float t = _elapsed / Duration;

        transform.localScale = Vector3.one * Mathf.Lerp(0.1f, _maxRadius * 2.2f, t);

        Color c = _sr.color;
        c.a      = Mathf.Lerp(0.75f, 0f, t);
        _sr.color = c;

        if (_elapsed >= Duration)
            Destroy(gameObject);
    }

    private static Sprite BuildFilledCircle()
    {
        const int size = 64;
        const float cx = size / 2f;
        const float cy = size / 2f;
        const float r  = size / 2f - 1f;

        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear
        };

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                if (d <= r)
                {
                    // Degradado: más brillante en el centro
                    float intensity = 1f - (d / r) * 0.5f;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, intensity));
                }
                else
                {
                    tex.SetPixel(x, y, Color.clear);
                }
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}
