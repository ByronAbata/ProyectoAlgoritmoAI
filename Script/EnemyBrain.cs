using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Persecucion))]
[RequireComponent(typeof(Huir))]
public class EnemyBrain : MonoBehaviour
{
    public enum Estado { Perseguir, Huir }

    [Header("Referencias de Scripts")]
    public Persecucion persecucion;
    public Huir huir;

    [Header("Objetivo")]
    public Transform objetivo;

    [Header("Temporizador (opcional)")]
    public bool usarTemporizador = false;
    public float duracionPersecucion = 8f;
    public float duracionHuida = 4f;

    [Header("Control externo (casillas, power-ups, etc.)")]
    [Tooltip("Si está activo, el temporizador NO cambiará el estado mientras haya control externo.")]
    public bool controlExternoActivo = false;

    private Estado estadoActual;
    private float tiempo;

    // === Property pública para que otros scripts consulten el estado actual ===
    public Estado CurrentState => estadoActual;

    void Reset()
    {
        persecucion = GetComponent<Persecucion>();
        huir = GetComponent<Huir>();
    }

    void Awake()
    {
        if (!persecucion) persecucion = GetComponent<Persecucion>();
        if (!huir) huir = GetComponent<Huir>();

        // Propagar objetivo inicial si ya está asignado en el inspector
        if (objetivo) PropagarObjetivo(objetivo);

        CambiarEstado(Estado.Perseguir);
    }

    void Update()
    {
        // Si el estado lo controla otro sistema (p.ej. casillas), no usamos temporizador
        if (controlExternoActivo) return;

        if (!usarTemporizador) return;

        tiempo += Time.deltaTime;
        if (estadoActual == Estado.Perseguir && tiempo >= duracionPersecucion)
        {
            CambiarEstado(Estado.Huir);
        }
        else if (estadoActual == Estado.Huir && tiempo >= duracionHuida)
        {
            CambiarEstado(Estado.Perseguir);
        }
    }

    public void CambiarEstado(Estado nuevo)
    {
        estadoActual = nuevo;
        tiempo = 0f;

        if (persecucion) persecucion.enabled = (estadoActual == Estado.Perseguir);
        if (huir) huir.enabled = (estadoActual == Estado.Huir);
    }

    // === API pública ===

    /// <summary>Actualiza el objetivo y lo propaga a los scripts de movimiento.</summary>
    public void SetObjetivo(Transform nuevoObjetivo)
    {
        if (!nuevoObjetivo) return;
        objetivo = nuevoObjetivo;
        PropagarObjetivo(nuevoObjetivo);
    }

    /// <summary>Activa control externo (p.ej. casillas) por X segundos.</summary>
    public void ControlExternoPor(float segundos)
    {
        StopAllCoroutines();
        StartCoroutine(CoControlExterno(segundos));
    }

    /// <summary>Forzar huida por X segundos y luego volver a perseguir.</summary>
    public void ForzarHuida(float segundos)
    {
        CambiarEstado(Estado.Huir);
        StopAllCoroutines();
        StartCoroutine(VolverAPerseguir(segundos));
    }

    // === Internos ===
    void PropagarObjetivo(Transform t)
    {
        if (persecucion) persecucion.objetivo = t;
        if (huir) huir.objetivo = t;
    }

    private IEnumerator VolverAPerseguir(float segundos)
    {
        yield return new WaitForSeconds(segundos);
        CambiarEstado(Estado.Perseguir);
    }

    private IEnumerator CoControlExterno(float s)
    {
        controlExternoActivo = true;
        yield return new WaitForSeconds(s);
        controlExternoActivo = false;
    }
}
