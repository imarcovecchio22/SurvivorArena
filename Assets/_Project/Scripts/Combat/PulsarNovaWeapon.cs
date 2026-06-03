using UnityEngine;

/// <summary>
/// EVOLUCIÓN del AuraWeapon: Pulsar Nova.
/// Condición: AuraWeapon nivel 5 + cualquier upgrade de MaxHealth.
/// Pulsos más rápidos, 3x daño, 2x radio, color dorado.
/// </summary>
public class PulsarNovaWeapon : WeaponBase
{
    private float _radius = 7f;

    protected override void OnLevelUp(int newLevel)
    {
        _damage         = 120f;
        _radius         = 7f;
        _attackInterval = 1.0f;
    }

    protected override void PerformAttack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position, _radius,
            LayerMask.GetMask(GameConstants.LAYER_ENEMY));

        foreach (Collider2D hit in hits)
        {
            EnemyHealth eh = hit.GetComponent<EnemyHealth>();
            if (eh != null) eh.TakeDamage(_damage, transform.position);
        }

        SpawnNovaEffect();
    }

    private void SpawnNovaEffect()
    {
        // Anillo dorado exterior
        var outer = new GameObject("PulsarFX_Outer");
        outer.transform.position = transform.position;
        var pOuter = outer.AddComponent<AuraPulseEffect>();
        pOuter.Init(_radius, new Color(1f, 0.85f, 0.1f, 0.85f));

        // Anillo blanco interior (mitad de radio, más rápido)
        var inner = new GameObject("PulsarFX_Inner");
        inner.transform.position = transform.position;
        var pInner = inner.AddComponent<AuraPulseEffect>();
        pInner.Init(_radius * 0.5f, new Color(1f, 1f, 1f, 0.6f));
    }
}
