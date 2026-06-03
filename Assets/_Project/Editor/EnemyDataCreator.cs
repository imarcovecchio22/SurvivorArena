#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// Herramienta de editor: crea los 4 EnemyDataSO con sus stats preconfigurados.
/// Menú: SurvivorArena → Crear Enemy Data Assets
/// </summary>
public static class EnemyDataCreator
{
    private const string OutputPath = "Assets/_Project/Data/Enemies";

    [MenuItem("SurvivorArena/Crear Enemy Data Assets")]
    public static void CreateAll()
    {
        System.IO.Directory.CreateDirectory(
            System.IO.Path.Combine(Application.dataPath, "../", OutputPath));

        CreateNormal();
        CreateVeloz();
        CreateTanque();
        CreateExplosivo();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[EnemyDataCreator] 4 assets creados en " + OutputPath);
    }

    // ---------------------------------------------------------------
    // Tipos de enemigo
    // ---------------------------------------------------------------

    private static void CreateNormal()
    {
        var so = ScriptableObject.CreateInstance<EnemyDataSO>();
        so.enemyName     = "Básico";
        so.scale         = 1f;
        so.particleEffect = EnemyParticleType.None;
        so.maxHealth     = 30f;
        so.xpValue       = 5;
        so.moveSpeed     = 3f;
        so.maxSpeed      = 6f;
        so.speedScaling  = 0.1f;
        so.contactDamage = 10f;
        so.behavior      = EnemyBehaviorType.Normal;
        Save(so, "Enemy_Normal");
    }

    private static void CreateVeloz()
    {
        var so = ScriptableObject.CreateInstance<EnemyDataSO>();
        so.enemyName      = "Veloz";
        so.scale          = 0.8f;
        so.particleEffect = EnemyParticleType.SpeedTrail;
        so.maxHealth      = 15f;
        so.xpValue        = 3;
        so.moveSpeed      = 6.5f;
        so.maxSpeed       = 10f;
        so.speedScaling   = 0.15f;
        so.contactDamage  = 5f;
        so.behavior       = EnemyBehaviorType.Normal;
        Save(so, "Enemy_Veloz");
    }

    private static void CreateTanque()
    {
        var so = ScriptableObject.CreateInstance<EnemyDataSO>();
        so.enemyName      = "Tanque";
        so.scale          = 1.5f;
        so.particleEffect = EnemyParticleType.Smoke;
        so.maxHealth      = 120f;
        so.xpValue        = 15;
        so.moveSpeed      = 1.5f;
        so.maxSpeed       = 3f;
        so.speedScaling   = 0.05f;
        so.contactDamage  = 20f;
        so.behavior       = EnemyBehaviorType.Normal;
        Save(so, "Enemy_Tanque");
    }

    private static void CreateExplosivo()
    {
        var so = ScriptableObject.CreateInstance<EnemyDataSO>();
        so.enemyName       = "Explosivo";
        so.scale           = 1f;
        so.particleEffect  = EnemyParticleType.Fire;
        so.maxHealth       = 20f;
        so.xpValue         = 8;
        so.moveSpeed       = 2.5f;
        so.maxSpeed        = 5f;
        so.speedScaling    = 0.1f;
        so.contactDamage   = 3f;
        so.behavior        = EnemyBehaviorType.Explosive;
        so.explosionRadius = 2.5f;
        so.explosionDamage = 30f;
        Save(so, "Enemy_Explosivo");
    }

    // ---------------------------------------------------------------
    // Helper
    // ---------------------------------------------------------------

    private static void Save(EnemyDataSO so, string fileName)
    {
        string fullPath = $"{OutputPath}/{fileName}.asset";
        AssetDatabase.CreateAsset(so, fullPath);
    }
}
#endif
