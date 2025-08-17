using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Sistema dinámico de patrones de ajedrez que cambia automáticamente para una experiencia de juego más emocionante
/// </summary>
public class ChessPatternGenerator : MonoBehaviour
{
    [Header("Referencias")]
    public ChessBoardGrid grid;

    [Header("Sistema Dinámico de Patrones")]
    [Tooltip("Tiempo entre cambios de patrón automáticos")]
    [Range(2f, 30f)] public float tiempoEntreCambios = 8f;

    [Tooltip("Si debe cambiar patrones automáticamente")]
    public bool cambioAutomatico = true;

    [Tooltip("Si debe cambiar la posición central automáticamente")]
    public bool centroAleatorio = true;

    [Header("Configuración Manual")]
    public ChessPiece piecePattern = ChessPiece.Knight;
    public int centerX = 4;
    public int centerY = 4;

    [Header("Efectos Visuales")]
    [Tooltip("Duración de la transición entre patrones")]
    [Range(0.1f, 3f)] public float duracionTransicion = 1f;

    [Tooltip("Mostrar aviso antes del cambio")]
    public bool mostrarAvisos = true;

    [Range(1f, 5f)] public float tiempoAviso = 2f;

    [Header("Configuración Avanzada")]
    public bool aplicarAlInicio = true;
    public bool mantenerPatronOriginal = false;

    [Header("Balance de Juego")]
    [Tooltip("Probabilidades de cada patrón (deben sumar 1.0)")]
    [SerializeField]
    private PatternWeight[] probabilidadesPiezas = new PatternWeight[]
    {
        new PatternWeight { piece = ChessPiece.Knight, weight = 0.25f },
        new PatternWeight { piece = ChessPiece.Bishop, weight = 0.2f },
        new PatternWeight { piece = ChessPiece.Rook, weight = 0.2f },
        new PatternWeight { piece = ChessPiece.Queen, weight = 0.1f },
        new PatternWeight { piece = ChessPiece.King, weight = 0.15f },
        new PatternWeight { piece = ChessPiece.Pawn, weight = 0.1f }
    };

    [System.Serializable]
    public class PatternWeight
    {
        public ChessPiece piece;
        [Range(0f, 1f)] public float weight;
    }

    public enum ChessPiece
    {
        Knight,    // Caballo - patrón en L
        Bishop,    // Alfil - diagonales
        Rook,      // Torre - líneas rectas
        Queen,     // Reina - diagonales + líneas
        King,      // Rey - casillas adyacentes
        Pawn       // Peón - movimiento hacia adelante
    }

    // Variables privadas
    private Coroutine cambioPatronCoroutine;
    private ChessPiece patronActual;
    private bool enTransicion = false;
    private float proximoCambio;

    // Eventos para UI/Audio
    public System.Action<ChessPiece> OnPatronCambiado;
    public System.Action<float> OnAvisoCambio;

    void Start()
    {
        patronActual = piecePattern;
        proximoCambio = Time.time + tiempoEntreCambios;

        if (aplicarAlInicio)
        {
            GenerarPatron();
        }

        if (cambioAutomatico)
        {
            IniciarCambioAutomatico();
        }
    }

    void Update()
    {
        // Mostrar avisos de cambio próximo
        if (cambioAutomatico && mostrarAvisos && !enTransicion)
        {
            float tiempoRestante = proximoCambio - Time.time;
            if (tiempoRestante <= tiempoAviso && tiempoRestante > 0)
            {
                OnAvisoCambio?.Invoke(tiempoRestante);
            }
        }
    }

    public void IniciarCambioAutomatico()
    {
        if (cambioPatronCoroutine != null)
            StopCoroutine(cambioPatronCoroutine);

        cambioPatronCoroutine = StartCoroutine(CicloAutomaticoCambios());
    }

    public void DetenerCambioAutomatico()
    {
        cambioAutomatico = false;
        if (cambioPatronCoroutine != null)
        {
            StopCoroutine(cambioPatronCoroutine);
            cambioPatronCoroutine = null;
        }
    }

