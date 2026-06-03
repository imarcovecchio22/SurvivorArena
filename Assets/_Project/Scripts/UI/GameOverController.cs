using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Controla la pantalla de Game Over.
/// Se suscribe al evento OnGameOver del GameManager.
/// </summary>
public class GameOverController : MonoBehaviour
{
    // ---------------------------------------------------------------
    // Inspector
    // ---------------------------------------------------------------
    [Header("Panel")]
    [SerializeField] private GameObject _gameOverPanel;

    [Header("Estad�sticas")]
    [SerializeField] private TextMeshProUGUI _timeText;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _killsText;

    [Header("Botones")]
    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _mainMenuButton;

    // ---------------------------------------------------------------
    // Referencias
    // ---------------------------------------------------------------
    private XPSystem _xpSystem;

    // ---------------------------------------------------------------
    // Unity Lifecycle
    // ---------------------------------------------------------------

    private void Start()
    {
        // Buscar XPSystem en el Player
        GameObject player = GameObject.FindWithTag(GameConstants.TAG_PLAYER);
        if (player != null)
            _xpSystem = player.GetComponent<XPSystem>();

        // Aplica sprites Kenney a botones del inspector
        UIFactory.StyleButton(_restartButton,  UIFactory.ButtonType.Primary);
        UIFactory.StyleButton(_mainMenuButton, UIFactory.ButtonType.Secondary);

        // Suscribirse al evento de Game Over
        GameManager.Instance.OnGameOver += ShowGameOver;

        // Conectar botones
        _restartButton.onClick.AddListener(OnRestartClicked);
        _mainMenuButton.onClick.AddListener(OnMainMenuClicked);

        // Panel empieza oculto
        _gameOverPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnGameOver -= ShowGameOver;
    }

    // ---------------------------------------------------------------
    // Game Over
    // ---------------------------------------------------------------

    private void ShowGameOver()
    {
        _gameOverPanel.SetActive(true);

        // Mostrar estad�sticas
        _timeText.text  = $"TIEMPO\n{GameManager.Instance.GetFormattedTime()}";
        _levelText.text = $"NIVEL\n{(_xpSystem != null ? _xpSystem.CurrentLevel : 1)}";
        _killsText.text = $"ENEMIGOS\n{GameManager.Instance.EnemiesKilled}\n<size=14><color=#FFD700>+{GameManager.Instance.CoinsEarnedThisRun} monedas</color></size>";
    }

    // ---------------------------------------------------------------
    // Botones
    // ---------------------------------------------------------------

    private void OnRestartClicked()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameScene");
    }

    private void OnMainMenuClicked()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}