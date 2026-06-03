using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Panel de opciones con sliders de volumen de música y SFX.
/// Se construye proceduralmente. Llama a Show()/Hide() desde fuera.
/// </summary>
public class OptionsMenuController : MonoBehaviour
{
    // Claves PlayerPrefs
    public const string KeyMusic = "MusicVolume";
    public const string KeySFX   = "SFXVolume";

    private GameObject _panel;
    private Slider _musicSlider;
    private Slider _sfxSlider;
    private TextMeshProUGUI _musicValueLabel;
    private TextMeshProUGUI _sfxValueLabel;

    // ---------------------------------------------------------------
    // Unity Lifecycle
    // ---------------------------------------------------------------

    private void Start()
    {
        BuildUI();
    }

    // ---------------------------------------------------------------
    // API pública
    // ---------------------------------------------------------------

    public void Show() => _panel.SetActive(true);
    public void Hide() => _panel.SetActive(false);

    // ---------------------------------------------------------------
    // Construcción de UI
    // ---------------------------------------------------------------

    private void BuildUI()
    {
        _panel      = UIFactory.CreateOverlay(transform);
        _panel.name = "OptionsPanel";
        _panel.SetActive(false);

        var box = UIFactory.CreateBox(_panel.transform, new Vector2(480f, 480f));

        // Título
        var title = UIFactory.CreateLabel(box.transform, "OPCIONES", 36, isTitle: true);
        PlaceTop(title, new Vector2(0f, -20f), new Vector2(0f, 60f));

        // Sliders
        float musicVol = PlayerPrefs.GetFloat(KeyMusic, 0.4f);
        float sfxVol   = PlayerPrefs.GetFloat(KeySFX,   0.8f);

        (_musicSlider, _musicValueLabel) = CreateSliderRow(box.transform, "MUSICA", musicVol, 80f);
        (_sfxSlider,   _sfxValueLabel)   = CreateSliderRow(box.transform, "SONIDO",  sfxVol, -50f);

        // Botón volver
        var backBtn = UIFactory.CreateButton(box.transform, "VOLVER",
            UIFactory.ButtonType.Secondary, Hide);
        var backRect = backBtn.GetComponent<RectTransform>();
        backRect.anchorMin        = new Vector2(0.5f, 0f);
        backRect.anchorMax        = new Vector2(0.5f, 0f);
        backRect.pivot            = new Vector2(0.5f, 0f);
        backRect.anchoredPosition = new Vector2(0f, 36f);
        backRect.sizeDelta        = new Vector2(220f, 56f);

        // Listeners
        _musicSlider.onValueChanged.AddListener(OnMusicChanged);
        _sfxSlider.onValueChanged.AddListener(OnSFXChanged);
    }

    private (Slider, TextMeshProUGUI) CreateSliderRow(Transform parent, string label, float value, float yOffset)
    {
        var (slider, valLabel) = UIFactory.CreateSlider(parent, label, value);
        var rowRect = slider.transform.parent.GetComponent<RectTransform>();
        if (rowRect == null) rowRect = slider.GetComponent<RectTransform>();
        var row = slider.transform.parent.gameObject;
        var rr  = row.GetComponent<RectTransform>();
        rr.anchorMin        = new Vector2(0.5f, 0.5f);
        rr.anchorMax        = new Vector2(0.5f, 0.5f);
        rr.pivot            = new Vector2(0.5f, 0.5f);
        rr.anchoredPosition = new Vector2(0f, yOffset);
        rr.sizeDelta        = new Vector2(400f, 100f);
        return (slider, valLabel);
    }

    private static void PlaceTop(Component c, Vector2 pos, Vector2 size)
    {
        var rt = c.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot     = new Vector2(0.5f, 1f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    // ---------------------------------------------------------------
    // Callbacks de sliders
    // ---------------------------------------------------------------

    private void OnMusicChanged(float value)
    {
        _musicValueLabel.text = Mathf.RoundToInt(value * 100f) + "%";
        PlayerPrefs.SetFloat(KeyMusic, value);
        AudioManager.Instance?.SetMusicVolume(value);
    }

    private void OnSFXChanged(float value)
    {
        _sfxValueLabel.text = Mathf.RoundToInt(value * 100f) + "%";
        PlayerPrefs.SetFloat(KeySFX, value);
        AudioManager.Instance?.SetSFXVolume(value);
    }
}
