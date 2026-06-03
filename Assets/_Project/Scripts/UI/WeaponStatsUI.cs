using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Se auto-inicializa al cargar la escena.
/// Crea en runtime dos elementos de UI sobre el Canvas existente:
///   1) Panel de stats de arma (esquina inferior-izquierda).
///   2) Anuncio de oleada centrado en pantalla con fade-out.
/// No necesita estar en la escena: usa [RuntimeInitializeOnLoadMethod].
/// </summary>
public class WeaponStatsUI : MonoBehaviour
{
    // ---------------------------------------------------------------
    // Auto-init
    // ---------------------------------------------------------------

    // Ya no se auto-crea: el componente está en el Canvas de la escena.

    // ---------------------------------------------------------------
    // Campos privados
    // ---------------------------------------------------------------

    private TextMeshProUGUI _statsTMP;
    private TextMeshProUGUI _waveTMP;
    private AutoAttack      _autoAttack;
    private Coroutine       _fadeCoroutine;

    // ---------------------------------------------------------------
    // Unity Lifecycle
    // ---------------------------------------------------------------

    private void Start()
    {
        Canvas canvas = GetComponent<Canvas>();
        if (canvas == null) canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            Debug.LogWarning("[WeaponStatsUI] No se encontró un Canvas. El componente se desactiva.");
            enabled = false;
            return;
        }

