using UnityEngine;
using TMPro;

/// <summary>
/// ScriptableObject central de estilo visual del juego.
/// Crear en Assets/_Project/Resources/UITheme.asset
/// Menu: SurvivorArena → UI Theme
/// </summary>
[CreateAssetMenu(fileName = "UITheme", menuName = "SurvivorArena/UI Theme")]
public class UITheme : ScriptableObject
{
    // ---------------------------------------------------------------
    // Singleton vía Resources
    // ---------------------------------------------------------------
    private static UITheme _instance;
    public static UITheme Instance
    {
        get
        {
            if (_instance == null)
                _instance = Resources.Load<UITheme>("UITheme");
            return _instance;
        }
    }

    // ---------------------------------------------------------------
    // Botones (asignar sprites con 9-slice configurado)
    // ---------------------------------------------------------------
    [Header("Botones")]
    public Sprite btnPrimary;    // Yellow/button_rectangle_depth_flat
    public Sprite btnSecondary;  // Grey/button_rectangle_depth_flat
    public Sprite btnDanger;     // Red/button_rectangle_depth_flat
    public Sprite btnSuccess;    // Green/button_rectangle_depth_flat

    // ---------------------------------------------------------------
    // Panel / fondo
    // ---------------------------------------------------------------
    [Header("Paneles")]
    public Sprite panelBg;       // Grey/button_square_flat (o cualquier panel oscuro)

    // ---------------------------------------------------------------
    // Slider
    // ---------------------------------------------------------------
    [Header("Slider")]
    public Sprite sliderBg;      // Grey/slide_horizontal_grey
    public Sprite sliderFill;    // Blue/slide_horizontal_color_section
    public Sprite sliderHandle;  // Blue/slide_hangle

    // ---------------------------------------------------------------
    // Fuentes (crear TMP Font Asset desde Window → TextMeshPro → Font Asset Creator)
    // ---------------------------------------------------------------
    [Header("Fuentes")]
    public TMP_FontAsset fontTitle;   // Kenney Future
    public TMP_FontAsset fontBody;    // Kenney Future Narrow

    // ---------------------------------------------------------------
    // Colores
    // ---------------------------------------------------------------
    [Header("Colores de texto")]
    public Color colorTextTitle   = new Color(1f, 0.92f, 0.3f, 1f);   // amarillo dorado
    public Color colorTextBody    = Color.white;
    public Color colorTextMuted   = new Color(0.7f, 0.7f, 0.75f, 1f);
    public Color colorAccent      = new Color(0.85f, 0.6f, 1f, 1f);   // morado claro

    [Header("Colores de fondo")]
    public Color colorOverlay  = new Color(0f, 0f, 0f, 0.82f);
    public Color colorPanel    = new Color(0.08f, 0.07f, 0.12f, 0.97f);
    public Color colorDivider  = new Color(0.5f, 0.3f, 0.8f, 0.5f);
}
