using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Proyectil de hacha giratoria.
/// Se mueve en línea recta, rota visualmente y penetra varios enemigos antes de destruirse.
/// La textura se genera en código (forma de hacha dorada + mango marrón).
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class AxeProjectile : MonoBehaviour
{
    private Vector2               _direction;
    private float                 _speed;
    private float                 _damage;
    private int                   _pierceLeft;
    private const float           Lifetime  = 3f;
    private const float           RotSpeed  = 540f; // grados/s

    private readonly HashSet<Collider2D> _alreadyHit = new HashSet<Collider2D>();

    // ---------------------------------------------------------------
    // Init — llamado por AxeWeapon justo después de AddComponent
    // ---------------------------------------------------------------

    public void Init(Vector2 direction, float speed, float damage, int pierce)
    {
        _direction  = direction.normalized;
        _speed      = speed;
        _damage     = damage;
        _pierceLeft = pierce;
    }

    // ---------------------------------------------------------------
    // Unity Lifecycle
    // ---------------------------------------------------------------

    private void Awake()
    {
        // Sprite
        var sr       = GetComponent<SpriteRenderer>();
        sr.sprite       = BuildAxeSprite();
        sr.sortingOrder = 5;

        // Collider
        var col    = gameObject.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius    = 0.28f;

        // Rigidbody (cinemático para no interactuar con físicas)
        var rb         = gameObject.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.isKinematic  = true;

        Destroy(gameObject, Lifetime);
    }

    private void Update()
    {
        transform.Translate(_direction * _speed * Time.deltaTime, Space.World);
        transform.Rotate(0f, 0f, RotSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer != LayerMask.NameToLayer(GameConstants.LAYER_ENEMY)) return;
        if (_alreadyHit.Contains(other)) return;

        _alreadyHit.Add(other);

        EnemyHealth eh = other.GetComponent<EnemyHealth>();
        if (eh != null) eh.TakeDamage(_damage, transform.position);

        _pierceLeft--;
        if (_pierceLeft <= 0)
            Destroy(gameObject);
    }

    // ---------------------------------------------------------------
    // Sprite procedural — hacha dorada con mango marrón
    // ---------------------------------------------------------------

    private static Sprite BuildAxeSprite()
    {
        const int size = 24;
        Texture2D tex  = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear
        };

        Color blade  = new Color(0.95f, 0.75f, 0.15f); // dorado
        Color edge   = new Color(0.85f, 0.85f, 0.85f); // filo plateado
        Color handle = new Color(0.50f, 0.28f, 0.08f); // mango marrón

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                // Coordenadas normalizadas [-1, 1]
                float nx = (x / (float)(size - 1)) * 2f - 1f;
                float ny = (y / (float)(size - 1)) * 2f - 1f;

                // Hoja: triángulo superior (ny > 0) con anchura que se estrecha hacia arriba
                bool inBlade = ny > 0.05f && Mathf.Abs(nx) < (0.85f - ny * 0.65f);

                // Filo: borde exterior de la hoja
                bool isEdge  = inBlade && Mathf.Abs(nx) > (0.65f - ny * 0.55f);

                // Mango: columna estrecha en la mitad inferior
                bool inHandle = ny < -0.05f && Mathf.Abs(nx) < 0.14f;

                if (isEdge)
                    tex.SetPixel(x, y, edge);
                else if (inBlade)
                    tex.SetPixel(x, y, blade);
                else if (inHandle)
                    tex.SetPixel(x, y, handle);
                else
                    tex.SetPixel(x, y, Color.clear);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}
