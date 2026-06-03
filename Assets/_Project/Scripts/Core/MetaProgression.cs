using UnityEngine;

/// <summary>
/// Datos persistentes de meta-progresión (monedas y upgrades permanentes).
/// Toda la lógica usa PlayerPrefs para persistir entre sesiones.
/// </summary>
public static class MetaProgression
{
    // ---------------------------------------------------------------
    // Keys PlayerPrefs
    // ---------------------------------------------------------------
    public const string KeyCoins       = "Meta_Coins";
    public const string KeyHealth      = "Meta_Health";
    public const string KeyDamage      = "Meta_Damage";
    public const string KeySpeed       = "Meta_Speed";
    public const string KeyXP          = "Meta_XP";
    public const string KeyAttackRate  = "Meta_AttackRate";

    // ---------------------------------------------------------------
    // Definición de upgrades disponibles
    // ---------------------------------------------------------------
    public static readonly MetaUpgrade[] Upgrades = new MetaUpgrade[]
    {
        new MetaUpgrade("VIDA BASE",     "+25 HP max por nivel",       KeyHealth,     new[]{10, 20, 35, 55, 80}, 5),
        new MetaUpgrade("DAÑO BASE",     "+5 de daño por nivel",        KeyDamage,     new[]{15, 25, 40, 60, 85}, 5),
        new MetaUpgrade("VELOCIDAD",     "+0.5 vel. mov. por nivel",    KeySpeed,      new[]{10, 20, 35, 55, 80}, 5),
        new MetaUpgrade("BONUS XP",      "+15% XP ganado por nivel",   KeyXP,         new[]{20, 35, 55, 80,110}, 5),
        new MetaUpgrade("CADENCIA",      "-0.08s entre ataques/nivel",  KeyAttackRate, new[]{25, 40, 60, 85,115}, 5),
    };

    // ---------------------------------------------------------------
    // Monedas
    // ---------------------------------------------------------------
    public static int Coins
    {
        get => PlayerPrefs.GetInt(KeyCoins, 0);
        private set { PlayerPrefs.SetInt(KeyCoins, value); PlayerPrefs.Save(); }
    }

    public static void AwardCoins(int amount)
    {
        Coins += amount;
    }

    /// <summary>Fórmula: 1 moneda por enemigo + 1 por cada 8s sobrevivido.</summary>
    public static int CalculateRunCoins(float survivalTime, int enemiesKilled)
    {
        return Mathf.Max(1, enemiesKilled + Mathf.FloorToInt(survivalTime / 8f));
    }

    // ---------------------------------------------------------------
    // Bonus getters (valores ya calculados listos para aplicar)
    // ---------------------------------------------------------------
    public static float HealthBonus      => PlayerPrefs.GetInt(KeyHealth,     0) * 25f;
    public static float DamageBonus      => PlayerPrefs.GetInt(KeyDamage,     0) * 5f;
    public static float SpeedBonus       => PlayerPrefs.GetInt(KeySpeed,      0) * 0.5f;
    public static float XPMultiplier     => 1f + PlayerPrefs.GetInt(KeyXP,   0) * 0.15f;
    public static float AttackRateBonus  => PlayerPrefs.GetInt(KeyAttackRate, 0) * 0.08f;
}

/// <summary>Datos de un upgrade permanente individual.</summary>
public class MetaUpgrade
{
    public string   Name;
    public string   Description;
    public string   PrefKey;
    public int[]    Costs;
    public int      MaxLevel;

    public MetaUpgrade(string name, string desc, string key, int[] costs, int maxLevel)
    {
        Name = name; Description = desc; PrefKey = key; Costs = costs; MaxLevel = maxLevel;
    }

    public int  CurrentLevel => PlayerPrefs.GetInt(PrefKey, 0);
    public bool IsMaxed      => CurrentLevel >= MaxLevel;
    public int  NextCost     => IsMaxed ? -1 : Costs[CurrentLevel];

    public bool TryPurchase()
    {
        if (IsMaxed || MetaProgression.Coins < NextCost) return false;
        MetaProgression.AwardCoins(-NextCost);
        PlayerPrefs.SetInt(PrefKey, CurrentLevel + 1);
        PlayerPrefs.Save();
        return true;
    }
}
