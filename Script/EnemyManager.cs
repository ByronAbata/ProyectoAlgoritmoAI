using UnityEngine;
using System.Collections.Generic;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance;

    [Header("Enemigos")]
    public GameObject enemigoPrefab;       // Prefab del enemigo
    public Transform enemigosParent;       // Empty para agruparlos

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void SpawnEnemigo(Vector3 nearPosition)
    {
        Vector3 spawnPos = nearPosition + new Vector3(1, 0, 1); // posición cerca
        GameObject nuevo = Instantiate(enemigoPrefab, spawnPos, Quaternion.identity, enemigosParent);
        nuevo.tag = "Enemigo";
    }

    public void EliminarEnemigo()
    {
        GameObject[] enemigos = GameObject.FindGameObjectsWithTag("Enemigo");

        if (enemigos.Length == 0) return;

        Destroy(enemigos[0]);

        if (enemigos.Length == 1) // acabas de eliminar el último
        {
            Debug.Log("🎉 ¡Ganaste! No quedan enemigos.");
            // Aquí puedes cargar escena de victoria, mostrar UI, etc.
        }
    }

    public int GetCantidadEnemigos()
    {
        return GameObject.FindGameObjectsWithTag("Enemigo").Length;
    }
}
