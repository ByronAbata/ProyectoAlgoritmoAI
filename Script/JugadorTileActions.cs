using UnityEngine;

public class JugadorTileActions : MonoBehaviour
{
    public ChessBoardGrid grid;
    private Vector2Int lastCell = new Vector2Int(-1, -1);

    void Update()
    {
        if (!grid) return;

        // Detectar celda actual del jugador
        if (!grid.WorldToCell(transform.position, out int cx, out int cy)) return;

        Vector2Int currentCell = new Vector2Int(cx, cy);

        // Solo ejecutar si cambia de celda
        if (currentCell == lastCell) return;
        lastCell = currentCell;

        var tile = grid.tiles[cx, cy];
        if (!tile) return;

        switch (tile.type)
        {
            case TileType.Mud:
                Debug.Log("📦 Piso marrón - duplicar enemigo");
                EnemyManager.Instance.SpawnEnemigo(transform.position);
                break;

            case TileType.Ice:
                Debug.Log("🧊 Piso celeste - eliminar enemigo");
                EnemyManager.Instance.EliminarEnemigo();
                break;
        }
    }
}
