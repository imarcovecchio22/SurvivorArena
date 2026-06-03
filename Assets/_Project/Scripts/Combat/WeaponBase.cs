using UnityEngine;

/// <summary>
/// Clase base para todas las armas secundarias del jugador.
/// Maneja el timer de ataque y expone LevelUp para el sistema de upgrades.
/// Nivel 0 = arma no activa todavía.
/// </summary>
public abstract class WeaponBase : MonoBehaviour
{
    protected float _damage;
    protected float _attackInterval;
    protected int   _level = 0;

    private float _timer = 0f;

    public int Level => _level;

    protected virtual void Update()
    {
        if (_level == 0) return;
        if (GameManager.Instance == null) return;
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;

        _timer -= Time.deltaTime;
        if (_timer <= 0f)
        {
            PerformAttack();
            _timer = _attackInterval;
        }
    }

    protected abstract void PerformAttack();

    /// <summary>Llamado internamente desde LevelUp al subir de nivel.</summary>
    protected abstract void OnLevelUp(int newLevel);

    /// <summary>Llamado por WeaponManager cuando el jugador elige el upgrade.</summary>
    public void LevelUp()
    {
        _level++;
        _timer = 0f; // atacar de inmediato al desbloquear
        OnLevelUp(_level);
    }

    /// <summary>Helper compartido: encuentra el collider enemigo más cercano en el rango dado.</summary>
    protected Collider2D FindNearestEnemy(float range)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position, range,
            LayerMask.GetMask(GameConstants.LAYER_ENEMY));

        Collider2D nearest  = null;
        float      minDist  = float.MaxValue;

        foreach (Collider2D hit in hits)
        {
            float d = Vector2.Distance(transform.position, hit.transform.position);
            if (d < minDist) { minDist = d; nearest = hit; }
        }
        return nearest;
    }
}
