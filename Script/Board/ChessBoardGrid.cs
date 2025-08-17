using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Genera un tablero tipo ajedrez (cuadrícula de Quads) con materiales alternados.
/// Incluye:
///  - Escala correcta de cada casilla según cellSize (sin huecos)
///  - Collider por casilla
///  - Conversión grilla ↔ mundo
///  - Opción de regenerar en Editor y en Play
/// </summary>
[ExecuteAlways]
[DisallowMultipleComponent]
public class ChessBoardGrid : MonoBehaviour
{
    [Header("Tamaño del tablero")]
    [Min(1)] public int cols = 8;
    [Min(1)] public int rows = 8;
    [Min(0.1f)] public float cellSize = 2f;

    [Header("Materiales (asigna en el Inspector)")]
    public Material lightMat; // Blanco
    public Material darkMat;  // Negro
    public Material mudMat;   // Marrón (opcional)
    public Material iceMat;   // Celeste (opcional)

    [Header("Ajustes de generación")]
    [Tooltip("Eleva un poco las casillas para evitar z-fighting con otros suelos.")]
    public float yLift = 0.001f;
    [Tooltip("Nombre de la Layer para las casillas. Si no existe, se ignora.")]
    public string tileLayerName = "Tile";

    [HideInInspector] public Tile[,] tiles;

    Vector3 origin; // esquina inferior-izquierda (0,0) del tablero en mundo

    void OnEnable()
    {
        Generate();
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        // Regenerar cuando cambien parámetros en el editor
        if (isActiveAndEnabled)
            Generate();
    }
#endif

    /// <summary>Genera (o regenera) la malla de casillas.</summary>
    [ContextMenu("Generate Board")]
    public void Generate()
    {
        if (cols < 1 || rows < 1 || cellSize <= 0f) return;
        if (!lightMat || !darkMat) return; // materiales base requeridos

        // Borrar hijos anteriores
        var toDestroy = new List<GameObject>();
        foreach (Transform c in transform) toDestroy.Add(c.gameObject);
#if UNITY_EDITOR
        if (!Application.isPlaying)
            toDestroy.ForEach(go => DestroyImmediate(go));
        else
            toDestroy.ForEach(Destroy);
#else
        toDestroy.ForEach(Destroy);
#endif

        tiles = new Tile[cols, rows];

        // Origen en la esquina inferior-izquierda (centrado respecto a transform.position)
        origin = transform.position - new Vector3(cols * cellSize, 0, rows * cellSize) * 0.5f;

        // Obtener layer si existe
        int tileLayer = LayerMask.NameToLayer(tileLayerName);
        bool layerOk = tileLayer >= 0 && tileLayer <= 31;
        if (!layerOk && !string.IsNullOrEmpty(tileLayerName))
            Debug.LogWarning($"[ChessBoardGrid] La Layer \"{tileLayerName}\" no existe. Se ignora la asignación de capa.");

        // Crear casillas
        for (int x = 0; x < cols; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
                quad.name = $"Tile_{x}_{y}";
                quad.transform.SetParent(transform, false);

                // Mirar hacia arriba y ESCALAR al tamaño de celda (clave para evitar huecos)
                quad.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                quad.transform.localScale = new Vector3(cellSize, cellSize, 1f);

                // Posicionar al centro de su celda
                quad.transform.position = CellCenterWorld(x, y) + Vector3.up * yLift;

                if (layerOk) quad.layer = tileLayer;

                var r = quad.GetComponent<Renderer>();
                bool isDark = ((x + y) % 2 == 1);
                r.sharedMaterial = isDark ? darkMat : lightMat;

                // Collider
                if (!quad.TryGetComponent<MeshCollider>(out _))
                    quad.AddComponent<MeshCollider>();

                // Componente Tile
                var t = quad.AddComponent<Tile>();
                t.Init(x, y, isDark ? TileType.Dark : TileType.Light, r, lightMat, darkMat, mudMat, iceMat);
                tiles[x, y] = t;
            }
        }
    }

    /// <summary>Devuelve el centro en mundo de la celda (x,y).</summary>
    public Vector3 CellCenterWorld(int x, int y)
    {
        return origin + new Vector3((x + 0.5f) * cellSize, 0f, (y + 0.5f) * cellSize);
    }

    /// <summary>Convierte una posición del mundo a índices de celda. True si cae dentro del tablero.</summary>
    public bool WorldToCell(Vector3 worldPos, out int x, out int y)
    {
        Vector3 local = worldPos - origin;
        x = Mathf.FloorToInt(local.x / cellSize);
        y = Mathf.FloorToInt(local.z / cellSize);
        return x >= 0 && x < cols && y >= 0 && y < rows;
    }
}
