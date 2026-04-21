using UnityEngine;

public class EfecMoneda : MonoBehaviour
{
    [Header("Configuración de Rotación")]
    public float velocidadRotacion = 100f;

    [Header("Configuración de Flotación")]
    public float amplitudFlotacion = 0.5f;
    public float velocidadFlotacion = 1f;

    private Vector3 posicionOriginal;

    void Start()
    {
        posicionOriginal = transform.position;
    }

    void Update()
    {
        transform.Rotate(Vector3.up * velocidadRotacion * Time.deltaTime, Space.Self);

        float nuevaY = posicionOriginal.y + Mathf.Sin(Time.time * velocidadFlotacion) * amplitudFlotacion;
        transform.position = new Vector3(transform.position.x, nuevaY, transform.position.z);
    }
}
