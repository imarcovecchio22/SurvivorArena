using UnityEngine;

/// <summary>
/// Genera 4 paredes invisibles con BoxCollider2D alrededor del mapa.
/// Agregar este componente a un GameObject vacío en la escena.
/// Ajustar Center y Size desde el Inspector para que coincidan con los bordes del tilemap.
/// Las paredes se crean al iniciar el juego.
/// </summary>
public class MapBounds : MonoBehaviour
{
    public static MapBounds Instance { get; private set; }

    [Header("Límites del mapa")]
    [Tooltip("Centro del área jugable en coordenadas del mundo")]
    [SerializeField] private Vector2 _center    = Vector2.zero;

    [Tooltip("Ancho y alto del área jugable (en unidades de mundo)")]
    [SerializeField] private Vector2 _size      = new Vector2(60f, 55f);

    [Tooltip("Grosor de las paredes invisibles")]
    [SerializeField] private float   _thickness = 4f;

    public Vector2 Min => _center - _size * 0.5f;
    public Vector2 Max => _center + _size * 0.5f;

    private void Awake()
    {
        Instance = this;
    }

    private void Start() => BuildWalls();

    [ContextMenu("Rebuild Walls (Play Mode)")]
    private void BuildWalls()
    {
        // Limpiamos hijos anteriores
        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);

        float hw = _size.x * 0.5f;
        float hh = _size.y * 0.5f;
        float ht = _thickness * 0.5f;

        CreateWall("Wall_Top",
            new Vector2(_center.x, _center.y + hh + ht),
            new Vector2(_size.x + _thickness * 2f, _thickness));

        CreateWall("Wall_Bottom",
            new Vector2(_center.x, _center.y - hh - ht),
            new Vector2(_size.x + _thickness * 2f, _thickness));

        CreateWall("Wall_Left",
            new Vector2(_center.x - hw - ht, _center.y),
            new Vector2(_thickness, _size.y));

        CreateWall("Wall_Right",
            new Vector2(_center.x + hw + ht, _center.y),
            new Vector2(_thickness, _size.y));
    }

    private void CreateWall(string wallName, Vector2 worldPos, Vector2 colSize)
    {
        var go = new GameObject(wallName);
        go.transform.SetParent(transform);
        go.transform.position = new Vector3(worldPos.x, worldPos.y, 0f);
        go.layer = gameObject.layer;
        var col = go.AddComponent<BoxCollider2D>();
        col.size = colSize;
    }

    // Muestra el área jugable en la ventana Scene para facilitar el ajuste visual
    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(1f, 0.3f, 0.3f, 0.5f);
        Gizmos.DrawWireCube(new Vector3(_center.x, _center.y, 0f),
                            new Vector3(_size.x, _size.y, 0f));
    }
}
