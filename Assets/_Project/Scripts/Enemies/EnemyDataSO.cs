using UnityEngine;

/// <summary>
/// Define los stats y comportamiento de un tipo de enemigo.
/// Asignar en el campo _data de EnemyController en cada prefab.
/// </summary>
public enum EnemyBehaviorType
{
    Normal,    // Persigue al jugador (comportamiento estándar)
    Explosive, // Al morir, explota causando daño en área
}

public enum EnemyParticleType
{
    None,
    SpeedTrail,  // Veloz  — chispas amarillas
    Smoke,       // Tanque — humo gris
    Fire,        // Explosivo — fuego naranja
}

[CreateAssetMenu(fileName = "EnemyData", menuName = "SurvivorArena/Enemy Data")]
public class EnemyDataSO : ScriptableObject
{
    [Header("Identificación")]
    public string            enemyName      = "Enemigo";
    public float             scale          = 1f;
    public EnemyParticleType particleEffect = EnemyParticleType.None;

    [Header("Vida & Recompensa")]
    public float maxHealth = 30f;
    public int   xpValue   = 5;

    [Header("Movimiento")]
    public float moveSpeed    = 3f;
    public float maxSpeed     = 6f;
    public float speedScaling = 0.1f;

    [Header("Combate")]
    public float contactDamage = 10f;

    [Header("Comportamiento especial")]
    public EnemyBehaviorType behavior = EnemyBehaviorType.Normal;

    [Header("Explosión (solo Explosive)")]
    public float explosionRadius = 2.5f;
    public float explosionDamage = 30f;
}
