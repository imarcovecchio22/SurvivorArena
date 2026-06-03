using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// EVOLUCIÓN del LightningWeapon: Tormenta Eléctrica.
/// Condición: LightningWeapon nivel 5 + cualquier upgrade de AttackSpeed.
/// Golpea TODOS los enemigos en un radio amplio simultáneamente cada segundo.
/// </summary>
public class ThunderstormWeapon : WeaponBase
{
    private const float StrikeRadius = 18f;

    protected override void OnLevelUp(int newLevel)
    {
        _damage         = 90f;
        _attackInterval = 1.0f;
    }

    protected override void PerformAttack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position, StrikeRadius,
            LayerMask.GetMask(GameConstants.LAYER_ENEMY));

        if (hits.Length == 0) return;

        foreach (Collider2D hit in hits)
        {
            EnemyHealth eh = hit.GetComponent<EnemyHealth>();
            if (eh != null)
            {
                eh.TakeDamage(_damage, transform.position);
                SpawnStrike(transform.position, hit.transform.position);
            }
        }
    }

    private static void SpawnStrike(Vector2 from, Vector2 to)
    {
        GameObject go = new GameObject("ThunderstormFX");
        go.AddComponent<ThunderstormBolt>().Init(from, to);
    }
}

// ---------------------------------------------------------------------------
// Rayo más grueso y brillante que el LightningEffect estándar
// ---------------------------------------------------------------------------

public class ThunderstormBolt : MonoBehaviour
{
    private LineRenderer _lr;
    private float        _elapsed;
    private const float  Duration = 0.3f;

    private static readonly Color ColStart = new Color(0.9f, 1.0f, 0.3f, 1.0f); // amarillo
    private static readonly Color ColEnd   = new Color(1.0f, 0.7f, 0.1f, 0.9f); // naranja

    public void Init(Vector2 from, Vector2 to)
    {
        _lr = gameObject.AddComponent<LineRenderer>();
        _lr.material      = new Material(Shader.Find("Sprites/Default"));
        _lr.startColor    = ColStart;
        _lr.endColor      = ColEnd;
        _lr.startWidth    = 0.22f;
        _lr.endWidth      = 0.06f;
        _lr.useWorldSpace = true;
        _lr.sortingOrder  = 12;

        const int segments = 11;
        _lr.positionCount  = segments;

        Vector2 dir  = (to - from).normalized;
        Vector2 perp = Vector2.Perpendicular(dir);

        for (int i = 0; i < segments; i++)
        {
            float   t     = i / (float)(segments - 1);
            Vector2 point = Vector2.Lerp(from, to, t);
            if (i > 0 && i < segments - 1)
                point += perp * Random.Range(-0.5f, 0.5f);
            _lr.SetPosition(i, new Vector3(point.x, point.y, 0f));
        }
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;
        float t = _elapsed / Duration;

        _lr.startColor = new Color(ColStart.r, ColStart.g, ColStart.b, Mathf.Lerp(1f,   0f, t));
        _lr.endColor   = new Color(ColEnd.r,   ColEnd.g,   ColEnd.b,   Mathf.Lerp(0.9f, 0f, t));

        if (_elapsed >= Duration) Destroy(gameObject);
    }
}
