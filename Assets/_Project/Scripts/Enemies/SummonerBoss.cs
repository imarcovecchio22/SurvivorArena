using System.Collections;
using UnityEngine;

/// <summary>
/// Jefe invocador: se mueve lentamente y cada cierto tiempo invoca enemigos a su alrededor.
/// Durante la invocación pulsa en morado y es invulnerable brevemente.
/// Usa el pack DuskBorne-ArchDemon (Animator con IsMoving, Attack, Hurt, Die).
/// Nota: ArchDemon no tiene Walk animation — usar Idle para movimiento en el Animator Controller.
/// </summary>
public class SummonerBoss : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float _moveSpeed = 1.2f;

    [Header("Summon")]
    [SerializeField] private GameObject[] _minionPrefabs;
    [SerializeField] private int          _minionsPerSummon = 3;
    [SerializeField] private float        _summonInterval   = 6f;
    [SerializeField] private float        _summonRadius     = 2.5f;
    [SerializeField] private float        _invulnerableTime = 1.2f;

    private Rigidbody2D    _rb;
    private Animator       _animator;
    private SpriteRenderer _sr;
    private EnemyHealth    _health;
    private Collider2D     _col;
    private Transform      _player;

    private bool  _isDead;
    private bool  _isSummoning;
    private float _summonTimer;
    private bool  _rageActivated;

    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
    private static readonly int AttackHash   = Animator.StringToHash("Attack");
    private static readonly int HurtHash     = Animator.StringToHash("Hurt");
    private static readonly int DieHash      = Animator.StringToHash("Die");

    // ---------------------------------------------------------------
    // Unity Lifecycle
    // ---------------------------------------------------------------

    private void Awake()
    {
        _rb       = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _sr       = GetComponent<SpriteRenderer>();
        _health   = GetComponent<EnemyHealth>();
        _col      = GetComponent<Collider2D>();
    }

    private void Start()
    {
        GameObject p = GameObject.FindWithTag(GameConstants.TAG_PLAYER);
        if (p != null) _player = p.transform;

        if (_health != null)
        {
            _health.OnDamageTaken += OnHurt;
            _health.OnDeath       += OnDied;
        }

        transform.localScale = Vector3.one * 1.6f;

        // Primera invocación rápida para impacto inmediato
        _summonTimer = 2f;
    }

    private void OnDestroy()
    {
        if (_health != null)
        {
            _health.OnDamageTaken -= OnHurt;
            _health.OnDeath       -= OnDied;
        }
    }

    private void FixedUpdate()
    {
        if (_isDead || _player == null || _isSummoning) return;
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;

        Vector2 dir  = ((Vector2)_player.position - (Vector2)transform.position).normalized;
        _rb.velocity = dir * _moveSpeed;
        _sr.flipX    = dir.x < 0;
        _animator?.SetBool(IsMovingHash, true);
    }

    private void Update()
    {
        if (_isDead || _isSummoning) return;
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;

        CheckRagePhase();

        _summonTimer -= Time.deltaTime;
        if (_summonTimer <= 0f)
        {
            StartCoroutine(SummonRoutine());
            _summonTimer = _summonInterval;
        }
    }

    private void CheckRagePhase()
    {
        if (_rageActivated || _health == null) return;
        if (_health.CurrentHealth / _health.MaxHealth > 0.25f) return;

        _rageActivated    = true;
        _summonInterval  *= 0.5f;
        _minionsPerSummon += 2;
        _moveSpeed        *= 1.4f;
        Debug.Log("[SummonerBoss] ¡Fase de rabia activada!");
    }

    // ---------------------------------------------------------------
    // Invocación
    // ---------------------------------------------------------------

    private IEnumerator SummonRoutine()
    {
        _isSummoning = true;
        _rb.velocity = Vector2.zero;
        _animator?.SetBool(IsMovingHash, false);
        _animator?.SetTrigger(AttackHash);

        if (_col != null) _col.enabled = false;

        yield return PulseEffect(_invulnerableTime);

        for (int i = 0; i < _minionsPerSummon; i++)
        {
            Vector2 offset   = Random.insideUnitCircle.normalized * _summonRadius;
            Vector2 spawnPos = (Vector2)transform.position + offset;

            SpawnPortalEffect(spawnPos);

            if (_minionPrefabs != null && _minionPrefabs.Length > 0)
            {
                var prefab = _minionPrefabs[Random.Range(0, _minionPrefabs.Length)];
                if (prefab != null)
                    Instantiate(prefab, spawnPos, Quaternion.identity);
            }
        }

        if (_sr != null)
        {
            _sr.color = Color.white;
            yield return new WaitForSeconds(0.15f);
        }

        if (_col != null) _col.enabled = true;
        _isSummoning = false;
    }

    // ---------------------------------------------------------------
    // Efectos visuales de invocación
    // ---------------------------------------------------------------

    private void SpawnPortalEffect(Vector2 position)
    {
        var go      = new GameObject("PortalEffect");
        go.transform.position = position;
        var sr      = go.AddComponent<SpriteRenderer>();
        sr.sprite       = CreateRingSprite();
        sr.sortingOrder = 8;
        sr.color        = new Color(0.6f, 0.1f, 1f, 1f);
        StartCoroutine(AnimatePortal(go, sr));
    }

    private IEnumerator AnimatePortal(GameObject go, SpriteRenderer sr)
    {
        float duration = 0.6f, elapsed = 0f;
        while (elapsed < duration && go != null)
        {
            float t = elapsed / duration;
            go.transform.localScale = Vector3.one * Mathf.Lerp(0.3f, 2.5f, t);
            var c = sr.color; c.a = Mathf.Lerp(1f, 0f, t); sr.color = c;
            elapsed += Time.deltaTime;
            yield return null;
        }
        if (go != null) Destroy(go);
    }

    private static Sprite CreateRingSprite()
    {
        const int size = 24;
        float cx = size / 2f, cy = size / 2f;
        const float inner = 7f, outer = 11f;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
            tex.SetPixel(x, y, (d > inner && d < outer) ? Color.white : Color.clear);
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private IEnumerator PulseEffect(float duration)
    {
        if (_sr == null) yield break;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float t = Mathf.PingPong(elapsed * 4f, 1f);
            _sr.color = Color.Lerp(Color.white, new Color(0.6f, 0.1f, 1f, 1f), t);
            elapsed += Time.deltaTime;
            yield return null;
        }
    }

    // ---------------------------------------------------------------
    // Eventos de salud
    // ---------------------------------------------------------------

    private void OnHurt()
    {
        if (_isDead) return;
        _animator?.SetTrigger(HurtHash);
    }

    private void OnDied(Vector2 _)
    {
        _isDead      = true;
        _isSummoning = false;
        _rb.velocity = Vector2.zero;
        _animator?.SetBool(IsMovingHash, false);
        _animator?.SetTrigger(DieHash);
        if (_col != null) _col.enabled = false;
    }
}
