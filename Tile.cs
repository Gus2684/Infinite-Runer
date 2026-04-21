using UnityEngine;

public class Tile : MonoBehaviour
{
    SpawnPiso spawnPiso;

    void Start()
    {
        spawnPiso = GameObject.FindObjectOfType<SpawnPiso>();
    }

    private void OnTriggerExit(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            spawnPiso.Suelo();
            Destroy(gameObject, 2);
        }
    }
}