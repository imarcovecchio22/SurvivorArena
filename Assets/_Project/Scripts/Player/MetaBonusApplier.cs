using UnityEngine;

/// <summary>
/// Aplica los bonuses permanentes de meta-progresión al player al inicio de cada run.
/// Añadir este componente al GameObject del Player en GameScene.
/// </summary>
public class MetaBonusApplier : MonoBehaviour
{
    private void Start()
    {
        if (MetaProgression.HealthBonus > 0)
            GetComponent<PlayerHealth>()?.AddMaxHealth(MetaProgression.HealthBonus);

        if (MetaProgression.DamageBonus > 0)
            GetComponent<AutoAttack>()?.AddDamage(MetaProgression.DamageBonus);

        if (MetaProgression.SpeedBonus > 0)
            GetComponent<PlayerController>()?.AddMoveSpeed(MetaProgression.SpeedBonus);

        if (MetaProgression.XPMultiplier > 1f)
            GetComponent<XPSystem>()?.SetMetaMultiplier(MetaProgression.XPMultiplier);

        if (MetaProgression.AttackRateBonus > 0)
            GetComponent<AutoAttack>()?.ReduceInterval(MetaProgression.AttackRateBonus);
    }
}
