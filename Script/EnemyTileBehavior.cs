using UnityEngine;
using System.Collections;

/// Controla el estado del EnemyBrain en función de la CASILLA DEL JUGADOR.
/// Mud (marrón)  -> Perseguir
/// Ice (celeste) -> Huir
[RequireComponent(typeof(EnemyBrain))]
public class EnemyTileBehavior : MonoBehaviour
{
    [Header("Referencias")]
    public ChessBoardGrid grid;         // arrastra el Board (ChessBoardGrid)
    public EnemyBrain brain;            // se autollenará en Reset/Awake
    public Persecucion persecucion;     // respeta multiplicadores de casilla
    public Huir huir;                   // respeta multiplicadores de casilla
    public Transform jugador;           // arrastra el Transform del Jugador

    [Header("Chequeo")]
    [Min(0.02f)] public float checkInterval = 0.1f;  // cada cuánto revisa la casilla

    [Header("Usar multiplicador de la casilla en la velocidad")]
    public bool aplicarSpeedMultiplier = true;

    float baseVelPersecucion, baseVelHuir;

    // cache para evitar trabajo redundante
    int lastCX = -1, lastCY = -1;
    TileType lastTileType = (TileType)(-1);
    float lastMult = -1f;

    void Reset()
    {
        brain = GetComponent<EnemyBrain>();
        persecucion = GetComponent<Persecucion>();
        huir = GetComponent<Huir>();
    }

    void Awake()
    {
        if (!brain) brain = GetComponent<EnemyBrain>();
        if (!persecucion) persecucion = GetComponent<Persecucion>();
        if (!huir) huir = GetComponent<Huir>();
        if (!grid) grid = FindFirstObjectByType<ChessBoardGrid>();
        if (!jugador && brain && brain.objetivo) jugador = brain.objetivo;

        if (persecucion) baseVelPersecucion = persecucion.velocidad;
        if (huir) baseVelHuir = huir.velocidad;
    }

    void OnEnable()
    {
        StartCoroutine(CheckLoop());
    }

    IEnumerator CheckLoop()
    {
        var wait = new WaitForSeconds(checkInterval);
        while (enabled)
        {
            ChequearCasillaJugador();
            yield return wait;
        }
    }

    void ChequearCasillaJugador()
    {
        if (!grid || !jugador || grid.tiles == null) return;

        // Obtener la celda bajo el jugador
        if (!grid.WorldToCell(jugador.position, out int cx, out int cy)) return;

        // Evita crash si el grid fue regenerado y cambió su tamaño
        if (cx < 0 || cy < 0 || cx >= grid.cols || cy >= grid.rows) return;

        var tile = grid.tiles[cx, cy];
        if (!tile) return;

        // Si no cambió casilla ni tipo, no hagas nada
        if (cx == lastCX && cy == lastCY && tile.type == lastTileType) return;

        lastCX = cx; lastCY = cy; lastTileType = tile.type;

        // Mapear tipo de casilla a estado del enemigo
        switch (tile.type)
        {
            case TileType.Mud:   // marrón -> Perseguir
                if (brain.CurrentState != EnemyBrain.Estado.Perseguir)
                    brain.CambiarEstado(EnemyBrain.Estado.Perseguir);
                break;

            case TileType.Ice:   // celeste -> Huir
                if (brain.CurrentState != EnemyBrain.Estado.Huir)
                    brain.CambiarEstado(EnemyBrain.Estado.Huir);
                break;

           
        }

        if (aplicarSpeedMultiplier)
        {
            float mult = Mathf.Max(0.05f, tile.speedMultiplier);
            if (!Mathf.Approximately(mult, lastMult))
            {
                if (persecucion) persecucion.velocidad = baseVelPersecucion * mult;
                if (huir) huir.velocidad = baseVelHuir * mult;
                lastMult = mult;
            }
        }
    }
}
