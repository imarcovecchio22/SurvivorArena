using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;

/// <summary>
/// Fábrica estática de elementos UI estilizados.
/// Usa UITheme.Instance para sprites y fuentes.
/// Si el tema no tiene sprites asignados, usa colores de fallback.
/// </summary>
public static class UIFactory
{
    public enum ButtonType { Primary, Secondary, Danger, Success }

    private static UITheme T => UITheme.Instance;

    // ---------------------------------------------------------------
    // Panel de fondo (overlay pantalla completa)
    // ---------------------------------------------------------------

    public static GameObject CreateOverlay(Transform parent)
    {
        var go   = new GameObject("Overlay");
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        var img  = go.AddComponent<Image>();
        img.color = T != null ? T.colorOverlay : new Color(0f, 0f, 0f, 0.82f);
        return go;
    }

    // ---------------------------------------------------------------
    // Caja central
    // ---------------------------------------------------------------

    public static GameObject CreateBox(Transform parent, Vector2 size)
    {
        var go   = new GameObject("Box");
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin        = new Vector2(0.5f, 0.5f);
        rect.anchorMax        = new Vector2(0.5f, 0.5f);
        rect.pivot            = new Vector2(0.5f, 0.5f);
        rect.sizeDelta        = size;
        rect.anchoredPosition = Vector2.zero;

        var img = go.AddComponent<Image>();
        if (T?.panelBg != null)
        {
            img.sprite = T.panelBg;
            img.type   = Image.Type.Sliced;
            img.color  = T.colorPanel;
        }
        else
        {
            img.color = T != null ? T.colorPanel : new Color(0.08f, 0.07f, 0.12f, 0.97f);
        }

        return go;
    }

    // ---------------------------------------------------------------
    // Botón
    // ---------------------------------------------------------------

    public static Button CreateButton(Transform parent, string text,
        ButtonType type = ButtonType.Primary, UnityAction onClick = null)
    {
        var go   = new GameObject($"Btn_{text}");
        go.transform.SetParent(parent, false);

        var img  = go.AddComponent<Image>();
        ApplyButtonSprite(img, type);

        var btn    = go.AddComponent<Button>();
        var colors = btn.colors;
        colors.highlightedColor = new Color(1f, 1f, 1f, 0.9f);
        colors.pressedColor     = new Color(0.7f, 0.7f, 0.7f, 1f);
        btn.colors = colors;

        if (onClick != null) btn.onClick.AddListener(onClick);

        // Texto
        var textGo = new GameObject("Text");
        textGo.transform.SetParent(go.transform, false);
        var tRect  = textGo.AddComponent<RectTransform>();
        tRect.anchorMin = Vector2.zero;
        tRect.anchorMax = Vector2.one;
        tRect.sizeDelta = Vector2.zero;

        var tmp       = textGo.AddComponent<TextMeshProUGUI>();
        tmp.text      = text;
        tmp.fontSize  = 20;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color     = Color.white;
        if (T?.fontBody != null) tmp.font = T.fontBody;

        return btn;
    }

    // ---------------------------------------------------------------
    // Label
    // ---------------------------------------------------------------

    public static TextMeshProUGUI CreateLabel(Transform parent, string text,
        float fontSize = 20, bool isTitle = false)
    {
        var go   = new GameObject("Label");
        go.transform.SetParent(parent, false);
        go.AddComponent<RectTransform>();

        var tmp       = go.AddComponent<TextMeshProUGUI>();
        tmp.text      = text;
        tmp.fontSize  = fontSize;
        tmp.alignment = TextAlignmentOptions.Center;

        if (isTitle)
        {
            tmp.fontStyle = FontStyles.Bold;
            tmp.color     = T != null ? T.colorTextTitle : new Color(1f, 0.92f, 0.3f);
            if (T?.fontTitle != null) tmp.font = T.fontTitle;
        }
        else
        {
            tmp.color = T != null ? T.colorTextBody : Color.white;
            if (T?.fontBody != null) tmp.font = T.fontBody;
        }

        return tmp;
    }

    // ---------------------------------------------------------------
    // Slider con etiqueta
    // ---------------------------------------------------------------

