using UnityEngine;

/// <summary>
/// Aura mágica que pulsa periódicamente dañando a todos los enemigos cercanos.
/// Nivel 1 : 15 daño, radio 3 m, pulso cada 2 s.
/// Cada nivel: +10 daño, +0.7 m radio, -0.2 s intervalo (mín 0.6 s).
/// </summary>
public class AuraWeapon : WeaponBase
{
    private float _radius = 3f;

    protected override void OnLevelUp(int newLevel)
    {
        if (newLevel == 1)
        {
            _damage         = 15f;
            _radius         = 3f;
            _attackInterval = 2f;
        }
        else
        {
            _damage         += 10f;
            _radius         += 0.7f;
            _attackInterval  = Mathf.Max(0.6f, _attackInterval - 0.2f);
        }
    }

    protected override void PerformAttack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position, _radius,
            LayerMask.GetMask(GameConstants.LAYER_ENEMY));

        foreach (Collider2D hit in hits)
        {
            EnemyHealth eh = hit.GetComponent<EnemyHealth>();
            if (eh != null) eh.TakeDamage(_damage, transform.position);
        }

        SpawnPulseEffect();
    }

    private void SpawnPulseEffect()
    {
        GameObject fx = new GameObject("AuraPulse");
        fx.transform.position = transform.position;
        AuraPulseEffect pulse = fx.AddComponent<AuraPulseEffect>();
        pulse.Init(_radius, new Color(0.4f, 0.9f, 1f, 0.7f));
    }

    private void OnDrawGizmosSelected()
    {
        if (_level == 0) return;
        Gizmos.color = new Color(0.4f, 0.9f, 1f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, _radius);
    }
}

// ---------------------------------------------------------------------------
// Efecto visual: anillo que se expande y se desvanece
// ---------------------------------------------------------------------------

/// <summary>
/// Anillo procedural que escala desde el centro hacia el radio del aura y se desvanece.
/// No requiere ningún asset; la textura se genera en runtime.
/// </summary>
public class AuraPulseEffect : MonoBehaviour
{
    private float          _maxRadius;
    private Color          _color;
    private const float    Duration = 0.4f;
    private float          _elapsed;
    private SpriteRenderer _sr;

    public void Init(float radius, Color color)
    {
        _maxRadius = radius;
        _color     = color;

        _sr              = gameObject.AddComponent<SpriteRenderer>();
        _sr.sprite       = BuildRingSprite();
        _sr.color        = _color;
        _sr.sortingOrder = 5;

        transform.localScale = Vector3.one * 0.01f;
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;
        float t = _elapsed / Duration;

        transform.localScale = Vector3.one * Mathf.Lerp(0.1f, _maxRadius * 2f, t);

        Color c = _color;
        c.a      = Mathf.Lerp(_color.a, 0f, t);
        _sr.color = c;

        if (_elapsed >= Duration)
            Destroy(gameObject);
    }

    private static Sprite BuildRingSprite()
    {
        const int size    = 64;
        const float cx    = size / 2f;
        const float cy    = size / 2f;
        const float outer = size / 2f - 1f;
        const float inner = outer - 9f;

        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear
        };

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                if (d >= inner && d <= outer)
                {
                    float edge = Mathf.Min(d - inner, outer - d) / 5f;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(edge)));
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
