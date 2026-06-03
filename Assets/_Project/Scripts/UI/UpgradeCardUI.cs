using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Construye y gestiona el layout visual de una tarjeta de upgrade.
/// Se auto-arma en Awake: fondo oscuro, icon, título, separador, descripción.
/// El contenido se carga con Setup(UpgradeDataSO).
/// </summary>
public class UpgradeCardUI : MonoBehaviour
{
    private Image              _iconImage;
    private TextMeshProUGUI   _titleText;
    private TextMeshProUGUI   _descText;

    // ---------------------------------------------------------------
    // Unity Lifecycle
    // ---------------------------------------------------------------

    private void Awake()
    {
        // Eliminar hijos previos (el TMP text original)
        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);

        ApplyCardBackground();
        BuildLayout();
    }

    // ---------------------------------------------------------------
    // Fondo de la tarjeta
    // ---------------------------------------------------------------

    private void ApplyCardBackground()
    {
        var img = GetComponent<Image>();
        if (img == null) return;

        img.sprite                  = CreateCardSprite(140, 200, 18);
        img.type                    = Image.Type.Sliced;
        img.color                   = Color.white;
        img.pixelsPerUnitMultiplier = 1f;

        // Colores de hover/press para el Button
        var btn = GetComponent<Button>();
        if (btn != null)
        {
            var c = btn.colors;
            c.normalColor      = Color.white;
            c.highlightedColor = new Color(1.3f, 1.3f, 1.3f, 1f);
            c.pressedColor     = new Color(0.72f, 0.72f, 0.72f, 1f);
            c.colorMultiplier  = 1f;
            btn.colors         = c;
        }
    }

    // ---------------------------------------------------------------
    // Construcción del layout
    // ---------------------------------------------------------------

    private void BuildLayout()
    {
        // ── Icono ────────────────────────────────────────────────────
        var iconGO  = MakeChild("Icon", new Vector2(0f, 105f), new Vector2(96f, 96f));
        _iconImage  = iconGO.AddComponent<Image>();
        _iconImage.preserveAspect = true;
        _iconImage.color          = new Color(1f, 1f, 1f, 0f); // oculto hasta Setup

        // ── Título ───────────────────────────────────────────────────
        var titleGO   = MakeChild("CardTitle", new Vector2(0f, 22f), new Vector2(248f, 62f));
        _titleText    = titleGO.AddComponent<TextMeshProUGUI>();
        _titleText.alignment          = TextAlignmentOptions.Center;
        _titleText.fontSize           = 22f;
        _titleText.fontStyle          = FontStyles.Bold;
        _titleText.color              = Color.white;
        _titleText.enableWordWrapping = true;

        // ── Separador ────────────────────────────────────────────────
        var sep = MakeChild("Separator", new Vector2(0f, -14f), new Vector2(215f, 2f));
        sep.AddComponent<Image>().color = new Color(0.6f, 0.45f, 1f, 0.55f);

        // ── Descripción ──────────────────────────────────────────────
        var descGO  = MakeChild("CardDesc", new Vector2(0f, -110f), new Vector2(248f, 130f));
        _descText   = descGO.AddComponent<TextMeshProUGUI>();
        _descText.alignment          = TextAlignmentOptions.Center;
        _descText.fontSize           = 15f;
        _descText.color              = new Color(0.78f, 0.72f, 0.92f, 1f);
        _descText.enableWordWrapping = true;

        // Aplica fuente Kenney si está disponible
        var font = UITheme.Instance?.fontBody;
        if (font != null)
        {
            _titleText.font = font;
            _descText.font  = font;
        }
    }

    private GameObject MakeChild(string name, Vector2 pos, Vector2 size)
    {
        var go   = new GameObject(name);
        go.layer = gameObject.layer;
        go.transform.SetParent(transform, false);
        var rt   = go.AddComponent<RectTransform>();
        rt.anchorMin        = new Vector2(0.5f, 0.5f);
        rt.anchorMax        = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta        = size;
        return go;
    }

    // ---------------------------------------------------------------
    // API pública
    // ---------------------------------------------------------------

    /// <summary>Rellena la tarjeta con los datos del upgrade.</summary>
    public void Setup(UpgradeDataSO data)
    {
        _titleText.text = data.upgradeName;
        _descText.text  = data.description;

        if (data.icon != null)
        {
            _iconImage.sprite = data.icon;
            _iconImage.color  = Color.white;
        }
        else
        {
            _iconImage.color = new Color(1f, 1f, 1f, 0f);
        }
    }

    // ---------------------------------------------------------------
    // Generación del sprite de tarjeta
    // ---------------------------------------------------------------

    private static Sprite CreateCardSprite(int w, int h, int r)
    {
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode   = TextureWrapMode.Clamp
        };

        const int borderW = 3;
        // Borde: púrpura vibrante / Fondo: azul muy oscuro casi negro
        Color32 border = new Color32(140,  80, 230, 255);
        Color32 fill   = new Color32( 18,  14,  42, 248);
        Color32 clear  = new Color32(  0,   0,   0,   0);

        var pixels = new Color32[w * h];
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            bool outside = !IsInsideRR(x, y, 0, 0, w - 1, h - 1, r);
            bool inner   =  IsInsideRR(x, y, borderW, borderW,
                                       w - 1 - borderW, h - 1 - borderW,
                                       Mathf.Max(1, r - borderW));

            if      (outside) pixels[y * w + x] = clear;
            else if (inner)   pixels[y * w + x] = fill;
            else              pixels[y * w + x] = border;
        }

        tex.SetPixels32(pixels);
        tex.Apply();

        return Sprite.Create(
            tex,
            new Rect(0, 0, w, h),
            new Vector2(0.5f, 0.5f),
            100f, 0,
            SpriteMeshType.FullRect,
            new Vector4(r, r, r, r)
        );
    }

    private static bool IsInsideRR(int x, int y, int x0, int y0, int x1, int y1, int r)
    {
        if (x < x0 || x > x1 || y < y0 || y > y1) return false;
        float f = r;
        if (x < x0 + r && y < y0 + r) { float dx = x-(x0+f), dy = y-(y0+f); return dx*dx+dy*dy <= f*f; }
        if (x > x1 - r && y < y0 + r) { float dx = x-(x1-f), dy = y-(y0+f); return dx*dx+dy*dy <= f*f; }
        if (x < x0 + r && y > y1 - r) { float dx = x-(x0+f), dy = y-(y1-f); return dx*dx+dy*dy <= f*f; }
        if (x > x1 - r && y > y1 - r) { float dx = x-(x1-f), dy = y-(y1-f); return dx*dx+dy*dy <= f*f; }
        return true;
    }
}
