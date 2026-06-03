using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Barra de vida del boss con porcentaje y fase de rabia (bajo 25% HP).
/// </summary>
public class BossHealthBarUI : MonoBehaviour
{
    private static readonly Color ColorNormal = new Color(0.85f, 0.1f, 0.1f, 1f);
    private static readonly Color ColorRage   = new Color(1f, 0.45f, 0f, 1f);
    private const float RageThreshold = 0.25f;

    private GameObject      _barRoot;
    private RectTransform   _fillRT;
    private Image           _fillImage;
    private TextMeshProUGUI _nameLabel;
    private TextMeshProUGUI _percentLabel;
    private EnemyHealth     _bossHealth;
    private float           _maxHealth;
    private bool            _inRage;
    private Coroutine       _pulseCoroutine;

    private void Start()
    {
        Canvas canvas = GetComponent<Canvas>() ?? GetComponentInParent<Canvas>();
        if (canvas == null) { enabled = false; return; }

        BuildUI(canvas);
        _barRoot.SetActive(false);

        EnemySpawner.OnBossHealthSpawned += OnBossSpawned;
    }

    private void OnDestroy()
    {
        EnemySpawner.OnBossHealthSpawned -= OnBossSpawned;
        UnsubscribeBoss();
    }

    private void Update()
    {
        if (_bossHealth == null || _fillRT == null) return;

        float fraction = Mathf.Clamp01(_bossHealth.CurrentHealth / _maxHealth);
        _fillRT.anchorMax = new Vector2(fraction, 1f);

        // Porcentaje
        _percentLabel.text = $"{Mathf.CeilToInt(fraction * 100f)}%";

        // Fase de rabia
        if (!_inRage && fraction <= RageThreshold)
            EnterRage();
    }

    // ---------------------------------------------------------------
    // Eventos
    // ---------------------------------------------------------------

    private void OnBossSpawned(EnemyHealth bossHealth)
    {
        UnsubscribeBoss();
        _bossHealth = bossHealth;
        _maxHealth  = bossHealth.MaxHealth;
        _bossHealth.OnDeath += OnBossDied;

        _fillRT.anchorMax  = Vector2.one;
        _fillImage.color   = ColorNormal;
        _inRage            = false;
        _nameLabel.text    = GetBossName(bossHealth);
        _percentLabel.text = "100%";
        _barRoot.SetActive(true);
    }

    private void OnBossDied(Vector2 _)
    {
        if (_pulseCoroutine != null) StopCoroutine(_pulseCoroutine);
        _barRoot.SetActive(false);
        UnsubscribeBoss();
    }

    private void UnsubscribeBoss()
    {
        if (_bossHealth != null)
        {
            _bossHealth.OnDeath -= OnBossDied;
            _bossHealth = null;
        }
        _inRage = false;
    }

    // ---------------------------------------------------------------
    // Fase de rabia
    // ---------------------------------------------------------------

    private void EnterRage()
    {
        _inRage = true;
        _nameLabel.text = $"{_nameLabel.text} <color=orange>!!FURIA!!</color>";
        _pulseCoroutine = StartCoroutine(RagePulse());
    }

    private IEnumerator RagePulse()
    {
        while (true)
        {
            float t = Mathf.PingPong(Time.unscaledTime * 3f, 1f);
            _fillImage.color = Color.Lerp(ColorRage, Color.yellow, t);
            yield return null;
        }
    }

    // ---------------------------------------------------------------
    // Helpers
    // ---------------------------------------------------------------

    private string GetBossName(EnemyHealth health)
    {
        if (health.GetComponent<RangedBoss>()   != null) return "CAZADOR";
        if (health.GetComponent<SummonerBoss>() != null) return "INVOCADOR";
        return "JEFE";
    }

    // ---------------------------------------------------------------
    // Construcción de UI
    // ---------------------------------------------------------------

    private void BuildUI(Canvas canvas)
    {
        // Fondo
        _barRoot = new GameObject("BossHealthBar", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        _barRoot.transform.SetParent(canvas.transform, false);

        var rootRT = _barRoot.GetComponent<RectTransform>();
        rootRT.anchorMin        = new Vector2(0.2f, 1f);
        rootRT.anchorMax        = new Vector2(0.8f, 1f);
        rootRT.pivot            = new Vector2(0.5f, 1f);
        rootRT.anchoredPosition = new Vector2(0f, -40f);
        rootRT.sizeDelta        = new Vector2(0f, 26f);
        _barRoot.GetComponent<Image>().color = new Color(0.08f, 0.04f, 0.04f, 0.92f);

        // Fill area
        var fillArea   = new GameObject("FillArea", typeof(RectTransform));
        fillArea.transform.SetParent(_barRoot.transform, false);
        var fillAreaRT = fillArea.GetComponent<RectTransform>();
        fillAreaRT.anchorMin = Vector2.zero;
        fillAreaRT.anchorMax = Vector2.one;
        fillAreaRT.offsetMin = new Vector2(3f, 3f);
        fillAreaRT.offsetMax = new Vector2(-3f, -3f);

        // Fill
        var fillGO = new GameObject("Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        fillGO.transform.SetParent(fillArea.transform, false);
        _fillRT           = fillGO.GetComponent<RectTransform>();
        _fillRT.anchorMin = Vector2.zero;
        _fillRT.anchorMax = Vector2.one;
        _fillRT.offsetMin = Vector2.zero;
        _fillRT.offsetMax = Vector2.zero;
        _fillImage        = fillGO.GetComponent<Image>();
        _fillImage.color  = ColorNormal;

        // Nombre del jefe (encima de la barra)
        _nameLabel = CreateLabel(canvas.transform, "BossName",
            new Vector2(0.2f, 1f), new Vector2(0.8f, 1f),
            new Vector2(0f, -20f), new Vector2(0f, 18f),
            "JEFE", 13, new Color(1f, 0.6f, 0.6f));

        // Porcentaje (dentro de la barra)
        _percentLabel = CreateLabel(_barRoot.transform, "BossPercent",
            Vector2.zero, Vector2.one,
            Vector2.zero, Vector2.zero,
            "100%", 11, Color.white);
    }

    private TextMeshProUGUI CreateLabel(Transform parent, string name,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta,
        string text, float fontSize, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin        = anchorMin;
        rt.anchorMax        = anchorMax;
        rt.pivot            = new Vector2(0.5f, 1f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta        = sizeDelta;
        var tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text      = text;
        tmp.fontSize  = fontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color     = color;
        var font = UITheme.Instance?.fontBody;
        if (font != null) tmp.font = font;
        return tmp;
    }
}
