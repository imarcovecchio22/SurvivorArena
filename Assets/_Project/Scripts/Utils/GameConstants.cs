/// <summary>
/// Constantes globales del juego.
/// Centralizarlas acá evita magic numbers dispersos en el código.
/// </summary>
public static class GameConstants
{
    // --- Layers (configurarlos en Unity también) ---
    public const string LAYER_PLAYER = "Player";
    public const string LAYER_ENEMY = "Enemy";
    public const string LAYER_PROJECTILE = "Projectile";
    public const string LAYER_PICKUP = "Pickup";

    // --- Tags ---
    public const string TAG_PLAYER = "Player";
    public const string TAG_ENEMY = "Enemy";

    // --- Sorting Layers (para el renderer 2D) ---
    public const string SORT_BACKGROUND = "Background";
    public const string SORT_GAMEPLAY = "Gameplay";
    public const string SORT_UI = "UI";

    // --- XP & Niveles ---
    public const int MAX_LEVEL = 20;
    public const int UPGRADE_OPTIONS_COUNT = 3;

    // --- Spawn ---
    public const float INITIAL_SPAWN_INTERVAL = 2f;
    public const float MIN_SPAWN_INTERVAL = 0.3f;
}