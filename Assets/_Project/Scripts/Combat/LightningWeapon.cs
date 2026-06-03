using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Rayo encadenado: golpea al enemigo más cercano y salta a enemigos adicionales.
/// Nivel 1 : 30 daño, 1 salto extra, cada 2 s.
/// Cada nivel: +15 daño, +1 salto adicional.
/// </summary>
public class LightningWeapon : WeaponBase
{
    private int   _extraChains = 1;   // saltos después del primer impacto
    private float _chainRange  = 6f;  // radio de búsqueda entre saltos

    protected override void OnLevelUp(int newLevel)
    {
        if (newLevel == 1)
        {
            _damage         = 30f;
            _extraChains    = 1;
            _attackInterval = 2f;
            _chainRange     = 6f;
        }
        else
        {
            _damage      += 15f;
            _extraChains += 1;
        }
    }

    protected override void PerformAttack()
    {
        Collider2D first = FindNearestEnemy(20f);
        if (first == null) return;

        List<Transform> chain = BuildChain(first.transform);

        foreach (Transform t in chain)
        {
            EnemyHealth eh = t.GetComponent<EnemyHealth>();
            if (eh != null) eh.TakeDamage(_damage, transform.position);
        }

        DrawChain(transform.position, chain);
    }

    // ---------------------------------------------------------------
    // Construcción de cadena
    // ---------------------------------------------------------------

    private List<Transform> BuildChain(Transform firstTarget)
    {
        var chain = new List<Transform> { firstTarget };
        var used  = new HashSet<Transform> { firstTarget };

        for (int i = 0; i < _extraChains; i++)
        {
            Transform last   = chain[chain.Count - 1];
            Transform next   = FindNearestExcluding(last.position, _chainRange, used);
            if (next == null) break;
            chain.Add(next);
            used.Add(next);
        }
        return chain;
    }

    private Transform FindNearestExcluding(Vector2 origin, float range, HashSet<Transform> excluded)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            origin, range, LayerMask.GetMask(GameConstants.LAYER_ENEMY));

        Transform best    = null;
        float     minDist = float.MaxValue;

        foreach (Collider2D hit in hits)
        {
            if (excluded.Contains(hit.transform)) continue;
            float d = Vector2.Distance(origin, hit.transform.position);
            if (d < minDist) { minDist = d; best = hit.transform; }
        }
        return best;
    }

    // ---------------------------------------------------------------
    // Efecto visual
    // ---------------------------------------------------------------

    private void DrawChain(Vector2 origin, List<Transform> chain)
    {
        Vector2 prev = origin;
        foreach (Transform t in chain)
        {
            SpawnSegment(prev, t.position);
            prev = t.position;
        }
    }

    private static void SpawnSegment(Vector2 from, Vector2 to)
    {
        GameObject go = new GameObject("LightningFX");
        go.AddComponent<LightningEffect>().Init(from, to, 0.25f);
    }
}

// ---------------------------------------------------------------------------
// Efecto visual: segmento de rayo dentado hecho con LineRenderer
// ---------------------------------------------------------------------------

/// <summary>
/// Dibuja una línea dentada entre dos puntos usando un LineRenderer generado en código.
/// Se desvanece y se destruye en el tiempo indicado.
/// </summary>
public class LightningEffect : MonoBehaviour
{
    private LineRenderer _lr;
    private float        _duration;
    private float        _elapsed;

    private Color _startCol = new Color(0.70f, 0.50f, 1.00f, 1.0f);
    private Color _endCol   = new Color(0.90f, 0.80f, 1.00f, 0.8f);

    public void Init(Vector2 from, Vector2 to, float duration)
    {
        _duration = duration;

        _lr = gameObject.AddComponent<LineRenderer>();
        _lr.material      = new Material(Shader.Find("Sprites/Default"));
        _lr.startColor    = _startCol;
        _lr.endColor      = _endCol;
        _lr.startWidth    = 0.12f;
        _lr.endWidth      = 0.04f;
        _lr.useWorldSpace = true;
        _lr.sortingOrder  = 10;

        // Puntos con desvío perpendicular para el efecto dentado
        const int segments = 9;
        _lr.positionCount  = segments;

        Vector2 dir  = (to - from).normalized;
        Vector2 perp = Vector2.Perpendicular(dir);

        for (int i = 0; i < segments; i++)
        {
            float   t     = i / (float)(segments - 1);
            Vector2 point = Vector2.Lerp(from, to, t);

            // Desvío en los puntos intermedios (no en los extremos)
            if (i > 0 && i < segments - 1)
                point += perp * Random.Range(-0.35f, 0.35f);

            _lr.SetPosition(i, new Vector3(point.x, point.y, 0f));
        }
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;
        float t = _elapsed / _duration;

        _lr.startColor = new Color(_startCol.r, _startCol.g, _startCol.b, Mathf.Lerp(1f, 0f, t));
        _lr.endColor   = new Color(_endCol.r,   _endCol.g,   _endCol.b,   Mathf.Lerp(0.8f, 0f, t));

        if (_elapsed >= _duration)
            Destroy(gameObject);
    }
}
