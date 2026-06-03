using UnityEngine;

/// <summary>
/// Visual death-pop effect spawned entirely from code — no prefab required.
/// Creates an expanding, fading orange ring at the enemy's death position.
/// </summary>
public class DeathEffect : MonoBehaviour
{
    // ---------------------------------------------------------------
    // Configuration
    // ---------------------------------------------------------------
    private const float _duration   = 0.5f;
    private const float _scaleStart = 0.5f;
    private const float _scaleEnd   = 2.0f;

    // Ring texture parameters
    private const int   _texSize    = 20;
    private const float _innerRadius = 6f;
    private const float _outerRadius = 9f;

    // ---------------------------------------------------------------
    // Runtime state
    // ---------------------------------------------------------------
    private SpriteRenderer _sr;
    private float          _elapsed;

    // ---------------------------------------------------------------
    // Static factory
    // ---------------------------------------------------------------

    /// <summary>
    /// Creates a DeathEffect GameObject at <paramref name="position"/> and
    /// returns the component. The object destroys itself after _duration.
    /// </summary>
    public static DeathEffect Spawn(Vector2 position)
    {
        GameObject go = new GameObject("DeathEffect");
        go.transform.position = position;
        return go.AddComponent<DeathEffect>();
    }

    // ---------------------------------------------------------------
    // Unity Lifecycle
    // ---------------------------------------------------------------

    private void Awake()
    {
        _sr               = gameObject.AddComponent<SpriteRenderer>();
        _sr.sprite        = CreateRingSprite();
        _sr.sortingOrder  = 10;

        transform.localScale = Vector3.one * _scaleStart;
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(_elapsed / _duration);

        // Scale: _scaleStart → _scaleEnd
        float scale = Mathf.Lerp(_scaleStart, _scaleEnd, t);
        transform.localScale = Vector3.one * scale;

        // Alpha: 1 → 0
        Color c = _sr.color;
        c.a      = Mathf.Lerp(1f, 0f, t);
        _sr.color = c;

        if (_elapsed >= _duration)
            Destroy(gameObject);
    }

    // ---------------------------------------------------------------
    // Private helpers
    // ---------------------------------------------------------------

    /// <summary>
    /// Generates a donut-shaped sprite texture entirely in code.
    /// Pixels whose distance from the centre falls between _innerRadius
    /// and _outerRadius are painted orange; all others are transparent.
    /// </summary>
    private static Sprite CreateRingSprite()
    {
        Texture2D tex    = new Texture2D(_texSize, _texSize, TextureFormat.RGBA32, false);
        tex.filterMode   = FilterMode.Bilinear;
        tex.wrapMode     = TextureWrapMode.Clamp;

        float center     = (_texSize - 1) / 2f;
        Color ringColor  = new Color(1f, 0.5f, 0.1f, 1f);
        Color transparent = new Color(0f, 0f, 0f, 0f);

        for (int y = 0; y < _texSize; y++)
        {
            for (int x = 0; x < _texSize; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                tex.SetPixel(x, y, (dist > _innerRadius && dist < _outerRadius) ? ringColor : transparent);
            }
        }

        tex.Apply();

        return Sprite.Create(
            tex,
            new Rect(0, 0, _texSize, _texSize),
            new Vector2(0.5f, 0.5f),
            _texSize   // pixels per unit = texture size → sprite is 1 unit wide
        );
    }
}
