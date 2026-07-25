using UnityEngine;

public class ZonaIngrediente : MonoBehaviour
{
    [Header("Objeto que entrega esta zona")]
    public GameObject prefabIngrediente;

    [Header("Punto donde se sostiene el objeto")]
    public Transform puntoManoJugador;

    [Header("Interfaz")]
    public GameObject interfazTomar;

    [Header("Tecla")]
    public KeyCode teclaTomar = KeyCode.E;

    private bool jugadorDentro;

    private static GameObject objetoEnMano;
    private static bool tomaIngredientesBloqueada;

    [Header("Efectos")]
    public GameObject efectoAlTomar;
    public Transform puntoEfectoMano;

    [Header("Sonido")]
    public AudioSource audioSource;
    public AudioClip sonidoTomar;

    private void Start()
    {
        ActualizarUI();
    }

    private void Update()
    {
        if (!jugadorDentro)
            return;

        ActualizarUI();

        if (Input.GetKeyDown(teclaTomar))
            TomarObjeto();
    }

    private void TomarObjeto()
    {
        if (tomaIngredientesBloqueada)
        {
            Debug.Log("Debes entregar primero la medicina creada.");
            return;
        }

        if (objetoEnMano != null)
        {
            Debug.Log("Ya tienes un objeto en la mano.");
            return;
        }

        if (prefabIngrediente == null || puntoManoJugador == null)
        {
            Debug.LogWarning("Falta asignar prefabIngrediente o puntoManoJugador.");
            return;
        }

        GameObject nuevoObjeto = Instantiate(prefabIngrediente);

        Rigidbody rb = nuevoObjeto.GetComponent<Rigidbody>();
        if (rb == null)
            rb = nuevoObjeto.GetComponentInChildren<Rigidbody>();

        if (rb != null)
        {
            rb.useGravity = false;
            rb.isKinematic = true;
            rb.angularVelocity = Vector3.zero;

#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector3.zero;
#else
            rb.velocity = Vector3.zero;
#endif
        }

        nuevoObjeto.transform.SetParent(puntoManoJugador);
        nuevoObjeto.transform.localPosition = Vector3.zero;
        nuevoObjeto.transform.localRotation = Quaternion.identity;

        objetoEnMano = nuevoObjeto;
        ReproducirSonido(sonidoTomar);

        CrearEfecto(efectoAlTomar, puntoEfectoMano);
        ActualizarUI();
    }

    private void ActualizarUI()
    {
        if (interfazTomar != null)
            interfazTomar.SetActive(jugadorDentro && objetoEnMano == null && !tomaIngredientesBloqueada);
    }

    public static GameObject ObtenerObjetoEnMano()
    {
        return objetoEnMano;
    }

    public static bool TieneObjetoEnMano()
    {
        return objetoEnMano != null;
    }

    public static bool TieneIngredienteEnMano()
    {
        if (objetoEnMano == null)
            return false;

        return objetoEnMano.GetComponent<IngredienteObjeto>() != null ||
               objetoEnMano.GetComponentInChildren<IngredienteObjeto>() != null;
    }

    public static bool TieneResultadoEnMano()
    {
        if (objetoEnMano == null)
            return false;

        return objetoEnMano.GetComponent<ResultadoMedicinaObjeto>() != null ||
               objetoEnMano.GetComponentInChildren<ResultadoMedicinaObjeto>() != null;
    }

    public static void AsignarObjetoEnMano(GameObject nuevoObjeto)
    {
        objetoEnMano = nuevoObjeto;
    }

    public static void VaciarMano()
    {
        objetoEnMano = null;
    }

    public static void BloquearTomaIngredientes(bool bloquear)
    {
        tomaIngredientesBloqueada = bloquear;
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
}