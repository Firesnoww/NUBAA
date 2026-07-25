using UnityEngine;

public class ZonaEntregaResultado : MonoBehaviour
{
    [Header("Interfaz")]
    public GameObject interfazEntregar;

    [Header("Tecla")]
    public KeyCode teclaEntregar = KeyCode.E;

    [Header("Sonidos")]
    public AudioSource audioSource;
    public AudioClip sonidoEntregaCorrecta;
    public AudioClip sonidoEntregaIncorrecta;

    [Header("Efectos entrega final")]
    public GameObject efectoEntregaCorrecta;
    public GameObject efectoEntregaIncorrecta;
    public Transform puntoEfectoEntregaFinal;

    private bool jugadorDentro;

    [Header("Efecto visual de error")]
    public EfectoErrorVignette efectoErrorVignette;

    private void Start()
    {
        ActualizarUI();
    }

    private void Update()
    {
        if (!jugadorDentro)
            return;

        ActualizarUI();

        if (Input.GetKeyDown(teclaEntregar))
            EntregarResultado();
    }

    private void EntregarResultado()
    {
        if (!ZonaIngrediente.TieneResultadoEnMano())
            return;

        GameObject resultado = ZonaIngrediente.ObtenerObjetoEnMano();

        if (resultado == null)
            return;

        ResultadoMedicinaObjeto resultadoInfo = resultado.GetComponent<ResultadoMedicinaObjeto>();

        if (resultadoInfo == null)
            resultadoInfo = resultado.GetComponentInChildren<ResultadoMedicinaObjeto>();

        bool esCorrecta = resultadoInfo != null && resultadoInfo.esRecetaCorrecta;

        if (esCorrecta)
        {
            CrearEfecto(efectoEntregaCorrecta, puntoEfectoEntregaFinal);
            ReproducirSonido(sonidoEntregaCorrecta);
        }
        else
        {
            CrearEfecto(efectoEntregaIncorrecta, puntoEfectoEntregaFinal);
            ReproducirSonido(sonidoEntregaIncorrecta);

            if (efectoErrorVignette != null)
                efectoErrorVignette.ActivarEfectoError();
        }

        resultado.transform.SetParent(null);
        Destroy(resultado);

        ZonaIngrediente.VaciarMano();
        ZonaIngrediente.BloquearTomaIngredientes(false);

        ActualizarUI();

        Debug.Log("Medicina entregada. Ya puedes tomar nuevos ingredientes.");
    }

    private void ActualizarUI()
    {
        if (interfazEntregar != null)
            interfazEntregar.SetActive(jugadorDentro && ZonaIngrediente.TieneResultadoEnMano());
    }

    private void CrearEfecto(GameObject prefabEfecto, Transform punto)
    {
        if (prefabEfecto == null || punto == null)
            return;

        Instantiate(prefabEfecto, punto.position, punto.rotation);
    }

    private void ReproducirSonido(AudioClip clip)
    {
        if (audioSource == null || clip == null)
            return;

        audioSource.PlayOneShot(clip);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        jugadorDentro = true;
        ActualizarUI();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        jugadorDentro = false;
        ActualizarUI();
    }
}