    IEnumerator CicloAutomaticoCambios()
    {
        while (cambioAutomatico)
        {
            yield return new WaitForSeconds(tiempoEntreCambios);

            if (!enTransicion)
            {
                yield return StartCoroutine(CambiarPatronConTransicion());
            }
        }
    }

    IEnumerator CambiarPatronConTransicion()
    {
        enTransicion = true;

        // Seleccionar nuevo patrón aleatorio (diferente al actual)
        ChessPiece nuevoPatron = SeleccionarPatronAleatorio();
        while (nuevoPatron == patronActual && System.Enum.GetValues(typeof(ChessPiece)).Length > 1)
        {
            nuevoPatron = SeleccionarPatronAleatorio();
        }

        // Cambiar centro si está habilitado
        if (centroAleatorio)
        {
            GenerarCentroAleatorio();
        }

        // Transición visual suave
        yield return StartCoroutine(TransicionSuave(nuevoPatron));

        patronActual = nuevoPatron;
        piecePattern = nuevoPatron;
        proximoCambio = Time.time + tiempoEntreCambios;

        OnPatronCambiado?.Invoke(nuevoPatron);

        Debug.Log($"[Chess Pattern] Nuevo patrón: {nuevoPatron} en ({centerX}, {centerY})");

        enTransicion = false;
    }

    ChessPiece SeleccionarPatronAleatorio()
    {
        float valorAleatorio = Random.Range(0f, 1f);
        float acumulado = 0f;

        for (int i = 0; i < probabilidadesPiezas.Length; i++)
        {
            acumulado += probabilidadesPiezas[i].weight;
            if (valorAleatorio <= acumulado)
            {
                return probabilidadesPiezas[i].piece;
            }
        }

        // Fallback
        return (ChessPiece)Random.Range(0, System.Enum.GetValues(typeof(ChessPiece)).Length);
    }

    void GenerarCentroAleatorio()
    {
        // Evitar bordes para patrones más interesantes
        int margen = 1;
        centerX = Random.Range(margen, grid.cols - margen);
        centerY = Random.Range(margen, grid.rows - margen);
    }

    IEnumerator TransicionSuave(ChessPiece nuevoPatron)
    {
        // Fase 1: Limpiar patrón actual gradualmente
        yield return StartCoroutine(LimpiarPatronGradual());

        // Fase 2: Aplicar nuevo patrón gradualmente
        piecePattern = nuevoPatron;
        yield return StartCoroutine(AplicarPatronGradual());
    }

    IEnumerator LimpiarPatronGradual()
    {
        List<Vector2Int> casillasEspeciales = new List<Vector2Int>();

        // Encontrar todas las casillas que no son Light/Dark
        for (int x = 0; x < grid.cols; x++)
        {
            for (int y = 0; y < grid.rows; y++)
            {
                var tile = grid.tiles[x, y];
                if (tile && (tile.type == TileType.Mud || tile.type == TileType.Ice || tile.type == TileType.Danger))
                {
                    casillasEspeciales.Add(new Vector2Int(x, y));
                }
            }
        }

        // Limpiar casillas una por una
        casillasEspeciales = ShuffleList(casillasEspeciales);
        float tiempoPorCasilla = duracionTransicion / (casillasEspeciales.Count + 1);

        foreach (var pos in casillasEspeciales)
        {
            var tile = grid.tiles[pos.x, pos.y];
            if (tile)
            {
                bool isDark = ((pos.x + pos.y) % 2 == 1);
                tile.type = isDark ? TileType.Dark : TileType.Light;
                AplicarMaterialACasilla(pos.x, pos.y);
            }
            yield return new WaitForSeconds(tiempoPorCasilla);
        }
    }

    IEnumerator AplicarPatronGradual()
    {
        // Generar nuevo patrón sin aplicar visualmente
        var patronTemporal = GenerarPatronSinAplicar();

        // Aplicar casillas una por una
        patronTemporal = ShuffleList(patronTemporal);
        float tiempoPorCasilla = duracionTransicion / (patronTemporal.Count + 1);

        foreach (var datos in patronTemporal)
        {
            var tile = grid.tiles[datos.x, datos.y];
            if (tile)
            {
                tile.type = datos.tipo;
                AplicarMaterialACasilla(datos.x, datos.y);
            }
            yield return new WaitForSeconds(tiempoPorCasilla);
        }
    }

