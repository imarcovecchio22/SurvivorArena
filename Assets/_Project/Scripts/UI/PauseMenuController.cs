using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Menú de pausa del juego.
/// - Escape (teclado) o Back (Android) lo abre/cierra.
/// - Solo actúa si el juego está en estado Playing o si fue este menú el que lo pausó.
/// - No interfiere con la pausa del panel de upgrades.
///
/// Cómo usar: añadir este componente al Canvas en GameScene. No requiere referencias de inspector.
/// La UI se genera íntegramente en código.
/// </summary>
public class PauseMenuController : MonoBehaviour
{
    // ---------------------------------------------------------------
    // Estado
    // ---------------------------------------------------------------
    private bool      _pausedByThisMenu = false;
    private GameObject _panel;
    private TextMeshProUGUI _timeLabel;

    // ---------------------------------------------------------------
    // Unity Lifecycle
    // ---------------------------------------------------------------

    private void Awake()
    {
        BuildUI();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            HandleEscapePressed();

        // Actualiza el tiempo mostrado mientras el panel está abierto
        if (_pausedByThisMenu && _timeLabel != null && GameManager.Instance != null)
            _timeLabel.text = "Tiempo: " + GameManager.Instance.GetFormattedTime();
    }

    // ---------------------------------------------------------------
    // Lógica de pausa
    // ---------------------------------------------------------------

    private void HandleEscapePressed()
    {
        if (GameManager.Instance == null) return;

        if (GameManager.Instance.CurrentState == GameManager.GameState.Playing)
        {
            OpenPauseMenu();
        }
        else if (GameManager.Instance.CurrentState == GameManager.GameState.Paused && _pausedByThisMenu)
        {
            ClosePauseMenu();
        }
    }

    private void OpenPauseMenu()
    {
        GameManager.Instance.PauseGame();
        _pausedByThisMenu = true;
        _panel.SetActive(true);

        if (_timeLabel != null)
            _timeLabel.text = "Tiempo: " + GameManager.Instance.GetFormattedTime();
    }

    private void ClosePauseMenu()
    {
        _panel.SetActive(false);
        _pausedByThisMenu = false;
        GameManager.Instance.ResumeGame();
    }

    private void GoToMainMenu()
    {
        _pausedByThisMenu = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    // ---------------------------------------------------------------
    // Construcción de UI en código
    // ---------------------------------------------------------------

    private void BuildUI()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null) canvas = FindObjectOfType<Canvas>();

        // Overlay — se oculta inmediatamente para evitar que quede visible si hay errores
        _panel = UIFactory.CreateOverlay(canvas.transform);
        _panel.name = "PausePanel";
        _panel.SetActive(false);

        // Caja central
        var box     = UIFactory.CreateBox(_panel.transform, new Vector2(340f, 280f));
        var boxRect = box.GetComponent<RectTransform>();

        // Título
        var title = UIFactory.CreateLabel(box.transform, "PAUSA", 38, isTitle: true);
        Anchor(title, new Vector2(0.5f, 1f), new Vector2(0f, -20f), new Vector2(320f, 55f));

        // Separador
        var sep = UIFactory.CreateDivider(box.transform);
        Anchor(sep, new Vector2(0.5f, 1f), new Vector2(0f, -80f), new Vector2(280f, 2f));

        // Tiempo
        _timeLabel = UIFactory.CreateLabel(box.transform, "Tiempo: 00:00", 20);
        Anchor(_timeLabel, new Vector2(0.5f, 1f), new Vector2(0f, -108f), new Vector2(280f, 32f));

        // Botón Continuar
        var resumeBtn = UIFactory.CreateButton(box.transform, "CONTINUAR",
            UIFactory.ButtonType.Success, ClosePauseMenu);
        Anchor(resumeBtn, new Vector2(0.5f, 1f), new Vector2(0f, -155f), new Vector2(240f, 52f));

        // Botón Menú Principal
        var menuBtn = UIFactory.CreateButton(box.transform, "MENU PRINCIPAL",
            UIFactory.ButtonType.Secondary, GoToMainMenu);
        Anchor(menuBtn, new Vector2(0.5f, 1f), new Vector2(0f, -218f), new Vector2(240f, 46f));

    }

    private static void Anchor(Component c, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        var rt            = c.GetComponent<RectTransform>();
        rt.anchorMin      = anchor;
        rt.anchorMax      = anchor;
        rt.pivot          = new Vector2(0.5f, 1f);
        rt.anchoredPosition = pos;
        rt.sizeDelta      = size;
    }
}
