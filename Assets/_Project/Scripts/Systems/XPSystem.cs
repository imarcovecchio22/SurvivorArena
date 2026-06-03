using UnityEngine;

/// <summary>
/// Maneja la experiencia y el nivel del jugador.
/// Vive en el Player junto con PlayerHealth y AutoAttack.
/// </summary>
public class XPSystem : MonoBehaviour
{
    // ---------------------------------------------------------------
    // Inspector
    // ---------------------------------------------------------------
    [Header("Level Settings")]
    [SerializeField] private int _xpToFirstLevel = 10;
    [SerializeField] private float _xpMultiplier = 1.5f; // cu�nto m�s XP necesita cada nivel

    // ---------------------------------------------------------------
    // Estado
    // ---------------------------------------------------------------
    public int CurrentLevel { get; private set; } = 1;
    public float CurrentXP { get; private set; } = 0f;
    public float XPToNextLevel { get; private set; }

    // Eventos � la UI y el sistema de upgrades se suscriben ac�
    public event System.Action<float, float> OnXPChanged;    // (currentXP, maxXP)
    public event System.Action<int> OnLevelUp;      // (newLevel)

    // ---------------------------------------------------------------
    // Unity Lifecycle
    // ---------------------------------------------------------------

    private void Start()
    {
        XPToNextLevel = _xpToFirstLevel;
    }

    // ---------------------------------------------------------------
    // API p�blica
    // ---------------------------------------------------------------

    /// <summary>
    /// Agrega XP al jugador. Si llega al m�ximo, sube de nivel.
    /// </summary>
    private float _metaMultiplier = 1f;
    public void SetMetaMultiplier(float multiplier) => _metaMultiplier = multiplier;

    public void AddXP(float amount)
    {
        CurrentXP += amount * _metaMultiplier;
        OnXPChanged?.Invoke(CurrentXP, XPToNextLevel);

        // Verificamos si subi� de nivel (puede subir varios a la vez)
        while (CurrentXP >= XPToNextLevel)
        {
            CurrentXP -= XPToNextLevel;
            CurrentLevel++;
            XPToNextLevel = Mathf.Round(_xpToFirstLevel * Mathf.Pow(_xpMultiplier, CurrentLevel - 1));

            Debug.Log($"[XPSystem] Nivel {CurrentLevel}! Pr�ximo nivel en {XPToNextLevel} XP.");
            OnLevelUp?.Invoke(CurrentLevel);
        }
    }
}