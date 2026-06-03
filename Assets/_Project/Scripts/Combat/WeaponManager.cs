using UnityEngine;

/// <summary>
/// Gestiona las armas secundarias del jugador y el sistema de evolución.
/// UpgradeSystem llama a ApplyWeaponUpgrade() y CheckEvolutions() tras cada upgrade.
/// </summary>
public class WeaponManager : MonoBehaviour
{
    // Armas base
    private AuraWeapon      _aura;
    private AxeWeapon       _axe;
    private LightningWeapon _lightning;

    // Armas evolucionadas
    private PulsarNovaWeapon  _pulsarNova;
    private CycloneWeapon     _cyclone;
    private ThunderstormWeapon _thunderstorm;

    // Flags para no evolucionar dos veces
    private bool _auraEvolved;
    private bool _axeEvolved;
    private bool _lightningEvolved;

    /// <summary>Se emite cuando un arma evoluciona. Parámetro: nombre del arma evolucionada.</summary>
    public static event System.Action<string> OnWeaponEvolved;

    // ---------------------------------------------------------------
    // Debug
    // ---------------------------------------------------------------

    private void Update()
    {
#if UNITY_EDITOR
        // F1: desbloquea y maximiza todas las armas base + fuerza evoluciones
        if (Input.GetKeyDown(KeyCode.F1))
            ForceEvolveAll();
#endif
    }

    [ContextMenu("DEBUG - Forzar todas las evoluciones")]
    public void ForceEvolveAll()
    {
        // Aseguramos que las 3 armas base existan al nivel 5
        if (_aura == null)      { _aura      = gameObject.AddComponent<AuraWeapon>(); }
        if (_axe == null)       { _axe       = gameObject.AddComponent<AxeWeapon>(); }
        if (_lightning == null) { _lightning = gameObject.AddComponent<LightningWeapon>(); }

        while (_aura      != null && _aura.Level      < 5) _aura.LevelUp();
        while (_axe       != null && _axe.Level       < 5) _axe.LevelUp();
        while (_lightning != null && _lightning.Level < 5) _lightning.LevelUp();

        // Fuerza las 3 evoluciones sin chequear pasivos
        if (!_auraEvolved)      EvolveAura();
        if (!_axeEvolved)       EvolveAxe();
        if (!_lightningEvolved) EvolveLightning();
    }

    // ---------------------------------------------------------------
    // Upgrades base
    // ---------------------------------------------------------------

    public void ApplyWeaponUpgrade(UpgradeType type)
    {
        switch (type)
        {
            case UpgradeType.AuraWeapon:
                if (_aura == null) _aura = gameObject.AddComponent<AuraWeapon>();
                _aura.LevelUp();
                break;

            case UpgradeType.AxeWeapon:
                if (_axe == null) _axe = gameObject.AddComponent<AxeWeapon>();
                _axe.LevelUp();
                break;

            case UpgradeType.LightningWeapon:
                if (_lightning == null) _lightning = gameObject.AddComponent<LightningWeapon>();
                _lightning.LevelUp();
                break;
        }
    }

    public int GetWeaponLevel(UpgradeType type) => type switch
    {
        UpgradeType.AuraWeapon      => _aura      != null ? _aura.Level      : 0,
        UpgradeType.AxeWeapon       => _axe        != null ? _axe.Level       : 0,
        UpgradeType.LightningWeapon => _lightning  != null ? _lightning.Level : 0,
        _                           => 0,
    };

    // ---------------------------------------------------------------
    // Evolución
    // ---------------------------------------------------------------

    /// <summary>
    /// Llamado por UpgradeSystem después de cada upgrade aplicado.
    /// Chequea si se cumplen las condiciones de evolución para cada arma.
    /// </summary>
    public void CheckEvolutions(UpgradeSystem upgradeSystem)
    {
        if (!_auraEvolved && _aura != null && _aura.Level >= 5)
        {
            if (upgradeSystem.GetUpgradeStack(UpgradeType.MaxHealth) >= 1)
                EvolveAura();
        }

        if (!_axeEvolved && _axe != null && _axe.Level >= 5)
        {
            if (upgradeSystem.GetUpgradeStack(UpgradeType.MoveSpeed) >= 1)
                EvolveAxe();
        }

        if (!_lightningEvolved && _lightning != null && _lightning.Level >= 5)
        {
            if (upgradeSystem.GetUpgradeStack(UpgradeType.AttackSpeed) >= 1)
                EvolveLightning();
        }
    }

    private void EvolveAura()
    {
        _auraEvolved = true;
        Destroy(_aura);
        _aura = null;
        _pulsarNova = gameObject.AddComponent<PulsarNovaWeapon>();
        _pulsarNova.LevelUp();
        OnWeaponEvolved?.Invoke("✦ PULSAR NOVA");
        Debug.Log("[WeaponManager] Aura evolucionó a Pulsar Nova!");
    }

    private void EvolveAxe()
    {
        _axeEvolved = true;
        Destroy(_axe);
        _axe = null;
        _cyclone = gameObject.AddComponent<CycloneWeapon>();
        _cyclone.LevelUp();
        OnWeaponEvolved?.Invoke("✦ CICLÓN");
        Debug.Log("[WeaponManager] Hacha evolucionó a Ciclón!");
    }

    private void EvolveLightning()
    {
        _lightningEvolved = true;
        Destroy(_lightning);
        _lightning = null;
        _thunderstorm = gameObject.AddComponent<ThunderstormWeapon>();
        _thunderstorm.LevelUp();
        OnWeaponEvolved?.Invoke("✦ TORMENTA ELÉCTRICA");
        Debug.Log("[WeaponManager] Rayo evolucionó a Tormenta Eléctrica!");
    }
}
