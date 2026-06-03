using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Controla toda la UI del juego.
/// Se suscribe a los eventos del XPSystem, PlayerHealth y UpgradeSystem
/// para actualizar la pantalla sin hacer polling en Update.
/// </summary>
public class HUDController : MonoBehaviour
{
    // ---------------------------------------------------------------
    // Inspector � HUD
    // ---------------------------------------------------------------
    [Header("HUD")]
    [SerializeField] private Slider _healthBar;
    [SerializeField] private Slider _xpBar;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _timeText;

    [Header("Upgrade Panel")]
    [SerializeField] private GameObject _upgradePanel;
    [SerializeField] private Button[] _upgradeCards;           // los 3 botones
    [SerializeField] private UpgradeCardUI[] _upgradeCardUIs;  // UI de cada tarjeta

    // ---------------------------------------------------------------
    // Referencias
    // ---------------------------------------------------------------
    private PlayerHealth _playerHealth;
    private XPSystem _xpSystem;
    private UpgradeSystem _upgradeSystem;

    // Guardamos las opciones actuales para aplicar al clickear
    private List<UpgradeDataSO> _currentOptions;

    // ---------------------------------------------------------------
    // Unity Lifecycle
    // ---------------------------------------------------------------

    private void Start()
    {
        // Buscamos los sistemas en el Player
        GameObject player = GameObject.FindWithTag(GameConstants.TAG_PLAYER);
        if (player == null) return;

        _playerHealth = player.GetComponent<PlayerHealth>();
        _xpSystem = player.GetComponent<XPSystem>();
        _upgradeSystem = player.GetComponent<UpgradeSystem>();

        // Suscribimos a los eventos
        _playerHealth.OnHealthChanged += UpdateHealthBar;
        _xpSystem.OnXPChanged += UpdateXPBar;
        _xpSystem.OnLevelUp += UpdateLevelText;
        _upgradeSystem.OnUpgradeOptionsReady += ShowUpgradePanel;
        WeaponManager.OnWeaponEvolved += ShowEvolutionNotification;

        // Configuramos los botones de upgrade
        for (int i = 0; i < _upgradeCards.Length; i++)
        {
            int index = i; // capturamos el �ndice para el closure
            _upgradeCards[i].onClick.AddListener(() => OnUpgradeCardClicked(index));
        }

        // Estado inicial
        UpdateHealthBar(_playerHealth.CurrentHealth, _playerHealth.MaxHealth);
    }

    private void OnDestroy()
    {
        if (_playerHealth != null) _playerHealth.OnHealthChanged -= UpdateHealthBar;
        if (_xpSystem != null) _xpSystem.OnXPChanged -= UpdateXPBar;
        if (_xpSystem != null) _xpSystem.OnLevelUp -= UpdateLevelText;
        if (_upgradeSystem != null) _upgradeSystem.OnUpgradeOptionsReady -= ShowUpgradePanel;
        WeaponManager.OnWeaponEvolved -= ShowEvolutionNotification;
    }

    private void Update()
    {
        // El tiempo s� lo actualizamos en Update porque cambia constantemente
        if (GameManager.Instance.CurrentState == GameManager.GameState.Playing)
        {
            _timeText.text = GameManager.Instance.GetFormattedTime();
        }
    }

    // ---------------------------------------------------------------
    // Actualizar HUD
    // ---------------------------------------------------------------

    private void UpdateHealthBar(float current, float max)
    {
        _healthBar.maxValue = max;
        _healthBar.value = current;
    }

    private void UpdateXPBar(float current, float max)
    {
        _xpBar.maxValue = max;
        _xpBar.value = current;
    }

    private void UpdateLevelText(int level)
    {
        _levelText.text = $"Nivel {level}";
    }

    // ---------------------------------------------------------------
    // Panel de Upgrades
    // ---------------------------------------------------------------

    private void ShowUpgradePanel(List<UpgradeDataSO> options)
    {
        _currentOptions = options;
        _upgradePanel.SetActive(true);

        // Actualizamos el contenido de cada tarjeta
        for (int i = 0; i < _upgradeCards.Length; i++)
        {
            if (i < options.Count)
            {
                _upgradeCardUIs[i].Setup(options[i]);
                _upgradeCards[i].gameObject.SetActive(true);
            }
            else
            {
                _upgradeCards[i].gameObject.SetActive(false);
            }
        }
    }

    private void OnUpgradeCardClicked(int index)
    {
        if (_currentOptions == null || index >= _currentOptions.Count) return;

        _upgradeSystem.ApplyUpgrade(_currentOptions[index]);
        _upgradePanel.SetActive(false);
    }

    // ---------------------------------------------------------------
    // Notificación de evolución
    // ---------------------------------------------------------------

    private void ShowEvolutionNotification(string weaponName)
    {
        StartCoroutine(EvolutionRoutine(weaponName));
    }

    private System.Collections.IEnumerator EvolutionRoutine(string weaponName)
    {
        // Crear panel de notificación procedural
        var canvas = GetComponent<Canvas>() ?? FindObjectOfType<Canvas>();
        if (canvas == null) yield break;

        var go = new GameObject("EvolutionNotification");
        go.transform.SetParent(canvas.transform, false);

        // Fondo semitransparente
        var img      = go.AddComponent<UnityEngine.UI.Image>();
        img.color    = new Color(0.05f, 0f, 0.15f, 0.85f);
        var rt       = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.2f, 0.55f);
        rt.anchorMax = new Vector2(0.8f, 0.72f);
        rt.offsetMin = rt.offsetMax = Vector2.zero;

        // Texto
        var textGO = new GameObject("Text");
        textGO.transform.SetParent(go.transform, false);
        var tmp         = textGO.AddComponent<TMPro.TextMeshProUGUI>();
        tmp.text        = $"<b>¡EVOLUCIÓN!</b>\n{weaponName}";
        tmp.alignment   = TMPro.TextAlignmentOptions.Center;
        tmp.fontSize    = 28;
        tmp.color       = new Color(1f, 0.9f, 0.2f);
        var trt         = textGO.GetComponent<RectTransform>();
        trt.anchorMin   = Vector2.zero;
        trt.anchorMax   = Vector2.one;
        trt.offsetMin   = trt.offsetMax = Vector2.zero;

        // Animación: fade in → hold → fade out
        float elapsed = 0f, total = 2.5f, fadeTime = 0.4f;
        while (elapsed < total)
        {
            float t     = elapsed / total;
            float alpha = elapsed < fadeTime
                ? elapsed / fadeTime
                : elapsed > total - fadeTime
                    ? (total - elapsed) / fadeTime
                    : 1f;

            img.color = new Color(0.05f, 0f, 0.15f, 0.85f * alpha);
            tmp.color = new Color(1f, 0.9f, 0.2f, alpha);

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        Destroy(go);
    }
}