    List<PatronData> GenerarPatronSinAplicar()
    {
        List<PatronData> patron = new List<PatronData>();

        switch (piecePattern)
        {
            case ChessPiece.Knight:
                patron = GenerarDatosCaballo();
                break;
            case ChessPiece.Bishop:
                patron = GenerarDatosAlfil();
                break;
            case ChessPiece.Rook:
                patron = GenerarDatosTorre();
                break;
            case ChessPiece.Queen:
                patron = GenerarDatosReina();
                break;
            case ChessPiece.King:
                patron = GenerarDatosRey();
                break;
            case ChessPiece.Pawn:
                patron = GenerarDatosPeon();
                break;
        }

        return patron;
    }

    // Métodos auxiliares para generar datos de patrones
    List<PatronData> GenerarDatosCaballo()
    {
        List<PatronData> datos = new List<PatronData>();
        int[] movX = { 2, 2, -2, -2, 1, 1, -1, -1 };
        int[] movY = { 1, -1, 1, -1, 2, -2, 2, -2 };

        for (int i = 0; i < movX.Length; i++)
        {
            int newX = centerX + movX[i];
            int newY = centerY + movY[i];

            if (EsPosicionValida(newX, newY))
            {
                datos.Add(new PatronData(newX, newY, (i % 2 == 0) ? TileType.Mud : TileType.Ice));
            }
        }

        if (EsPosicionValida(centerX, centerY))
        {
            datos.Add(new PatronData(centerX, centerY, TileType.Danger));
        }

        return datos;
    }

    List<PatronData> GenerarDatosAlfil()
    {
        List<PatronData> datos = new List<PatronData>();

        for (int i = 1; i < Mathf.Max(grid.cols, grid.rows); i++)
        {
            AgregarSiValido(datos, centerX + i, centerY + i, TileType.Mud);
            AgregarSiValido(datos, centerX - i, centerY + i, TileType.Ice);
            AgregarSiValido(datos, centerX + i, centerY - i, TileType.Ice);
            AgregarSiValido(datos, centerX - i, centerY - i, TileType.Mud);
        }

        if (EsPosicionValida(centerX, centerY))
        {
            datos.Add(new PatronData(centerX, centerY, TileType.Danger));
        }

        return datos;
    }

    List<PatronData> GenerarDatosTorre()
    {
        List<PatronData> datos = new List<PatronData>();

        for (int i = 0; i < Mathf.Max(grid.cols, grid.rows); i++)
        {
            if (i != centerX) AgregarSiValido(datos, i, centerY, TileType.Mud);
            if (i != centerY) AgregarSiValido(datos, centerX, i, TileType.Ice);
        }

        if (EsPosicionValida(centerX, centerY))
        {
            datos.Add(new PatronData(centerX, centerY, TileType.Danger));
        }

        return datos;
    }

    List<PatronData> GenerarDatosReina()
    {
        List<PatronData> datos = new List<PatronData>();
        datos.AddRange(GenerarDatosTorre());
        datos.AddRange(GenerarDatosAlfil());
        return datos;
    }

