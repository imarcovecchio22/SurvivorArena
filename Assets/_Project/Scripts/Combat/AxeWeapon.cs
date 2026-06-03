using UnityEngine;

/// <summary>
/// Lanza hachas giratorias que penetran múltiples enemigos.
/// Nivel 1 : 1 hacha, 40 daño, penetra 3 enemigos, cada 2.5 s.
/// Cada nivel: +1 hacha, +20 daño.
/// </summary>
public class AxeWeapon : WeaponBase
{
    private int   _axeCount    = 1;
    private int   _pierceCount = 3;
    private float _axeSpeed   = 8f;

    protected override void OnLevelUp(int newLevel)
    {
        if (newLevel == 1)
        {
            _damage         = 40f;
            _axeCount       = 1;
            _attackInterval = 2.5f;
            _pierceCount    = 3;
            _axeSpeed       = 8f;
        }
        else
        {
            _damage    += 20f;
            _axeCount  += 1;
        }
    }

    protected override void PerformAttack()
    {
        Collider2D nearest  = FindNearestEnemy(20f);
        Vector2    baseDir  = nearest != null
            ? ((Vector2)nearest.transform.position - (Vector2)transform.position).normalized
            : Vector2.up;

        float baseAngleDeg = Mathf.Atan2(baseDir.y, baseDir.x) * Mathf.Rad2Deg;
        float spreadAngle  = _axeCount > 1 ? 360f / _axeCount : 0f;

        for (int i = 0; i < _axeCount; i++)
        {
            float   angleDeg = baseAngleDeg + spreadAngle * i;
            float   angleRad = angleDeg * Mathf.Deg2Rad;
            Vector2 dir      = new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad));
            SpawnAxe(dir);
        }
    }

    private void SpawnAxe(Vector2 direction)
    {
        GameObject go  = new GameObject("Axe");
        go.transform.position = transform.position;

        AxeProjectile axe = go.AddComponent<AxeProjectile>();
        axe.Init(direction, _axeSpeed, _damage, _pierceCount);
    }
}
