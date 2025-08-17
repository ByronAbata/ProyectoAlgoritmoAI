using UnityEngine;
using System.Collections.Generic;

public class JugadorTileEffect : MonoBehaviour
{
    [Header("Referencias")]
    public ChessBoardGrid grid;
    public GameObject enemigoPrefab; // Prefab del enemigo para duplicar
    public Transform enemigosParent; // Empty para agrupar los enemigos

    [Header("Control")]
    public LayerMask tileLayer;
    public float checkInterval = 0.2f;

    private TileType lastTileType = (TileType)(-1);
    private Vector2Int lastCell = new Vector2Int(-1, -1);

    void Start()
    {
        if (!grid) grid = FindFirstObjectByType<ChessBoardGrid>();
        InvokeRepeating(nameof(CheckTileUnderPlayer), 0f, checkInterval);
    }

    void CheckTileUnderPlayer()
    {
        if (!grid) return;

        // Obtener celda actual del jugador
        if (!grid.WorldToCell(transform.position, out int cx, out int cy)) return;

        Vector2Int currentCell = new Vector2Int(cx, cy);
        if (currentCell == lastCell) return;

        lastCell = currentCell;

        Tile tile = grid.tiles[cx, cy];
        if (!tile) return;

        if (tile.type == lastTileType) return; // solo reacciona a cambios

        lastTileType = tile.type;

        switch (tile.type)
        {
            case TileType.Mud:
                Debug.Log("⚠️ Casilla Marrón: Duplicar enemigo");
                DuplicarEnemigo();
                break;

            case TileType.Ice:
                Debug.Log("❄️ Casilla Celeste: Eliminar enemigo");
                EliminarEnemigo();
                break;

            default:
                // Otros tipos no hacen nada
                break;
        }
    }

    void DuplicarEnemigo()
    {
        GameObject[] enemigosActuales = GameObject.FindGameObjectsWithTag("Enemigo");

        if (enemigosActuales.Length == 0 || enemigoPrefab == null)
        {
            Debug.LogWarning("No hay enemigos para duplicar o falta el prefab.");
            return;
        }

        foreach (GameObject enemigo in enemigosActuales)
        {
            Vector3 pos = enemigo.transform.position + new Vector3(1, 0, 1); // posición cercana
            GameObject nuevo = Instantiate(enemigoPrefab, pos, Quaternion.identity, enemigosParent);
            nuevo.tag = "Enemigo"; // importante para que el nuevo sea detectado también
        }
    }

    void EliminarEnemigo()
    {
        GameObject[] enemigos = GameObject.FindGameObjectsWithTag("Enemigo");

        if (enemigos.Length == 0) return;

        // Eliminar uno (el primero)
        Destroy(enemigos[0]);
    }
}
