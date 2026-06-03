using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// Joystick virtual para controles móviles.
/// Se estiliza a sí mismo en Start(): posición, tamaño y sprites generados en código.
/// </summary>
public class MobileJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("Referencias")]
    [SerializeField] private RectTransform _handle;

    [Header("Configuración")]
    [SerializeField] private float _handleRange = 62f;

    public static MobileJoystick Instance { get; private set; }
    public Vector2 Direction { get; private set; }

    private RectTransform _background;
    private Canvas        _canvas;

    public void SetHandleRange(float range) => _handleRange = range;

    // ---------------------------------------------------------------
    // Unity Lifecycle
    // ---------------------------------------------------------------

    private void Awake()
    {
        Instance    = this;
        _background = GetComponent<RectTransform>();
        _canvas     = GetComponentInParent<Canvas>();
    }

    private void Start()
    {
        ApplyStyle();
    }

    // ---------------------------------------------------------------
    // Estilo — posición, tamaño y sprites generados en código
    // ---------------------------------------------------------------

    private void ApplyStyle()
    {
        const float bgSize     = 200f;
        const float handleSize = 72f;

        // --- Reposicionar el fondo ---
        _background.anchorMin        = Vector2.zero;
        _background.anchorMax        = Vector2.zero;
        _background.pivot            = new Vector2(0.5f, 0.5f);
        _background.anchoredPosition = new Vector2(170f, 190f);
        _background.sizeDelta        = new Vector2(bgSize, bgSize);

        // --- Reposicionar el handle ---
        if (_handle != null)
            _handle.sizeDelta = new Vector2(handleSize, handleSize);

        // --- Sprite del fondo: anillo morado ---
        var bgImage = GetComponent<Image>();
        if (bgImage != null)
        {
            bgImage.sprite         = BuildRingSprite(256);
            bgImage.color          = new Color(0.45f, 0.25f, 0.80f, 0.55f);
            bgImage.type           = Image.Type.Simple;
            bgImage.preserveAspect = true;
        }

        // --- Sprite del handle: círculo con glow ---
        if (_handle != null)
        {
            var handleImage = _handle.GetComponent<Image>();
            if (handleImage != null)
            {
                handleImage.sprite         = BuildGlowCircleSprite(128);
                handleImage.color          = new Color(0.85f, 0.75f, 1.00f, 0.90f);
                handleImage.type           = Image.Type.Simple;
                handleImage.preserveAspect = true;
            }
        }
    }

    // ---------------------------------------------------------------
    // Generadores de sprites (sin dependencias externas)
    // ---------------------------------------------------------------

    private static Sprite BuildRingSprite(int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode   = TextureWrapMode.Clamp
        };

        float r     = size * 0.5f;
        float outer = r - 1f;
        float inner = r * 0.52f;
        float rimW  = r * 0.12f;

        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float dx   = x - r + 0.5f;
            float dy   = y - r + 0.5f;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);

            if (dist > outer || dist < inner)
            {
                pixels[y * size + x] = new Color32(255, 255, 255, 0);
                continue;
            }

            float alphaOuter = Mathf.Clamp01(outer - dist);
            float alphaInner = Mathf.Clamp01(dist - inner);
            float alpha      = Mathf.Min(alphaOuter, alphaInner);
            float rimFactor  = Mathf.Clamp01((outer - dist) / rimW);
            byte  brightness = (byte)Mathf.Lerp(255, 180, rimFactor);

            pixels[y * size + x] = new Color32(brightness, brightness, brightness,
                                               (byte)(alpha * 255));
        }

        tex.SetPixels32(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private static Sprite BuildGlowCircleSprite(int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode   = TextureWrapMode.Clamp
        };

        float r     = size * 0.5f;
        float outer = r - 1f;

        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float dx   = x - r + 0.5f;
            float dy   = y - r + 0.5f;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);

            float edge   = Mathf.Clamp01(outer - dist);
            float glow   = Mathf.Pow(Mathf.Clamp01(1f - dist / outer), 1.8f);
            byte  bright = (byte)Mathf.Lerp(180, 255, glow);

            pixels[y * size + x] = new Color32(bright, bright, bright, (byte)(edge * 255));
        }

        tex.SetPixels32(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    // ---------------------------------------------------------------
    // Input
    // ---------------------------------------------------------------

    public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

    public void OnDrag(PointerEventData eventData)
    {
        Camera cam = _canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _canvas.worldCamera;

        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _background, eventData.position, cam, out localPoint);

        Vector2 clamped   = Vector2.ClampMagnitude(localPoint, _handleRange);
        _handle.localPosition = clamped;
        Direction             = clamped / _handleRange;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Direction             = Vector2.zero;
        _handle.localPosition = Vector2.zero;
    }
}
