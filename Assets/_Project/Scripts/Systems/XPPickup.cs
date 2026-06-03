using UnityEngine;

/// <summary>
/// Objeto de XP que suelta el enemigo al morir.
/// Se destruye cuando el jugador lo toca.
/// </summary>
public class XPPickup : MonoBehaviour
{
    // ---------------------------------------------------------------
    // Inspector
    // ---------------------------------------------------------------
    [SerializeField] private float _xpAmount = 5f;

    /// <summary>Llamado por EnemyHealth al instanciar para asignar XP variable.</summary>
    public void SetAmount(float amount) => _xpAmount = amount;

    // ---------------------------------------------------------------
    // Colisión
    // ---------------------------------------------------------------

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(GameConstants.TAG_PLAYER)) return;

        // Buscamos el XPSystem en el jugador
        XPSystem xpSystem = other.GetComponent<XPSystem>();
        if (xpSystem != null)
        {
            xpSystem.AddXP(_xpAmount);
        }

        ObjectPool.Instance.Return(gameObject);
    }
}