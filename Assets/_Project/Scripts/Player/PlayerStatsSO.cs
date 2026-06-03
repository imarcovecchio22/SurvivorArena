using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats_Default", menuName = "SurvivorArena/Player Stats")]
public class PlayerStats : ScriptableObject
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float dashSpeed = 12f;       // para el futuro
    public float dashDuration = 0.2f;

    [Header("Health")]
    public float maxHealth = 100f;
    public float contactDamage = 10f;       // daño que recibe al tocar enemigos

    [Header("Combat")]
    public float attackRange = 2f;
    public float attackInterval = 1f;        // segundos entre ataques automáticos
    public float baseDamage = 20f;
}