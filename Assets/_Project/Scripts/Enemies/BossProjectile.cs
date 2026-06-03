using UnityEngine;

/// <summary>
/// Proyectil disparado por el RangedBoss. Daña al jugador al impactar.
/// Se crea proceduralmente, no necesita prefab.
/// </summary>
public class BossProjectile : MonoBehaviour
{
    private Vector2 _direction;
    private float   _speed;
    private float   _damage;
    private float   _lifetime = 5f;
    private float   _elapsed;

    // ---------------------------------------------------------------
    // Factory
    // ---------------------------------------------------------------

    public static BossProjectile Spawn(Vector2 position, Vector2 direction, float speed, float damage)
    {
        var go  = new GameObject("BossProjectile");
        go.transform.position = position;
        go.layer = LayerMask.NameToLayer("Default");

        var proj = go.AddComponent<BossProjectile>();
        proj._direction = direction.normalized;
        proj._speed     = speed;
        proj._damage    = damage;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        go.transform.rotation = Quaternion.Euler(0f, 0f, angle);

        return proj;
    }

    // ---------------------------------------------------------------
    // Unity Lifecycle
    // ---------------------------------------------------------------

    private void Awake()
    {
        var sr          = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite       = CreateSprite();
        sr.sortingOrder = 5;

        var col      = gameObject.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius    = 0.22f;

        var rb           = gameObject.AddComponent<Rigidbody2D>();
        rb.gravityScale  = 0f;
        rb.isKinematic   = true;
    }

    private void Update()
    {
        transform.Translate(_direction * _speed * Time.deltaTime, Space.World);
        transform.Rotate(0f, 0f, 180f * Time.deltaTime); // gira sobre sí mismo
        _elapsed += Time.deltaTime;
        if (_elapsed >= _lifetime)
            Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(GameConstants.TAG_PLAYER)) return;
        other.GetComponent<PlayerHealth>()?.TakeDamage(_damage);
        Destroy(gameObject);
    }

    // ---------------------------------------------------------------
    // Visual procedural (círculo rojo)
    // ---------------------------------------------------------------

    private static Sprite CreateSprite()
    {
        const int size = 24;
        float cx = size / 2f, cy = size / 2f;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
            float r = size / 2f;

            Color c;
            if (d <= r * 0.35f)
                // Núcleo blanco brillante
                c = Color.white;
            else if (d <= r * 0.6f)
                // Morado claro
                c = Color.Lerp(Color.white, new Color(0.7f, 0.2f, 1f, 1f), (d - r * 0.35f) / (r * 0.25f));
            else if (d <= r * 0.85f)
                // Morado oscuro
                c = Color.Lerp(new Color(0.7f, 0.2f, 1f, 1f), new Color(0.3f, 0f, 0.6f, 1f), (d - r * 0.6f) / (r * 0.25f));
            else if (d <= r)
                // Halo exterior que se desvanece
                c = new Color(0.4f, 0f, 0.8f, Mathf.Lerp(0.8f, 0f, (d - r * 0.85f) / (r * 0.15f)));
            else
                c = Color.clear;

            tex.SetPixel(x, y, c);
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}
