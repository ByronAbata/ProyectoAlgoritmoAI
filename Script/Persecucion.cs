using UnityEngine;

public class Persecucion : MonoBehaviour
{
    [Header("Configuración de Persecución")]
    public float velocidad = 5f;
    public Transform objetivo;

    [Header("Opciones")]
    public bool mantenerAlturaY = true;
    public bool usarMovimientoSuave = false;

    [Header("Restricción de Movimiento")]
    public ChessBoardGrid grid;

    private float alturaInicial;

    void Start()
    {
        alturaInicial = transform.position.y;
        if (!grid) grid = FindFirstObjectByType<ChessBoardGrid>();
        if (objetivo == null)
        {
            Debug.LogWarning("No se ha asignado un objetivo para perseguir: " + gameObject.name);
        }
    }

    void Update()
    {
        if (objetivo == null) return;

        if (usarMovimientoSuave) MovimientoSuave();
        else MovimientoDirecto();
    }

    void MovimientoDirecto()
    {
        Vector3 posicionActual = transform.position;
        float x = posicionActual.x;
        float z = posicionActual.z;

        if (objetivo.position.x > x) x += velocidad * Time.deltaTime;
        else if (objetivo.position.x < x) x -= velocidad * Time.deltaTime;

        if (objetivo.position.z > z) z += velocidad * Time.deltaTime;
        else if (objetivo.position.z < z) z -= velocidad * Time.deltaTime;

        float y = mantenerAlturaY ? alturaInicial : posicionActual.y;
        Vector3 nuevaPosicion = new Vector3(x, y, z);

        if (grid && grid.WorldToCell(nuevaPosicion, out int cx, out int cy))
        {
            if (cx >= 0 && cx < grid.cols && cy >= 0 && cy < grid.rows)
            {
                transform.position = nuevaPosicion;
            }
        }
    }

    void MovimientoSuave()
    {
        Vector3 destino = new Vector3(
            objetivo.position.x,
            mantenerAlturaY ? alturaInicial : objetivo.position.y,
            objetivo.position.z
        );

        Vector3 nuevaPosicion = Vector3.MoveTowards(transform.position, destino, velocidad * Time.deltaTime);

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
        if (objetivo != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, objetivo.position);
            Gizmos.DrawWireSphere(objetivo.position, 0.5f);
        }
    }
}
