using System.Collections;
using UnityEngine;

/// <summary>
/// Proyectil disparado por el jugador.
/// Se mueve en una dirección fija, daña al primer enemigo que toca y vuelve al pool.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(CircleCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private Sprite _sprite;           // asignar en el prefab
    [SerializeField] private float  _speed    = 10f;
    [SerializeField] private float  _lifetime = 3f;
    [SerializeField] private float  _damage   = 20f;

    private Vector2 _direction;
    private bool    _hit;

    // ---------------------------------------------------------------
    // Init (llamado por AutoAttack al instanciar)
    // ---------------------------------------------------------------

    public void Init(Vector2 direction, float speed, float damage)
    {
        _direction = direction.normalized;
        _speed     = speed;
        _damage    = damage;

        float angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        StartCoroutine(LifetimeRoutine());
    }

    private IEnumerator LifetimeRoutine()
    {
        yield return new WaitForSeconds(_lifetime);
        ReturnToPool();
    }

    private void ReturnToPool()
    {
        if (!gameObject.activeSelf) return;
        _hit = true;
        ObjectPool.Instance.Return(gameObject);
    }

    // ---------------------------------------------------------------
    // Unity Lifecycle
    // ---------------------------------------------------------------

    private void Awake()
    {
        var rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.isKinematic  = true;

        var col = GetComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius    = 0.18f;

        var sr = GetComponent<SpriteRenderer>();
        if (_sprite != null)
            sr.sprite = _sprite;   // usa la imagen asignada en el prefab
        else
            ApplyFallbackCircle(sr); // genera un círculo amarillo si no hay sprite
    }

    private void OnEnable()
    {
        _hit = false;
    }

    private void Update()
    {
        if (_hit) return;
        transform.Translate(_direction * _speed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_hit) return;
        if (other.gameObject.layer != LayerMask.NameToLayer(GameConstants.LAYER_ENEMY)) return;

        EnemyHealth health = other.GetComponent<EnemyHealth>();
        if (health != null)
            health.TakeDamage(_damage, transform.position);

        ReturnToPool();
    }

    // ---------------------------------------------------------------
    // Visual de fallback (círculo amarillo generado en runtime)
    // ---------------------------------------------------------------

    private void ApplyFallbackCircle(SpriteRenderer sr)
    {
        const int size   = 20;
        float     cx     = size / 2f;
        float     cy     = size / 2f;
        float     radius = size / 2f - 0.5f;

        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                Color c;
                if (dist <= radius - 1f)
                    c = new Color(1f, 0.95f, 0.3f, 1f);
                else if (dist <= radius)
                    c = new Color(1f, 0.6f, 0.1f, 1f - (dist - (radius - 1f)));
                else
                    c = Color.clear;
                tex.SetPixel(x, y, c);
            }
        }
        tex.Apply();

        sr.sprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}
