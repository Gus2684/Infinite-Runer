using UnityEngine;
using System.Collections;

public class Huevo : MonoBehaviour
{
    [Header("Movimiento Base")]
    public float velocidad = 5f;
    public float aceleracion = 0.2f;
    public float velocidadMax = 25f;
    public Rigidbody rb;

    [Header("Configuración de Carriles")]
    public float distanciaCarril = 2.5f;
    public float velocidadCambio = 15f;
    private int carrilActual = 1;

    [Header("Salto y Caída")]
    public float fuerzaSalto = 8f;
    public float multiplicadorCaida = 2.5f;
    public float fuerzaCaidaRapida = 15f;
    public LayerMask capaSuelo;
    public Transform groundCheck;
    private bool enElSuelo;

    [Header("Animaciones de Escala")]
    public Vector3 escalaInicial = new Vector3(0.1f, 0.1f, 0.1f);
    public Vector3 escalaFinal = new Vector3(1f, 1f, 1f);
    public float duracionAparicion = 0.5f;
    public float duracionMuerte = 0.5f;
    public float retrasoReinicio = 1.5f;

    [Header("Estado del Jugador (Stats)")]
    public int monedasRecolectadas = 0;
    public bool tieneEscudo = false;
    private int multiplicadorMonedas = 1;
    private bool estaMuerto = false; // Nueva bandera para evitar múltiples muertes

    private void Start()
    {
        // Al iniciar, aplicamos la escala pequeña y lanzamos la animación
        transform.localScale = escalaInicial;
        StartCoroutine(AnimarEscala(escalaInicial, escalaFinal, duracionAparicion));
    }

    private void Update()
    {
        if (estaMuerto) return; // Si murió, no procesamos inputs
        if (GameManager.instancia != null && !GameManager.instancia.juegoIniciado) return;

        if (velocidad < velocidadMax)
        {
            velocidad += aceleracion * Time.deltaTime;
        }

        ManejarInputs();
        ManejarSalto();
    }

    private void FixedUpdate()
    {
        if (estaMuerto || (GameManager.instancia != null && !GameManager.instancia.juegoIniciado)) return;

        Vector3 movimientoAdelante = Vector3.forward * velocidad * Time.fixedDeltaTime;
        Vector3 posicionObjetivo = rb.position;

        if (carrilActual == 0) posicionObjetivo.x = -distanciaCarril;
        else if (carrilActual == 1) posicionObjetivo.x = 0;
        else if (carrilActual == 2) posicionObjetivo.x = distanciaCarril;

        Vector3 nuevaPosicion = new Vector3(
            Mathf.Lerp(rb.position.x, posicionObjetivo.x, velocidadCambio * Time.fixedDeltaTime),
            rb.position.y,
            rb.position.z
        );

        rb.MovePosition(nuevaPosicion + movimientoAdelante);

        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector3.up * Physics.gravity.y * (multiplicadorCaida - 1) * Time.fixedDeltaTime;
        }
    }

    // --- CORRUTINA PARA ANIMAR LA ESCALA ---
    private IEnumerator AnimarEscala(Vector3 inicio, Vector3 fin, float tiempo)
    {
        float transcurrido = 0;
        while (transcurrido < tiempo)
        {
            // Interpolamos la escala usando un tiempo real (por si la escena está congelada)
            transform.localScale = Vector3.Lerp(inicio, fin, transcurrido / tiempo);
            transcurrido += Time.unscaledDeltaTime;
            yield return null;
        }
        transform.localScale = fin;
    }

    private void ManejarInputs()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            carrilActual++;
            if (carrilActual > 2) carrilActual = 2;
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            carrilActual--;
            if (carrilActual < 0) carrilActual = 0;
        }
    }

    private void ManejarSalto()
    {
        if (groundCheck != null)
            enElSuelo = Physics.CheckSphere(groundCheck.position, 0.1f, capaSuelo);

        if ((Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space)) && enElSuelo)
        {
            if (Mathf.Abs(rb.linearVelocity.y) < 0.1f)
            {
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
                rb.AddForce(Vector3.up * fuerzaSalto, ForceMode.Impulse);
            }
        }

        if ((Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) && !enElSuelo)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, -fuerzaCaidaRapida, rb.linearVelocity.z);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstaculo") && !estaMuerto)
        {
            if (tieneEscudo)
            {
                Destroy(collision.gameObject);
                tieneEscudo = false;
            }
            else
            {
                StartCoroutine(SecuenciaMuerte());
            }
        }
    }

    // --- NUEVA SECUENCIA DE MUERTE ---
    private IEnumerator SecuenciaMuerte()
    {
        estaMuerto = true;

        // 1. Congelar la escena (Físicas y tiempo de juego)
        Time.timeScale = 0f;

        // 2. Animar escala de "más a menos" (Usamos unscaledDeltaTime en la corrutina de arriba)
        yield return StartCoroutine(AnimarEscala(transform.localScale, escalaInicial, duracionMuerte));

        // 3. Esperar un momento antes de reiniciar (Tiempo real porque Time.timeScale es 0)
        yield return new WaitForSecondsRealtime(retrasoReinicio);

        // 4. IMPORTANTE: Resetear el tiempo a 1 antes de cargar la escena
        Time.timeScale = 1f;

        if (GameManager.instancia != null)
            GameManager.instancia.ReiniciarJuego();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (estaMuerto) return;

        if (other.CompareTag("Moneda"))
        {
            int valorDeEstaMoneda = 1;
            Moneda scriptMoneda = other.GetComponent<Moneda>();
            if (scriptMoneda != null) valorDeEstaMoneda = scriptMoneda.valor;
            monedasRecolectadas += (valorDeEstaMoneda * multiplicadorMonedas);
            if (GameManager.instancia != null) GameManager.instancia.ActualizarMonedas(monedasRecolectadas);
            Destroy(other.gameObject);
        }

        if (other.CompareTag("PowerUp"))
        {
            PowerUp pu = other.GetComponent<PowerUp>();
            if (pu != null) StartCoroutine(ActivarHabilidad(pu.tipo, pu.duracion, pu.intensidad));
            Destroy(other.gameObject);
        }
    }

    private IEnumerator ActivarHabilidad(TipoPowerUp tipo, float duracion, float intensidad)
    {
        float velocidadOriginal = velocidad;
        switch (tipo)
        {
            case TipoPowerUp.SuperVelocidad: velocidad *= intensidad; break;
            case TipoPowerUp.Escudo: tieneEscudo = true; break;
            case TipoPowerUp.Multiplicador: multiplicadorMonedas = (int)intensidad; break;
        }
        yield return new WaitForSeconds(duracion);
        switch (tipo)
        {
            case TipoPowerUp.SuperVelocidad: velocidad = velocidadOriginal; break;
            case TipoPowerUp.Multiplicador: multiplicadorMonedas = 1; break;
        }
    }
}