using UnityEngine;

/// <summary>
/// Define un upgrade disponible en el juego.
/// Ahora tiene un l�mite de veces que se puede tomar.
/// </summary>
[CreateAssetMenu(fileName = "Upgrade", menuName = "SurvivorArena/Upgrade")]
public class UpgradeDataSO : ScriptableObject
{
    [Header("Info")]
    public string upgradeName;
    public string description;
    public Sprite icon;

    [Header("Stats")]
    public UpgradeType upgradeType;
    public float value;

    [Header("L�mite")]
    public int maxStack = 3;  // m�ximo de veces que se puede tomar

    // ---------------------------------------------------------------
    // Runtime � no se serializa, se resetea al iniciar
    // ---------------------------------------------------------------
    [System.NonSerialized]
    public int currentStack = 0;

    public bool IsMaxed => currentStack >= maxStack;
}

public enum UpgradeType
{
    MoveSpeed,
    AttackDamage,
    AttackRange,
    AttackSpeed,
    MaxHealth,
    MultiShot,
    ProjectileSpeed,
    HealthRegen,
    Lifesteal,
    // Armas secundarias
    AuraWeapon,       // 9  - Aura Mágica pulsante
    AxeWeapon,        // 10 - Hacha Arrojadiza penetrante
    LightningWeapon,  // 11 - Rayo Encadenado
    // Armas evolucionadas (no aparecen en el pool de upgrades, se activan automáticamente)
    PulsarNova,       // 12 - Evolución de Aura + MaxHealth
    Cyclone,          // 13 - Evolución de Axe + MoveSpeed
    Thunderstorm,     // 14 - Evolución de Lightning + AttackSpeed
}