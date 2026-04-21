using UnityEngine;
using System.Collections.Generic;

public class DecoradorPlataforma : MonoBehaviour
{
    [Header("Coleccionables")]
    public GameObject[] monedasPrefabs;
    public GameObject[] powerUpPrefabs;
    [Range(0, 1)] public float probabilidadPowerUp = 0.2f;

    [Header("Obstáculos")]
    public GameObject[] obstaculosPrefabs;

    [Header("Puntos de Spawn")]
    public Transform[] puntosDeSpawn;

    void Start()
    {
        GenerarContenido();
    }

    void GenerarContenido()
    {
        List<int> carrilesLibres = new List<int> { 0, 1, 2 };

        int cantidadObstaculos = Random.Range(1, 3);
        for (int i = 0; i < cantidadObstaculos; i++)
        {
            int indiceAleatorio = Random.Range(0, carrilesLibres.Count);
            int carrilElegido = carrilesLibres[indiceAleatorio];

            GameObject obs = obstaculosPrefabs[Random.Range(0, obstaculosPrefabs.Length)];
            Instantiate(obs, puntosDeSpawn[carrilElegido].position, Quaternion.identity, transform);

            carrilesLibres.RemoveAt(indiceAleatorio);
        }

        foreach (int carril in carrilesLibres)
        {
            float azar = Random.value;

            if (azar < probabilidadPowerUp && powerUpPrefabs.Length > 0)
            {
                GameObject pu = powerUpPrefabs[Random.Range(0, powerUpPrefabs.Length)];
                Instantiate(pu, puntosDeSpawn[carril].position, Quaternion.identity, transform);
            }
            else if (azar < 0.6f)
            {
                GameObject mon = monedasPrefabs[Random.Range(0, monedasPrefabs.Length)];
                Instantiate(mon, puntosDeSpawn[carril].position, Quaternion.identity, transform);
            }
        }
    }
}