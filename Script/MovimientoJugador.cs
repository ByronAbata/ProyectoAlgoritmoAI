using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class JugadorGridMover : MonoBehaviour
{
    [Header("Referencias")]
    public ChessBoardGrid board;
    [Tooltip("Desfase vertical para que no 'toque' el tablero")]
    public float yOffset = 1.1f;

    [Header("Movimiento continuo (como ahora)")]
    public float velocidad = 7f;
    public float velAngular = 180f;

    [Header("Movimiento por celdas (Shift presionado)")]
    public float duracionPaso = 0.18f;      // tiempo de tween 1 celda
    public float tiempoEntrePasos = 0.08f;  // evita repetir muy rápido

    [Header("Efectos de casilla")]
    public LayerMask tileLayer;             // asigna Layer "Tile"
    public float multActual = 1f;           // lectura de Tile.speedMultiplier

    CharacterController cc;
    Keyboard kb;
    bool moviendoPaso;
    float ultimoPasoTime;

    float velocidadY = 0f;
    public float gravedad = -9.81f;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
    }

    void Start()
    {
        kb = Keyboard.current;
        // Colocar centrado en la celda más cercana al arrancar
        SnapToNearestCellCenter();
    }

    void Update()
    {
        if (kb == null || board == null) return;

        ActualizarMultiplicadorDeCasilla();

        bool modoPorCeldas = kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;

        if (modoPorCeldas)
        {
            if (!moviendoPaso && Time.time - ultimoPasoTime > tiempoEntrePasos)
                LeerInputPorCeldas();
        }
        else
        {
            MovimientoContinuo();
        }
    }

    void MovimientoContinuo()
    {
        // Rotación A/D
        float giro = 0f;
        if (kb.aKey.isPressed) giro -= 1f;
        if (kb.dKey.isPressed) giro += 1f;
        transform.Rotate(0f, giro * velAngular * Time.deltaTime, 0f);

        // Avance W/S (en forward local)
        float dir = 0f;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) dir += 1f;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) dir -= 1f;

        // Gravedad
        if (!cc.isGrounded)
        {
            velocidadY += gravedad * Time.deltaTime;
        }
        else
        {
            velocidadY = 0f;
        }

        Vector3 vel = transform.forward * (dir * velocidad * multActual);
        vel.y = velocidadY;

        cc.Move(vel * Time.deltaTime);

        // Solo mantener Y si estamos dentro del tablero
        if (board.WorldToCell(transform.position, out int x, out int y))
        {
            Vector3 p = transform.position;
            p.y = yOffset;
            transform.position = p;
        }
    }

    void LeerInputPorCeldas()
    {
        Vector2Int delta = Vector2Int.zero;

        bool izq = kb.aKey.wasPressedThisFrame || kb.leftArrowKey.wasPressedThisFrame;
        bool der = kb.dKey.wasPressedThisFrame || kb.rightArrowKey.wasPressedThisFrame;
        bool up = kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame;
        bool dn = kb.sKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame;

        if (izq) delta = new Vector2Int(-1, 0);
        else if (der) delta = new Vector2Int(1, 0);
        else if (up) delta = new Vector2Int(0, 1);
        else if (dn) delta = new Vector2Int(0, -1);

        if (delta == Vector2Int.zero) return;

        // celda actual
        if (!board.WorldToCell(transform.position, out int cx, out int cy))
        {
            SnapToNearestCellCenter(); // si está fuera, corrige y sale
            return;
        }

        int nx = Mathf.Clamp(cx + delta.x, 0, board.cols - 1);
        int ny = Mathf.Clamp(cy + delta.y, 0, board.rows - 1);
        Vector3 destino = board.CellCenterWorld(nx, ny) + Vector3.up * yOffset;

        // opcional: orientar hacia la dirección del movimiento
        Vector3 look = destino - transform.position; look.y = 0f;
        if (look.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(look);

        StartCoroutine(TweenPaso(destino, duracionPaso / Mathf.Max(multActual, 0.1f)));
    }

    IEnumerator TweenPaso(Vector3 destino, float duracion)
    {
        moviendoPaso = true;
        ultimoPasoTime = Time.time;

        Vector3 origen = transform.position;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / duracion;
            transform.position = Vector3.Lerp(origen, destino, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        transform.position = destino;
        moviendoPaso = false;
    }

    void SnapToNearestCellCenter()
    {
        if (board.WorldToCell(transform.position, out int x, out int y))
            transform.position = board.CellCenterWorld(x, y) + Vector3.up * yOffset;
        else
        {
            // si cae fuera, manda al centro del tablero
            transform.position = board.CellCenterWorld(board.cols / 2, board.rows / 2) + Vector3.up * yOffset;
        }
    }

    void ActualizarMultiplicadorDeCasilla()
    {
        // Raycast corto hacia abajo para leer Tile.speedMultiplier
        if (Physics.Raycast(transform.position + Vector3.up * 0.5f, Vector3.down, out RaycastHit hit, 2f, tileLayer))
        {
            var tile = hit.collider.GetComponent<Tile>();
            multActual = tile ? tile.speedMultiplier : 1f;
        }
        else multActual = 1f;
    }

    void OnDrawGizmosSelected()
    {
        if (board && board.WorldToCell(transform.position, out int x, out int y))
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(board.CellCenterWorld(x, y) + Vector3.up * (yOffset - 0.5f),
                                new Vector3(board.cellSize, 0.1f, board.cellSize));
        }
    }
}