    public static (Slider slider, TextMeshProUGUI valueLabel) CreateSlider(
        Transform parent, string labelText, float initialValue)
    {
        // Contenedor
        var row      = new GameObject($"Slider_{labelText}");
        row.transform.SetParent(parent, false);
        row.AddComponent<RectTransform>();

        // Etiqueta superior
        var lbl = CreateLabel(row.transform, labelText, 18, false);
        var lblRT = lbl.GetComponent<RectTransform>();
        lblRT.anchorMin        = new Vector2(0f, 1f);
        lblRT.anchorMax        = new Vector2(1f, 1f);
        lblRT.pivot            = new Vector2(0.5f, 1f);
        lblRT.anchoredPosition = Vector2.zero;
        lblRT.sizeDelta        = new Vector2(0f, 28f);
        lbl.fontStyle = FontStyles.Bold;

        // Slider
        var sliderGo = new GameObject("Slider");
        sliderGo.transform.SetParent(row.transform, false);
        var sliderRect = sliderGo.AddComponent<RectTransform>();
        sliderRect.anchorMin        = new Vector2(0f, 0f);
        sliderRect.anchorMax        = new Vector2(1f, 0f);
        sliderRect.pivot            = new Vector2(0.5f, 0f);
        sliderRect.anchoredPosition = new Vector2(-35f, 0f);
        sliderRect.sizeDelta        = new Vector2(-130f, 36f);

        var slider      = sliderGo.AddComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value    = initialValue;

        // Background del slider
        var bg   = CreateSliderPart(sliderGo.transform, "Background",
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        var bgImg = bg.AddComponent<Image>();
        if (T?.sliderBg != null)
        {
            bgImg.sprite = T.sliderBg;
            bgImg.type   = Image.Type.Sliced;
            bgImg.color  = Color.white;
        }
        else
        {
            bgImg.color = new Color(0.2f, 0.2f, 0.3f, 1f);
        }
        slider.targetGraphic = bgImg;

        // Fill area
        var fillArea     = CreateSliderPart(sliderGo.transform, "Fill Area",
            new Vector2(0f, 0.25f), new Vector2(1f, 0.75f),
            new Vector2(5f, 0f), new Vector2(-15f, 0f));
        var fill         = CreateSliderPart(fillArea.transform, "Fill",
            Vector2.zero, new Vector2(initialValue, 1f), Vector2.zero, Vector2.zero);
        var fillImg      = fill.AddComponent<Image>();
        if (T?.sliderFill != null)
        {
            fillImg.sprite = T.sliderFill;
            fillImg.type   = Image.Type.Sliced;
            fillImg.color  = Color.white;
        }
        else
        {
            fillImg.color = new Color(0.5f, 0.2f, 0.9f, 1f);
        }
        slider.fillRect = fill.GetComponent<RectTransform>();

        // Handle area
        var handleArea = CreateSliderPart(sliderGo.transform, "Handle Slide Area",
            Vector2.zero, Vector2.one, new Vector2(10f, 0f), new Vector2(-10f, 0f));
        var handle     = new GameObject("Handle");
        handle.transform.SetParent(handleArea.transform, false);
        var handleRT   = handle.AddComponent<RectTransform>();
        handleRT.sizeDelta = new Vector2(28f, 28f);
        var handleImg  = handle.AddComponent<Image>();
        if (T?.sliderHandle != null)
        {
            handleImg.sprite = T.sliderHandle;
            handleImg.color  = Color.white;
        }
        else
        {
            handleImg.color = Color.white;
        }
        slider.handleRect = handleRT;

        // Label de valor (%)
        var valGo   = new GameObject("ValueLabel");
        valGo.transform.SetParent(row.transform, false);
        var valRect = valGo.AddComponent<RectTransform>();
        valRect.anchorMin        = new Vector2(1f, 0f);
        valRect.anchorMax        = new Vector2(1f, 0f);
        valRect.pivot            = new Vector2(1f, 0f);
        valRect.anchoredPosition = Vector2.zero;
        valRect.sizeDelta        = new Vector2(55f, 36f);
        var valTmp       = valGo.AddComponent<TextMeshProUGUI>();
        valTmp.text      = Mathf.RoundToInt(initialValue * 100f) + "%";
        valTmp.fontSize  = 16;
        valTmp.alignment = TextAlignmentOptions.Center;
        valTmp.color     = T != null ? T.colorAccent : new Color(0.85f, 0.6f, 1f);
        if (T?.fontBody != null) valTmp.font = T.fontBody;

        return (slider, valTmp);
    }

    // ---------------------------------------------------------------
    // Divisor horizontal
    // ---------------------------------------------------------------

    public static Image CreateDivider(Transform parent)
    {
        var go   = new GameObject("Divider");
        go.transform.SetParent(parent, false);
        go.AddComponent<RectTransform>();
        var img  = go.AddComponent<Image>();
        img.color = T != null ? T.colorDivider : new Color(0.5f, 0.3f, 0.8f, 0.5f);
        return img;
    }

    // ---------------------------------------------------------------
    // Helpers privados
    // ---------------------------------------------------------------

    private static void ApplyButtonSprite(Image img, ButtonType type)
    {
        Sprite sprite = type switch
        {
            ButtonType.Primary   => T?.btnPrimary,
            ButtonType.Secondary => T?.btnSecondary,
            ButtonType.Danger    => T?.btnDanger,
            ButtonType.Success   => T?.btnSuccess,
            _                    => T?.btnPrimary
        };

        if (sprite != null)
        {
            img.sprite           = sprite;
            img.type             = Image.Type.Simple;
            img.preserveAspect   = false;
            img.color            = Color.white;
        }
        else
        {
            img.color = FallbackColor(type);
        }
    }

    private static Color FallbackColor(ButtonType type) => type switch
    {
        ButtonType.Primary   => new Color(0.8f, 0.65f, 0.1f, 1f),
        ButtonType.Secondary => new Color(0.35f, 0.35f, 0.4f, 1f),
        ButtonType.Danger    => new Color(0.75f, 0.1f, 0.1f, 1f),
        ButtonType.Success   => new Color(0.2f, 0.6f, 0.2f, 1f),
        _                    => new Color(0.4f, 0.15f, 0.75f, 1f)
    };

    // ---------------------------------------------------------------
    // Estiliza un botón existente del inspector (no creado por UIFactory)
    // ---------------------------------------------------------------

    public static void StyleButton(Button btn, ButtonType type)
    {
        if (btn == null) return;
        var img = btn.GetComponent<Image>();
        if (img != null) ApplyButtonSprite(img, type);

        // Aplica fuente al texto hijo si lo hay
        var tmp = btn.GetComponentInChildren<TextMeshProUGUI>();
        if (tmp != null && T?.fontBody != null) tmp.font = T.fontBody;
    }

    private static GameObject CreateSliderPart(Transform parent, string name,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        var go   = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;
        return go;
    }
}