    List<PatronData> GenerarDatosRey()
    {
        List<PatronData> datos = new List<PatronData>();

        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                if (dx == 0 && dy == 0) continue;

                int newX = centerX + dx;
                int newY = centerY + dy;

                if (EsPosicionValida(newX, newY))
                {
                    TileType tipo = ((dx + dy) % 2 == 0) ? TileType.Mud : TileType.Ice;
                    datos.Add(new PatronData(newX, newY, tipo));
                }
            }
        }

        if (EsPosicionValida(centerX, centerY))
        {
            datos.Add(new PatronData(centerX, centerY, TileType.Danger));
        }

        return datos;
    }

    List<PatronData> GenerarDatosPeon()
    {
        List<PatronData> datos = new List<PatronData>();

        AgregarSiValido(datos, centerX, centerY + 1, TileType.Mud);
        AgregarSiValido(datos, centerX, centerY + 2, TileType.Mud);
        AgregarSiValido(datos, centerX - 1, centerY + 1, TileType.Ice);
        AgregarSiValido(datos, centerX + 1, centerY + 1, TileType.Ice);

        if (EsPosicionValida(centerX, centerY))
        {
            datos.Add(new PatronData(centerX, centerY, TileType.Danger));
        }

        return datos;
    }

    void AgregarSiValido(List<PatronData> lista, int x, int y, TileType tipo)
    {
        if (EsPosicionValida(x, y))
        {
            lista.Add(new PatronData(x, y, tipo));
        }
    }

    // Métodos originales adaptados
    [ContextMenu("Generar Patrón")]
    public void GenerarPatron()
    {
        if (!ValidarGrid()) return;

        if (!mantenerPatronOriginal)
        {
            ResetearCasillas();
        }

        var patronDatos = GenerarPatronSinAplicar();
        foreach (var datos in patronDatos)
        {
            grid.tiles[datos.x, datos.y].type = datos.tipo;
        }

        AplicarColores();
        Debug.Log($"Patrón de {piecePattern} aplicado desde posición ({centerX}, {centerY})");
    }

    bool ValidarGrid()
    {
        if (!grid)
        {
            grid = GetComponent<ChessBoardGrid>();
            if (!grid) grid = FindFirstObjectByType<ChessBoardGrid>();
        }

        if (!grid || grid.tiles == null)
        {
            Debug.LogError("No se encontró ChessBoardGrid válido!");
            return false;
        }
        return true;
    }

    void ResetearCasillas()
    {
        for (int x = 0; x < grid.cols; x++)
        {
            for (int y = 0; y < grid.rows; y++)
            {
                var tile = grid.tiles[x, y];
                if (tile)
                {
                    bool isDark = ((x + y) % 2 == 1);
                    tile.type = isDark ? TileType.Dark : TileType.Light;
                }
            }
        }
    }

    bool EsPosicionValida(int x, int y)
    {
        return x >= 0 && x < grid.cols && y >= 0 && y < grid.rows;
    }

    void AplicarColores()
    {
        for (int x = 0; x < grid.cols; x++)
        {
            for (int y = 0; y < grid.rows; y++)
            {
                AplicarMaterialACasilla(x, y);
            }
        }
    }

    void AplicarMaterialACasilla(int x, int y)
    {
        var tile = grid.tiles[x, y];
        if (!tile) return;

        var renderer = tile.GetComponent<Renderer>();
        if (!renderer) return;

        Material materialAAplicar = GetMaterialForTileType(tile.type);
        if (materialAAplicar != null)
        {
            renderer.sharedMaterial = materialAAplicar;
        }
    }

    Material GetMaterialForTileType(TileType type)
    {
        switch (type)
        {
            case TileType.Mud: return grid.mudMat;
            case TileType.Ice: return grid.iceMat;
            case TileType.Light: return grid.lightMat;
            case TileType.Dark: return grid.darkMat;
            case TileType.Danger: return grid.mudMat;
            default: return grid.lightMat;
        }
    }

    // Métodos de utilidad
    List<T> ShuffleList<T>(List<T> lista)
    {
        for (int i = lista.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            T temp = lista[i];
            lista[i] = lista[randomIndex];
            lista[randomIndex] = temp;
        }
        return lista;
    }

    // Métodos públicos para control externo
    public void CambiarPatronManual(ChessPiece nuevaPieza)
    {
        DetenerCambioAutomatico();
        piecePattern = nuevaPieza;
        GenerarPatron();
    }

    public void CambiarCentro(int x, int y)
    {
        centerX = Mathf.Clamp(x, 0, grid.cols - 1);
        centerY = Mathf.Clamp(y, 0, grid.rows - 1);
        GenerarPatron();
    }

    public void ReiniciarCambioAutomatico()
    {
        cambioAutomatico = true;
        IniciarCambioAutomatico();
    }

    // Clases auxiliares
    [System.Serializable]
    public class PatronData
    {
        public int x, y;
        public TileType tipo;

        public PatronData(int x, int y, TileType tipo)
        {
            this.x = x;
            this.y = y;
            this.tipo = tipo;
        }
    }

    void OnDisable()
    {
        DetenerCambioAutomatico();
    }
}