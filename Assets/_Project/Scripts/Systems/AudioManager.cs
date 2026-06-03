using UnityEngine;

/// <summary>
/// Gestiona toda la audio del juego.
/// Colócalo en la escena y asigna los clips desde el Inspector.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Música")]
    [SerializeField] private AudioClip _musicBackground;
    [Range(0f, 1f)]
    [SerializeField] private float _musicVolume = 0.4f;

    [Header("SFX")]
    [SerializeField] private AudioClip _sfxHit;
    [SerializeField] private AudioClip _sfxDeath;
    [SerializeField] private AudioClip _sfxBossSpawn;
    [SerializeField] private AudioClip _sfxGameOver;
    [SerializeField] private AudioClip _sfxLevelUp;
    [Range(0f, 1f)]
    [SerializeField] private float _sfxVolume = 0.8f;

    private AudioSource _musicSource;
    private AudioSource _sfxSource;

    // Limita frecuencia del sonido de hit para no saturar
    private float _hitCooldown = 0f;
    private const float HitInterval = 0.08f;

    // ---------------------------------------------------------------
    // Unity Lifecycle
    // ---------------------------------------------------------------

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;

        // Cargar volúmenes guardados (si existen)
        _musicVolume = PlayerPrefs.GetFloat(OptionsMenuController.KeyMusic, _musicVolume);
        _sfxVolume   = PlayerPrefs.GetFloat(OptionsMenuController.KeySFX,   _sfxVolume);

        _musicSource             = gameObject.AddComponent<AudioSource>();
        _musicSource.loop        = true;
        _musicSource.volume      = _musicVolume;
        _musicSource.playOnAwake = false;

        _sfxSource             = gameObject.AddComponent<AudioSource>();
        _sfxSource.loop        = false;
        _sfxSource.volume      = _sfxVolume;
        _sfxSource.playOnAwake = false;
    }

    // ---------------------------------------------------------------
    // Control de volumen en tiempo real
    // ---------------------------------------------------------------

    public void SetMusicVolume(float volume)
    {
        _musicVolume = volume;
        _musicSource.volume = volume;
    }

    public void SetSFXVolume(float volume)
    {
        _sfxVolume = volume;
        _sfxSource.volume = volume;
    }

    private void OnEnable()
    {
        EnemyHealth.OnAnyEnemyHit     += PlayHit;
        PlayerHealth.OnPlayerDied     += PlayDeath;
        EnemySpawner.OnBossSpawned    += PlayBossSpawn;
        UpgradeSystem.OnUpgradeApplied += PlayLevelUp;
        GameManager.OnGameOverStatic  += PlayGameOver;
    }

    private void OnDisable()
    {
        EnemyHealth.OnAnyEnemyHit     -= PlayHit;
        PlayerHealth.OnPlayerDied     -= PlayDeath;
        EnemySpawner.OnBossSpawned    -= PlayBossSpawn;
        UpgradeSystem.OnUpgradeApplied -= PlayLevelUp;
        GameManager.OnGameOverStatic  -= PlayGameOver;
    }

    private void Start()
    {
        if (_musicBackground != null)
        {
            _musicSource.clip = _musicBackground;
            _musicSource.Play();
        }
    }

    private void Update()
    {
        if (_hitCooldown > 0f)
            _hitCooldown -= Time.deltaTime;
    }

    // ---------------------------------------------------------------
    // Playback
    // ---------------------------------------------------------------

    private void PlayHit()
    {
        if (_hitCooldown > 0f) return;
        PlaySFX(_sfxHit);
        _hitCooldown = HitInterval;
    }

    private void PlayDeath()         => PlaySFX(_sfxDeath);
    private void PlayBossSpawn(int _) => PlaySFX(_sfxBossSpawn);
    private void PlayLevelUp()       => PlaySFX(_sfxLevelUp);
    private void PlayGameOver()      => PlaySFX(_sfxGameOver);

    private void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        _sfxSource.PlayOneShot(clip, _sfxVolume);
    }
}
