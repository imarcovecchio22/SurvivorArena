using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Punto de entrada central del juego.
/// Controla el estado global: jugando, pausado, game over.
/// Implementa Singleton para acceso global sin acoplar escenas.
/// </summary>
public class GameManager : MonoBehaviour
{
    // --- Singleton ---
    public static GameManager Instance { get; private set; }

    // --- Estado del juego ---
    public enum GameState { Playing, Paused, GameOver }
    public GameState CurrentState { get; private set; }

    // --- Tiempo de supervivencia ---
    public float SurvivalTime { get; private set; }
    private bool _isTimerRunning;

    // --- Eventos (otros sistemas se suscriben en vez de hacer polling) ---
    public event System.Action        OnGameOver;
    public static event System.Action OnGameOverStatic;
    public event System.Action OnGamePaused;
    public event System.Action OnGameResumed;
    public int EnemiesKilled      { get; private set; }
    public int CoinsEarnedThisRun { get; private set; }

    // ---------------------------------------------------------------
    // Unity Lifecycle
    // ---------------------------------------------------------------

    private void Awake()
    {
        // Patr�n Singleton con persistencia entre escenas
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "GameScene")
            StartGame();
    }

    private void Start()
    {
        if (SceneManager.GetActiveScene().name == "GameScene")
            StartGame();
    }

    private void Update()
    {
        if (_isTimerRunning)
        {
            SurvivalTime += Time.deltaTime;
        }
    }

    // ---------------------------------------------------------------
    // M�todos p�blicos
    // ---------------------------------------------------------------

    public void StartGame()
    {
        CurrentState = GameState.Playing;
        SurvivalTime = 0f;
        EnemiesKilled = 0;
        _isTimerRunning = true;
        Time.timeScale = 1f;

        Debug.Log("[GameManager] Juego iniciado.");
    }

    public void PauseGame()
    {
        if (CurrentState != GameState.Playing) return;

        CurrentState = GameState.Paused;
        _isTimerRunning = false;
        Time.timeScale = 0f;

        OnGamePaused?.Invoke();
        Debug.Log("[GameManager] Juego pausado.");
    }

    public void ResumeGame()
    {
        if (CurrentState != GameState.Paused) return;

        CurrentState = GameState.Playing;
        _isTimerRunning = true;
        Time.timeScale = 1f;

        OnGameResumed?.Invoke();
        Debug.Log("[GameManager] Juego reanudado.");
    }

    public void TriggerGameOver(int currentLevel = 1)
    {
        if (CurrentState == GameState.GameOver) return;

        CurrentState = GameState.GameOver;
        _isTimerRunning = false;
        Time.timeScale = 0f;

        CoinsEarnedThisRun = MetaProgression.CalculateRunCoins(SurvivalTime, EnemiesKilled);
        MetaProgression.AwardCoins(CoinsEarnedThisRun);

        SaveBestStats(currentLevel);
        OnGameOver?.Invoke();
        OnGameOverStatic?.Invoke();

        Debug.Log($"[GameManager] Game Over. Tiempo: {SurvivalTime:F1}s");
    }

    /// <summary>
    /// Devuelve el tiempo formateado como MM:SS
    /// </summary>
    public string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(SurvivalTime / 60f);
        int seconds = Mathf.FloorToInt(SurvivalTime % 60f);
        return $"{minutes:00}:{seconds:00}";
    }

    /// <summary>
    /// Guarda el mejor tiempo y nivel si super� el r�cord anterior.
    /// </summary>
    private void SaveBestStats(int currentLevel)
    {
        float bestTime = PlayerPrefs.GetFloat("BestTime", 0f);
        int bestLevel = PlayerPrefs.GetInt("BestLevel", 1);

        if (SurvivalTime > bestTime)
            PlayerPrefs.SetFloat("BestTime", SurvivalTime);

        if (currentLevel > bestLevel)
            PlayerPrefs.SetInt("BestLevel", currentLevel);

        PlayerPrefs.Save();
    }

    public void AddEnemyKill()
    {
        EnemiesKilled++;
    }
}