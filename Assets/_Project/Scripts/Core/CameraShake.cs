using System.Collections;
using UnityEngine;

/// <summary>
/// Añadí este componente a la cámara principal.
/// Se suscribe a eventos del juego y agita la cámara automáticamente.
/// </summary>
public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    [Header("Shake presets")]
    [SerializeField] private float _damageMagnitude  = 0.12f;
    [SerializeField] private float _damageDuration   = 0.15f;
    [SerializeField] private float _bossMagnitude    = 0.35f;
    [SerializeField] private float _bossDuration     = 0.4f;

    private Vector3   _originPos;
    private Coroutine _shakeCoroutine;

    // ---------------------------------------------------------------
    // Unity Lifecycle
    // ---------------------------------------------------------------

    private void Awake()
    {
        if (Instance != null) { Destroy(this); return; }
        Instance = this;
        _originPos = transform.localPosition;
    }

    private void OnEnable()
    {
        PlayerHealth.OnPlayerHit      += OnPlayerHit;
        PlayerHealth.OnPlayerDied     += OnPlayerDied;
        EnemySpawner.OnBossSpawned    += OnBossSpawned;
    }

    private void OnDisable()
    {
        PlayerHealth.OnPlayerHit      -= OnPlayerHit;
        PlayerHealth.OnPlayerDied     -= OnPlayerDied;
        EnemySpawner.OnBossSpawned    -= OnBossSpawned;
    }

    // ---------------------------------------------------------------
    // API pública
    // ---------------------------------------------------------------

    public void Shake(float magnitude, float duration)
    {
        if (_shakeCoroutine != null)
            StopCoroutine(_shakeCoroutine);
        _shakeCoroutine = StartCoroutine(ShakeRoutine(magnitude, duration));
    }

    // ---------------------------------------------------------------
    // Handlers de eventos
    // ---------------------------------------------------------------

    private void OnPlayerHit()                 => Shake(_damageMagnitude, _damageDuration);
    private void OnPlayerDied()                => Shake(_bossMagnitude,   _bossDuration);
    private void OnBossSpawned(int _)          => Shake(_bossMagnitude,   _bossDuration);

    // ---------------------------------------------------------------
    // Coroutine
    // ---------------------------------------------------------------

    private IEnumerator ShakeRoutine(float magnitude, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float strength = Mathf.Lerp(magnitude, 0f, elapsed / duration);
            transform.localPosition = _originPos + (Vector3)Random.insideUnitCircle * strength;
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = _originPos;
        _shakeCoroutine = null;
    }
}