        CreateStatsPanel(canvas);
        CreateWaveAnnouncement(canvas);
        CacheAutoAttack();
        SubscribeEvents();
        UpdateStats(); // poblar con los valores iniciales
    }

    private void OnDestroy()
    {
        UnsubscribeEvents();
    }

    // ---------------------------------------------------------------
    // Creación de UI
    // ---------------------------------------------------------------

    private void CreateStatsPanel(Canvas canvas)
    {
        // Panel de fondo
        var panelGO = new GameObject("StatsPanel",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panelGO.transform.SetParent(canvas.transform, false);

        var panelRT = panelGO.GetComponent<RectTransform>();
        panelRT.anchorMin        = new Vector2(1f, 0f);
        panelRT.anchorMax        = new Vector2(1f, 0f);
        panelRT.pivot            = new Vector2(1f, 0f);
        panelRT.anchoredPosition = new Vector2(-14f, 14f);
        panelRT.sizeDelta        = new Vector2(200f, 60f);

        panelGO.GetComponent<Image>().color = new Color(0.05f, 0.05f, 0.15f, 0.85f);

        // Texto dentro del panel
        var textGO = new GameObject("StatsText",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textGO.transform.SetParent(panelGO.transform, false);

        var textRT = textGO.GetComponent<RectTransform>();
        textRT.anchorMin  = Vector2.zero;
        textRT.anchorMax  = Vector2.one;
        textRT.offsetMin  = new Vector2(8, 4);
        textRT.offsetMax  = new Vector2(-8, -4);

        _statsTMP           = textGO.GetComponent<TextMeshProUGUI>();
        _statsTMP.fontSize  = 14;
        _statsTMP.color     = Color.white;
        _statsTMP.alignment = TextAlignmentOptions.MidlineRight;
        _statsTMP.text      = "Cargando stats...";
    }

    private void CreateWaveAnnouncement(Canvas canvas)
    {
        var waveGO = new GameObject("WaveAnnouncement",
            typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        waveGO.transform.SetParent(canvas.transform, false);

        var waveRT = waveGO.GetComponent<RectTransform>();
        waveRT.anchorMin        = new Vector2(0.5f, 0.5f);
        waveRT.anchorMax        = new Vector2(0.5f, 0.5f);
        waveRT.pivot            = new Vector2(0.5f, 0.5f);
        waveRT.anchoredPosition = new Vector2(0, 60);
        waveRT.sizeDelta        = new Vector2(500, 80);

        _waveTMP            = waveGO.GetComponent<TextMeshProUGUI>();
        _waveTMP.fontSize   = 52;
        _waveTMP.fontStyle  = FontStyles.Bold;
        _waveTMP.color      = new Color(1f, 0.9f, 0.2f, 0f); // empieza transparente
        _waveTMP.alignment  = TextAlignmentOptions.Center;

        waveGO.SetActive(false);
    }

    // ---------------------------------------------------------------
    // Eventos
    // ---------------------------------------------------------------

    private void SubscribeEvents()
    {
        AutoAttack.OnStatsChanged     += UpdateStats;
        EnemySpawner.OnWaveStarted    += ShowWaveStart;
        EnemySpawner.OnWaveBreak      += ShowWaveBreak;
        EnemySpawner.OnBossSpawned    += ShowBossWarning;
        EnemyHealth.OnAnyEnemyDied    += UpdateStats;
    }

    private void UnsubscribeEvents()
    {
        AutoAttack.OnStatsChanged     -= UpdateStats;
        EnemySpawner.OnWaveStarted    -= ShowWaveStart;
        EnemySpawner.OnWaveBreak      -= ShowWaveBreak;
        EnemySpawner.OnBossSpawned    -= ShowBossWarning;
        EnemyHealth.OnAnyEnemyDied    -= UpdateStats;
    }

    // ---------------------------------------------------------------
    // Actualización de stats
    // ---------------------------------------------------------------

    private void CacheAutoAttack()
    {
        GameObject player = GameObject.FindWithTag(GameConstants.TAG_PLAYER);
        if (player != null)
            _autoAttack = player.GetComponent<AutoAttack>();
    }

    private void UpdateStats()
    {
        if (_autoAttack == null)
            CacheAutoAttack();

        if (_statsTMP == null) return;

        if (_autoAttack != null)
        {
            int  kills    = EnemySpawner.KillCount;
            int  perBoss  = EnemySpawner.KillsPerBoss > 0 ? EnemySpawner.KillsPerBoss : 10;
            int  next     = perBoss - (kills % perBoss);

            _statsTMP.text = $"DMG: {_autoAttack.Damage:F0}   CD: {_autoAttack.Interval:F1}s   x{_autoAttack.ProjectileCount}\n" +
                             $"Kills: {kills}   Jefe en: {next}";
        }
        else
        {
            _statsTMP.text = "—";
        }
    }

    // ---------------------------------------------------------------
    // Anuncios de oleada
    // ---------------------------------------------------------------

    private void ShowWaveStart(int wave)
    {
        ShowAnnouncement($"OLEADA {wave}");
    }

    private void ShowWaveBreak(int wave)
    {
        ShowAnnouncement($"OLEADA {wave} COMPLETA");
    }

    private void ShowBossWarning(int n)
    {
        ShowAnnouncement($"JEFE #{n} ENTRANTE!", new Color(1f, 0.2f, 0.2f, 1f));
    }

    private void ShowAnnouncement(string message, Color color = default)
    {
        if (_waveTMP == null) return;

        // Default to yellow when no color is supplied
        if (color == default)
            color = new Color(1f, 0.9f, 0.2f, 1f);

        if (_fadeCoroutine != null)
            StopCoroutine(_fadeCoroutine);

        _fadeCoroutine = StartCoroutine(FadeAnnouncement(message, color));
    }

    // ---------------------------------------------------------------
    // Coroutine de fade
    // ---------------------------------------------------------------

    private IEnumerator FadeAnnouncement(string message, Color color)
    {
        // Activar y mostrar a alpha 1
        _waveTMP.gameObject.SetActive(true);
        _waveTMP.text  = message;
        _waveTMP.color = new Color(color.r, color.g, color.b, 1f);

        // Esperar 1 segundo visible
        yield return new WaitForSeconds(1f);

        // Desvanecer durante 1 segundo
        float elapsed  = 0f;
        float duration = 1f;
        Color baseColor = _waveTMP.color;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
            _waveTMP.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
            yield return null;
        }

        // Ocultar al terminar
        _waveTMP.color = new Color(baseColor.r, baseColor.g, baseColor.b, 0f);
        _waveTMP.gameObject.SetActive(false);
        _fadeCoroutine = null;
    }
}
