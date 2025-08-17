using UnityEngine;

public class ControlCamara : MonoBehaviour
{
    [Header("Configuraci�n de C�mara")]
    public Transform objetivo;

    [Header("Suavizado (Opcional)")]
    public bool usarSuavizado = true;
    public float velocidadRotacion = 2f;

    void Start()
    {
        // Verificar que el objetivo est� asignado
        if (objetivo == null)
        {
            Debug.LogWarning("No se ha asignado un objetivo a la c�mara: " + gameObject.name);
        }
    }

    void Update()
    {
        // Verificar que el objetivo existe antes de usarlo
        if (objetivo == null) return;

        if (usarSuavizado)
        {
            // Rotaci�n suave hacia el objetivo
            Vector3 direccion = objetivo.position - transform.position;
            Quaternion rotacionDeseada = Quaternion.LookRotation(direccion);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotacionDeseada, velocidadRotacion * Time.deltaTime);
        }
        else
        {
            // Rotaci�n directa (tu c�digo original)
            transform.LookAt(objetivo);
        }
    }
}