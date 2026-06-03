using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Maneja la selecci�n y aplicaci�n de upgrades.
/// Se suscribe al OnLevelUp del XPSystem y pausa el juego
/// hasta que el jugador elija un upgrade.
/// </summary>
public class UpgradeSystem : MonoBehaviour
{
    // ---------------------------------------------------------------
    // Inspector
    // ---------------------------------------------------------------
    [Header("Upgrades disponibles")]
    [SerializeField] private List<UpgradeDataSO> _allUpgrades;

    // ---------------------------------------------------------------
    // Referencias
    // ---------------------------------------------------------------
    private PlayerController _playerController;
    private AutoAttack       _autoAttack;
    private PlayerHealth     _playerHealth;
    private XPSystem         _xpSystem;
    private WeaponManager    _weaponManager;

    public event System.Action<List<UpgradeDataSO>> OnUpgradeOptionsReady;
    public static event System.Action               OnUpgradeApplied;

    // ---------------------------------------------------------------
    // Unity Lifecycle
    // ---------------------------------------------------------------

    private void Awake()
    {
        _playerController = GetComponent<PlayerController>();
        _autoAttack       = GetComponent<AutoAttack>();
        _playerHealth     = GetComponent<PlayerHealth>();
        _xpSystem         = GetComponent<XPSystem>();

        // WeaponManager se añade dinámicamente si no existe en el prefab
        _weaponManager = GetComponent<WeaponManager>();
        if (_weaponManager == null)
            _weaponManager = gameObject.AddComponent<WeaponManager>();
    }

    private void OnEnable()
    {
        if (_xpSystem != null)
            _xpSystem.OnLevelUp += HandleLevelUp;
    }

    private void OnDisable()
    {
        if (_xpSystem != null)
            _xpSystem.OnLevelUp -= HandleLevelUp;
    }

    // ---------------------------------------------------------------
    // Level Up
    // ---------------------------------------------------------------

    private void HandleLevelUp(int newLevel)
    {
        // Pausamos el juego mientras el jugador elige
        GameManager.Instance.PauseGame();

        List<UpgradeDataSO> options = GetRandomUpgrades(GameConstants.UPGRADE_OPTIONS_COUNT);
        OnUpgradeOptionsReady?.Invoke(options);

        Debug.Log($"[UpgradeSystem] Nivel {newLevel} � mostrando {options.Count} opciones.");
    }

    /// <summary>
    /// Devuelve N upgrades aleatorios sin repetir.
    /// </summary>
    private List<UpgradeDataSO> GetRandomUpgrades(int count)
    {
        // Solo upgrades que no llegaron al l�mite
        List<UpgradeDataSO> available = _allUpgrades.FindAll(u => !u.IsMaxed);
        List<UpgradeDataSO> selected = new List<UpgradeDataSO>();

        count = Mathf.Min(count, available.Count);

        for (int i = 0; i < count; i++)
        {
            int index = Random.Range(0, available.Count);
            selected.Add(available[index]);
            available.RemoveAt(index);
        }

        return selected;
    }

    // ---------------------------------------------------------------
    // Aplicar upgrade
    // ---------------------------------------------------------------

    /// <summary>
    /// Llamado cuando el jugador elige una carta.
    /// Aplica el efecto del upgrade y reanuda el juego.
    /// </summary>
    public void ApplyUpgrade(UpgradeDataSO upgrade)
    {
        upgrade.currentStack++;
        OnUpgradeApplied?.Invoke();

        switch (upgrade.upgradeType)
        {
            case UpgradeType.MoveSpeed:
                ApplyMoveSpeed(upgrade.value);
                break;
            case UpgradeType.AttackDamage:
                ApplyAttackDamage(upgrade.value);
                break;
            case UpgradeType.AttackRange:
                ApplyAttackRange(upgrade.value);
                break;
            case UpgradeType.AttackSpeed:
                ApplyAttackSpeed(upgrade.value);
                break;
            case UpgradeType.MaxHealth:
                ApplyMaxHealth(upgrade.value);
                break;
            case UpgradeType.MultiShot:
                _autoAttack.AddProjectile();
                break;
            case UpgradeType.ProjectileSpeed:
                _autoAttack.AddProjectileSpeed(upgrade.value);
                break;
            case UpgradeType.HealthRegen:
                _playerHealth.AddRegen(upgrade.value);
                break;
            case UpgradeType.Lifesteal:
                _playerHealth.AddLifesteal(upgrade.value);
                break;
            case UpgradeType.AuraWeapon:
            case UpgradeType.AxeWeapon:
            case UpgradeType.LightningWeapon:
                _weaponManager.ApplyWeaponUpgrade(upgrade.upgradeType);
                break;
        }

        _weaponManager.CheckEvolutions(this);

        Debug.Log($"[UpgradeSystem] {upgrade.upgradeName} " +
                  $"({upgrade.currentStack}/{upgrade.maxStack})");

        GameManager.Instance.ResumeGame();
    }

    // ---------------------------------------------------------------
    // Consulta de stacks (para el sistema de evolución)
    // ---------------------------------------------------------------

    public int GetUpgradeStack(UpgradeType type)
    {
        var upgrade = _allUpgrades.Find(u => u.upgradeType == type);
        return upgrade != null ? upgrade.currentStack : 0;
    }

    // ---------------------------------------------------------------
    // Efectos de cada upgrade
    // ---------------------------------------------------------------

    private void ApplyMoveSpeed(float value)
    {
        _playerController.AddMoveSpeed(value);
    }

    private void ApplyAttackDamage(float value)
    {
        _autoAttack.AddDamage(value);
    }

    private void ApplyAttackRange(float value)
    {
        _autoAttack.AddRange(value);
    }

    private void ApplyAttackSpeed(float value)
    {
        _autoAttack.ReduceInterval(value);
    }

    private void ApplyMaxHealth(float value)
    {
        _playerHealth.AddMaxHealth(value);
    }
}