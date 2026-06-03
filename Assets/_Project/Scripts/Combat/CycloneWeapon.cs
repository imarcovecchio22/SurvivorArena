using UnityEngine;

/// <summary>
/// EVOLUCIÓN del AxeWeapon: Ciclón.
/// Condición: AxeWeapon nivel 5 + cualquier upgrade de MoveSpeed.
/// Lanza 6 hachas simultáneas en todas direcciones, mayor daño y cadencia.
/// </summary>
public class CycloneWeapon : WeaponBase
{
    private const int   AxeCount    = 6;
    private const float AxeSpeed    = 10f;
    private const int   PierceCount = 99; // atraviesa todo

    protected override void OnLevelUp(int newLevel)
    {
        _damage         = 80f;
        _attackInterval = 0.8f;
    }

    protected override void PerformAttack()
    {
        float angleStep = 360f / AxeCount;

        for (int i = 0; i < AxeCount; i++)
        {
            float   angle = i * angleStep;
            Vector2 dir   = new Vector2(
                Mathf.Cos(angle * Mathf.Deg2Rad),
                Mathf.Sin(angle * Mathf.Deg2Rad));

            SpawnCycloneAxe(dir);
        }
    }

    private void SpawnCycloneAxe(Vector2 direction)
    {
        GameObject go = new GameObject("CycloneAxe");
        go.transform.position = transform.position;

        var sr      = go.AddComponent<SpriteRenderer>();
        sr.sprite       = BuildAxeSprite();
        sr.color        = new Color(1f, 0.6f, 0.1f); // naranja brillante
        sr.sortingOrder = 8;
        go.transform.localScale = Vector3.one * 1.2f;

        var rb            = go.AddComponent<Rigidbody2D>();
        rb.gravityScale   = 0f;
        rb.velocity       = direction * AxeSpeed;
        rb.angularVelocity = 900f;

        var col       = go.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius    = 0.4f;

        go.layer = LayerMask.NameToLayer("Default");

        go.AddComponent<CycloneAxeProjectile>().Init(_damage, PierceCount);

        Destroy(go, 2.5f);
    }

    private static Sprite BuildAxeSprite()
    {
        const int size = 16;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;

        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
            tex.SetPixel(x, y, Color.clear);

        // Cruz simple para representar un hacha
        for (int i = 2; i < 14; i++) { tex.SetPixel(i, 7, Color.white); tex.SetPixel(i, 8, Color.white); }
        for (int i = 2; i < 14; i++) { tex.SetPixel(7, i, Color.white); tex.SetPixel(8, i, Color.white); }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }
}

// ---------------------------------------------------------------------------
// Componente del proyectil del Ciclón (igual que AxeProjectile pero sin límite)
// ---------------------------------------------------------------------------

public class CycloneAxeProjectile : MonoBehaviour
{
    private float _damage;
    private int   _pierceLeft;
    private System.Collections.Generic.HashSet<Collider2D> _hit
        = new System.Collections.Generic.HashSet<Collider2D>();

    public void Init(float damage, int pierce)
    {
        _damage    = damage;
        _pierceLeft = pierce;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer != LayerMask.NameToLayer(GameConstants.LAYER_ENEMY)) return;
        if (_hit.Contains(other)) return;
        _hit.Add(other);

        var eh = other.GetComponent<EnemyHealth>();
        if (eh != null) eh.TakeDamage(_damage, transform.position);

        _pierceLeft--;
        if (_pierceLeft <= 0) Destroy(gameObject);
    }
}
