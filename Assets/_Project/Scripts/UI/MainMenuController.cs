using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Controla el men principal.
/// Maneja la navegacin entre escenas y muestra las estadsticas guardadas.
/// </summary>
public class MainMenuController : MonoBehaviour
{
    // ---------------------------------------------------------------
    // Inspector
    // ---------------------------------------------------------------
    [Header("Botones")]
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _optionsButton;

    [Header("Stats")]
    [SerializeField] private TextMeshProUGUI _bestTimeText;
    [SerializeField] private TextMeshProUGUI _bestLevelText;

    [Header("Opciones")]
    [SerializeField] private OptionsMenuController _optionsMenu;

    [Header("Tienda Meta")]
    [SerializeField] private MetaShopController  _metaShop;
    [SerializeField] private Button              _shopButton;
    [SerializeField] private TextMeshProUGUI     _coinsDisplay;

    [Header("Animacion")]
    [SerializeField] private RectTransform _titlePanel;

    // ---------------------------------------------------------------
    // Privados
    // ---------------------------------------------------------------
    private float _floatTimer;
    private Vector2 _titleStartPos;

    // ---------------------------------------------------------------
    // Unity Lifecycle
    // ---------------------------------------------------------------

    private void Start()
    {
        // Aplica sprites Kenney a botones del inspector
        UIFactory.StyleButton(_playButton,    UIFactory.ButtonType.Primary);
        UIFactory.StyleButton(_optionsButton, UIFactory.ButtonType.Secondary);
        UIFactory.StyleButton(_shopButton,    UIFactory.ButtonType.Secondary);

        _playButton.onClick.AddListener(OnPlayClicked);
        _optionsButton.onClick.AddListener(OnOptionsClicked);
        _shopButton?.onClick.AddListener(() => _metaShop?.Show());

        if (_coinsDisplay != null)
            _coinsDisplay.text = $"MONEDAS: {MetaProgression.Coins}";

        _titleStartPos = _titlePanel.anchoredPosition;

        LoadBestStats();
    }

    private void Update()
    {
        AnimateTitle();
    }

    // ---------------------------------------------------------------
    // Animacion del titulo
    // ---------------------------------------------------------------

    private void AnimateTitle()
    {
        _floatTimer += Time.deltaTime;
        float offsetY = Mathf.Sin(_floatTimer * 1.5f) * 12f;
        _titlePanel.anchoredPosition = _titleStartPos + new Vector2(0, offsetY);
    }

    // ---------------------------------------------------------------
    // Estadisticas guardadas
    // ---------------------------------------------------------------

    private void LoadBestStats()
    {
        float bestTime = PlayerPrefs.GetFloat("BestTime", 0f);
        int bestLevel = PlayerPrefs.GetInt("BestLevel", 1);

        int minutes = Mathf.FloorToInt(bestTime / 60f);
        int seconds = Mathf.FloorToInt(bestTime % 60f);

        _bestTimeText.text = $"MEJOR TIEMPO\n{minutes:00}:{seconds:00}";
        _bestLevelText.text = $"NIVEL MAX\n{bestLevel}";
    }

    // ---------------------------------------------------------------
    // Botones
    // ---------------------------------------------------------------

    private void OnPlayClicked()
    {
        SceneManager.LoadScene("GameScene");
    }

    private void OnOptionsClicked()
    {
        _optionsMenu?.Show();
    }
}
