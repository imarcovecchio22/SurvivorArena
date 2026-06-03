using UnityEngine;

/// <summary>
/// Spawnea enemigos periódicamente alrededor del jugador.
/// Gestiona oleadas con duración fija y descansos entre ellas.
/// La dificultad escala por número de oleada: más enemigos y menor intervalo.
/// Cada _killsPerBoss muertes de enemigo, spawnea un jefe.
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject[] _enemyPrefabs;

    [Header("Spawn Settings")]
    [SerializeField] private float _spawnInterval    = 1.5f;
    [SerializeField] private float _minSpawnInterval = 0.2f;
    [SerializeField] private float _spawnMargin      = 0.5f;

    [Header("Spawn en grupo")]
    [SerializeField] private int _spawnGroupSize = 1;

    [Header("Wave System")]
    [SerializeField] private float _waveDuration  = 40f; // segundos por oleada
    [SerializeField] private float _breakDuration = 5f;  // descanso entre oleadas

    [Header("Boss")]
    [SerializeField] private GameObject[] _bossPrefabs;   // asignar los 3 prefabs de jefe
    [SerializeField] private int          _killsPerBoss = 10;

    [Header("References")]
    [SerializeField] private Transform _enemyContainer;

    // --- Eventos estáticos para la UI ---
    public static event System.Action<int>         OnWaveStarted;   // número de oleada que comienza
    public static event System.Action<int>         OnWaveBreak;     // número de oleada recién completada
    public static event System.Action<int>         OnBossSpawned;   // boss number
    public static event System.Action<EnemyHealth> OnBossHealthSpawned; // referencia al HP del boss

    // --- Estado de oleada ---
    private int   _waveNumber = 0;
    private float _waveTimer  = 0f;
    private bool  _onBreak    = false;
    private float _breakTimer = 0f;

    // --- Spawn ---
    private Transform _playerTransform;
    private Camera    _camera;
    private float     _timer;
    private float     _currentInterval;

    // --- Boss tracking ---
    private int  _killCount  = 0;
    private bool _bossAlive  = false;
    public static int KillCount      { get; private set; }
    public static int KillsPerBoss   { get; private set; }

    // ---------------------------------------------------------------
    // Unity Lifecycle
    // ---------------------------------------------------------------

    private void Start()
    {
        _camera = Camera.main;
        if (_camera == null)
            _camera = FindObjectOfType<Camera>();

        GameObject player = GameObject.FindWithTag(GameConstants.TAG_PLAYER);
        if (player != null)
        {
            _playerTransform = player.transform;
        }
        else
        {
            enabled = false;
            return;
        }

        // Nos desuscribimos primero para evitar doble suscripción si la escena se recarga
        EnemyHealth.OnAnyEnemyDied -= OnEnemyKilled;
        EnemyHealth.OnAnyEnemyDied += OnEnemyKilled;

        _killCount   = 0;
        KillCount    = 0;
        KillsPerBoss = _killsPerBoss;
        _timer = 0f;
        StartWave(1);
    }

    private void OnDestroy()
    {
        EnemyHealth.OnAnyEnemyDied -= OnEnemyKilled;
    }

    private void Update()
    {
        if (_playerTransform == null) return;
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;

        // --- Fase de descanso ---
        if (_onBreak)
        {
            _breakTimer += Time.deltaTime;
            if (_breakTimer >= _breakDuration)
                StartWave(_waveNumber + 1);
            return;
        }

        // --- Fase activa de oleada ---
        _waveTimer += Time.deltaTime;
        if (_waveTimer >= _waveDuration)
        {
            _onBreak    = true;
            _breakTimer = 0f;
            OnWaveBreak?.Invoke(_waveNumber);
            Debug.Log($"[EnemySpawner] Oleada {_waveNumber} completada. Descanso de {_breakDuration}s.");
            return;
        }

        // --- Lógica de spawn ---
        _timer += Time.deltaTime;
        if (_timer >= _currentInterval)
        {
            for (int i = 0; i < _spawnGroupSize; i++)
                SpawnEnemy();
            _timer = 0f;
        }
    }

    // ---------------------------------------------------------------
    // Wave management
    // ---------------------------------------------------------------

    private void StartWave(int waveNum)
    {
        _waveNumber  = waveNum;
        _onBreak     = false;
        _waveTimer   = 0f;

        // Dificultad: intervalo y tamaño de grupo escalan con la oleada
        _currentInterval = Mathf.Max(_minSpawnInterval, _spawnInterval - (waveNum - 1) * 0.15f);
        _spawnGroupSize  = 1 + (waveNum - 1) / 2;

        OnWaveStarted?.Invoke(waveNum);
        Debug.Log($"[EnemySpawner] Oleada {waveNum} iniciada. Intervalo: {_currentInterval:F2}s  Grupo: {_spawnGroupSize}");
    }

    // ---------------------------------------------------------------
    // Boss spawning
    // ---------------------------------------------------------------

    private void OnEnemyKilled()
    {
        _killCount++;
        KillCount = _killCount;
        if (_killCount % _killsPerBoss == 0)
        {
            if (_bossPrefabs == null || _bossPrefabs.Length == 0)
                Debug.LogError($"[EnemySpawner] {_killCount} kills alcanzados pero _bossPrefabs está vacío.");
            else if (_bossAlive)
                Debug.Log("[EnemySpawner] Boss ya vivo, spawn bloqueado.");
            else
                SpawnBoss();
        }
    }

    private void SpawnBoss()
    {
        if (_bossPrefabs == null || _bossPrefabs.Length == 0)
        {
            Debug.LogError("[EnemySpawner] _bossPrefabs está vacío.");
            return;
        }

        int bossNumber = _killCount / _killsPerBoss;

        // Rotar entre tipos de jefe: 1º melee, 2º ranged, 3º summoner, etc.
        var prefab = _bossPrefabs[(bossNumber - 1) % _bossPrefabs.Length];
        if (prefab == null) return;

        Vector2 pos = GetSpawnPosition();
        var bossGO  = Instantiate(prefab, pos, Quaternion.identity, _enemyContainer);
        _bossAlive  = true;
        OnBossSpawned?.Invoke(bossNumber);

        var bossHealth = bossGO.GetComponent<EnemyHealth>();
        if (bossHealth != null)
        {
            bossHealth.OnDeath += _ => _bossAlive = false;
            OnBossHealthSpawned?.Invoke(bossHealth);
        }
        Debug.Log($"[EnemySpawner] Boss #{bossNumber} spawneado ({prefab.name})!");
    }

    // ---------------------------------------------------------------
    // Spawn helpers — no modificar
    // ---------------------------------------------------------------

    private void SpawnEnemy()
    {
        if (_enemyPrefabs == null || _enemyPrefabs.Length == 0) return;
        var prefab = _enemyPrefabs[Random.Range(0, _enemyPrefabs.Length)];
        if (prefab == null) return;
        Instantiate(prefab, GetSpawnPosition(), Quaternion.identity, _enemyContainer);
    }

    private Vector2 GetSpawnPosition()
    {
        float halfH = _camera.orthographicSize + _spawnMargin;
        float halfW = halfH * _camera.aspect + _spawnMargin;
        Vector2 camPos = _camera.transform.position;

        int edge = Random.Range(0, 4);
        float x, y;
        switch (edge)
        {
            case 0: x = Random.Range(-halfW, halfW); y =  halfH; break; // arriba
            case 1: x =  halfW; y = Random.Range(-halfH, halfH); break; // derecha
            case 2: x = Random.Range(-halfW, halfW); y = -halfH; break; // abajo
            default: x = -halfW; y = Random.Range(-halfH, halfH); break; // izquierda
        }

        Vector2 pos = camPos + new Vector2(x, y);

        // Clampear dentro del mapa para que los enemigos no spawneen en el void
        if (MapBounds.Instance != null)
        {
            const float inset = 1f; // margen interior para que queden sobre el tilemap
            pos.x = Mathf.Clamp(pos.x, MapBounds.Instance.Min.x + inset, MapBounds.Instance.Max.x - inset);
            pos.y = Mathf.Clamp(pos.y, MapBounds.Instance.Min.y + inset, MapBounds.Instance.Max.y - inset);
        }

        return pos;
    }
}
