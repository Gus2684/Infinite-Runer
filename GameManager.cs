using UnityEngine;
using TMPro; // Necesario para los textos de la interfaz
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Esto crea una conexión global. El Huevo puede hablarle a este script
    // simplemente diciendo "GameManager.instancia..."
    public static GameManager instancia;

    [Header("Estado del Juego")]
    public bool juegoIniciado = false;

    [Header("UI - Interfaces")]
    public GameObject panelMenuPrincipal;
    public TextMeshProUGUI textoContador;

    private void Awake()
    {
        // Configuramos la conexión global al despertar
        if (instancia == null) instancia = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Al empezar la escena: mostramos el menú, el contador en 0, y el juego pausado
        if (panelMenuPrincipal != null) panelMenuPrincipal.SetActive(true);
        ActualizarMonedas(0);
        juegoIniciado = false;
    }

    // Esta función es la que llamará el botón "JUGAR"
    public void IniciarJuego()
    {
        if (panelMenuPrincipal != null) panelMenuPrincipal.SetActive(false);
        juegoIniciado = true; // ¡A correr!
    }

    // El Huevo llama a esta función cada vez que agarra comida
    public void ActualizarMonedas(int cantidad)
    {
        if (textoContador != null)
        {
            textoContador.text = "Comida: " + cantidad;
        }
    }

    // El Huevo llama a esta función cuando choca contra un obstáculo sin escudo
    public void ReiniciarJuego()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
