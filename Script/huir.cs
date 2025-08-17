using UnityEngine;

public class Huir : MonoBehaviour
{
    [Header("Configuración de Huida")]
    public float velocidad = 5f;
    public Transform objetivo;

    [Header("Restricciones")]
    public bool mantenerAlturaY = true;

    [Header("Configuración Avanzada")]
    public float distanciaMinima = 2f;
    public bool soloHuirCuandoCerca = false;

    [Header("Restricción de Movimiento")]
    public ChessBoardGrid grid;

    private float alturaInicial;

    void Start()
    {
        alturaInicial = transform.position.y;
        if (!grid) grid = FindFirstObjectByType<ChessBoardGrid>();
        if (objetivo == null)
        {
            Debug.LogWarning("No se ha asignado un objetivo del cual huir: " + gameObject.name);
        }
    }

    void Update()
    {
        if (objetivo == null) return;

        Vector3 posicionActual = transform.position;
        Vector3 nuevaPosicion = posicionActual;

        if (soloHuirCuandoCerca)
        {
            float distancia = Vector3.Distance(posicionActual, objetivo.position);
            if (distancia > distanciaMinima) return;
        }

        if (objetivo.position.x > posicionActual.x) nuevaPosicion.x -= velocidad * Time.deltaTime;
        else if (objetivo.position.x < posicionActual.x) nuevaPosicion.x += velocidad * Time.deltaTime;

        if (objetivo.position.z > posicionActual.z) nuevaPosicion.z -= velocidad * Time.deltaTime;
        else if (objetivo.position.z < posicionActual.z) nuevaPosicion.z += velocidad * Time.deltaTime;

        if (mantenerAlturaY) nuevaPosicion.y = alturaInicial;

        // ✅ Verificar si la nueva posición está dentro del grid
        if (grid && grid.WorldToCell(nuevaPosicion, out int cx, out int cy))
        {
            if (cx >= 0 && cx < grid.cols && cy >= 0 && cy < grid.rows)
            {
                transform.position = nuevaPosicion;
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (objetivo != null && soloHuirCuandoCerca)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, distanciaMinima);
        }
    }
}
