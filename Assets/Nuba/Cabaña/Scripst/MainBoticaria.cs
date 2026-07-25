using System.Collections.Generic;
using UnityEngine;
using TMPro;

[System.Serializable]
public class RecetaBoticaria
{
    [Header("Identificación")]
    public string nombreReceta;

    [TextArea(2, 4)]
    public string descripcionReceta;

    [Header("Validación")]
    public int sumaObjetivo;

    [Header("Resultado")]
    public string nombreResultado;
    public GameObject prefabResultado;
}

public class MainBoticaria : MonoBehaviour
{
    [Header("Configuración")]
    public int maximoIngredientes = 10;
    public bool consumirIngredientesAlPreparar = true;

    [Header("Interacción")]
    public KeyCode teclaMeterIngrediente = KeyCode.E;
    public KeyCode teclaPrepararMezcla = KeyCode.F;

    [Header("Interfaces")]
    public GameObject interfazMeterIngredienteE;
    public GameObject interfazPrepararF;

    [Header("Puntos")]
    public Transform puntoEntradaIngrediente;
    public Transform puntoSpawnResultado;
    public Transform puntoManoJugador;

    [Header("Recetas")]
    public List<RecetaBoticaria> recetas = new List<RecetaBoticaria>();

    [Header("Resultado dudoso")]
    public string nombreResultadoDudoso = "Remedio dudoso";

    [TextArea(2, 4)]
    public string descripcionResultadoDudoso = "La mezcla no coincide con ninguna receta conocida.";

    public GameObject prefabResultadoDudoso;

    [Header("Resultado")]
    public bool reemplazarResultadoAnterior = true;
    public bool resultadoVaDirectoALaMano = true;

    [Header("Efectos del caldero")]
    public GameObject efectoAlMeterIngrediente;
    public GameObject efectoRecetaCorrecta;
    public GameObject efectoRecetaIncorrecta;
    public Transform puntoEfectoCaldero;

    [Header("UI opcional")]
    public TMP_Text textoResultado;
    public TMP_Text textoDescripcion;
    public TMP_Text textoSumaActual;
    public TMP_Text textoCantidadActual;

    [Header("Depuración")]
    public bool mostrarLogs = true;

    private bool jugadorCerca;
    private List<IngredienteObjeto> ingredientesDentro = new List<IngredienteObjeto>();
    private GameObject resultadoActualInstanciado;

    [Header("Sonidos")]
    public AudioSource audioSource;
    public AudioClip sonidoDejarIngrediente;
    public AudioClip sonidoFusionarCorrecto;
    public AudioClip sonidoFusionarIncorrecto;

    private void Start()
    {
        ActualizarInterfaces();
    }

    private void Update()
    {
        if (!jugadorCerca)
            return;

        ActualizarInterfaces();

        if (Input.GetKeyDown(teclaMeterIngrediente))
        {
            if (ZonaIngrediente.TieneIngredienteEnMano())
                MeterIngredienteDesdeMano();
        }

        if (Input.GetKeyDown(teclaPrepararMezcla))
        {
            if (ingredientesDentro.Count > 0)
                PrepararMezcla();
        }
    }

    private void MeterIngredienteDesdeMano()
    {
        GameObject objetoEnMano = ZonaIngrediente.ObtenerObjetoEnMano();

        if (objetoEnMano == null)
            return;

        IngredienteObjeto ingrediente = objetoEnMano.GetComponent<IngredienteObjeto>();

        if (ingrediente == null)
            ingrediente = objetoEnMano.GetComponentInChildren<IngredienteObjeto>();

        if (ingrediente == null)
        {
            Debug.LogWarning("El objeto en mano no tiene IngredienteObjeto.");
            return;
        }

        if (ingredientesDentro.Count >= maximoIngredientes)
        {
            Debug.Log("El recipiente ya está lleno.");
            return;
        }

        objetoEnMano.transform.SetParent(null);

        if (puntoEntradaIngrediente != null)
        {
            objetoEnMano.transform.position = puntoEntradaIngrediente.position;
            objetoEnMano.transform.rotation = puntoEntradaIngrediente.rotation;
        }

        Rigidbody rb = objetoEnMano.GetComponent<Rigidbody>();

        if (rb == null)
            rb = objetoEnMano.GetComponentInChildren<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
            rb.angularVelocity = Vector3.zero;

#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector3.zero;
#else
            rb.velocity = Vector3.zero;
#endif
        }

        ingredientesDentro.Add(ingrediente);
        ZonaIngrediente.VaciarMano();
        ReproducirSonido(sonidoDejarIngrediente);

        CrearEfecto(efectoAlMeterIngrediente, puntoEfectoCaldero);

        if (mostrarLogs)
            Debug.Log($"Ingrediente metido: {ingrediente.nombreIngrediente} | Valor: {ingrediente.valorIngrediente}");

        ActualizarUIEstadoActual();
        ActualizarInterfaces();
    }

    public void PrepararMezcla()
    {
        LimpiarReferenciasNulas();

        if (ingredientesDentro.Count == 0)
        {
            if (mostrarLogs)
                Debug.Log("No se puede preparar: no hay ingredientes.");

            return;
        }

        int sumaActual = CalcularSumaActual();

        RecetaBoticaria recetaEncontrada = BuscarRecetaPorSuma(sumaActual);

        if (recetaEncontrada != null)
        {
            CrearEfecto(efectoRecetaCorrecta, puntoEfectoCaldero);
            ReproducirSonido(sonidoFusionarCorrecto);
            MostrarResultado(recetaEncontrada.nombreResultado, recetaEncontrada.descripcionReceta);

            InstanciarResultado(
                recetaEncontrada.prefabResultado,
                true,
                recetaEncontrada.nombreResultado
            );
        }
        else
        {
            CrearEfecto(efectoRecetaIncorrecta, puntoEfectoCaldero);
            ReproducirSonido(sonidoFusionarIncorrecto);
            MostrarResultado(nombreResultadoDudoso, descripcionResultadoDudoso);

            InstanciarResultado(
                prefabResultadoDudoso,
                false,
                nombreResultadoDudoso
            );
        }

        if (consumirIngredientesAlPreparar)
            ConsumirIngredientes();
        else
            LimpiarMezclaInterna();

        ActualizarUIEstadoActual();
        ActualizarInterfaces();
    }

    private int CalcularSumaActual()
    {
        int suma = 0;

        foreach (IngredienteObjeto ingrediente in ingredientesDentro)
        {
            if (ingrediente != null)
                suma += ingrediente.valorIngrediente;
        }

        return suma;
    }

    private RecetaBoticaria BuscarRecetaPorSuma(int sumaActual)
    {
        foreach (RecetaBoticaria receta in recetas)
        {
            if (receta != null && receta.sumaObjetivo == sumaActual)
                return receta;
        }

        return null;
    }

    private void InstanciarResultado(GameObject prefabAInstanciar, bool esCorrecta, string nombreResultado)
    {
        if (prefabAInstanciar == null || puntoSpawnResultado == null)
            return;

        if (reemplazarResultadoAnterior && resultadoActualInstanciado != null)
            Destroy(resultadoActualInstanciado);

        resultadoActualInstanciado = Instantiate(
            prefabAInstanciar,
            puntoSpawnResultado.position,
            puntoSpawnResultado.rotation
        );

        ResultadoMedicinaObjeto info = resultadoActualInstanciado.GetComponent<ResultadoMedicinaObjeto>();

        if (info == null)
            info = resultadoActualInstanciado.AddComponent<ResultadoMedicinaObjeto>();

        info.nombreResultado = nombreResultado;
        info.esRecetaCorrecta = esCorrecta;

        ZonaIngrediente.BloquearTomaIngredientes(true);

        if (resultadoVaDirectoALaMano && puntoManoJugador != null)
        {
            resultadoActualInstanciado.transform.SetParent(puntoManoJugador);
            resultadoActualInstanciado.transform.localPosition = Vector3.zero;
            resultadoActualInstanciado.transform.localRotation = Quaternion.identity;

            Rigidbody rb = resultadoActualInstanciado.GetComponent<Rigidbody>();

            if (rb == null)
                rb = resultadoActualInstanciado.GetComponentInChildren<Rigidbody>();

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

            ZonaIngrediente.AsignarObjetoEnMano(resultadoActualInstanciado);
        }
    }

    private void MostrarResultado(string nombre, string descripcion)
    {
        if (textoResultado != null)
            textoResultado.text = nombre;

        if (textoDescripcion != null)
            textoDescripcion.text = descripcion;

        Debug.Log($"RESULTADO FINAL: {nombre}\nDESCRIPCIÓN: {descripcion}");
    }

    private void ConsumirIngredientes()
    {
        foreach (IngredienteObjeto ingrediente in ingredientesDentro)
        {
            if (ingrediente != null && ingrediente.destruirAlUsarse)
                Destroy(ingrediente.gameObject);
        }

        LimpiarMezclaInterna();
    }

    private void LimpiarMezclaInterna()
    {
        ingredientesDentro.Clear();
    }

    private void LimpiarReferenciasNulas()
    {
        ingredientesDentro.RemoveAll(item => item == null);
    }

    private void ActualizarUIEstadoActual()
    {
        LimpiarReferenciasNulas();

        if (textoSumaActual != null)
            textoSumaActual.text = "Suma actual: " + CalcularSumaActual();

        if (textoCantidadActual != null)
            textoCantidadActual.text = "Ingredientes: " + ingredientesDentro.Count;
    }

    private void ActualizarInterfaces()
    {
        bool tieneIngredienteEnMano = ZonaIngrediente.TieneIngredienteEnMano();
        bool hayIngredientesEnCaldero = ingredientesDentro.Count > 0;

        if (interfazMeterIngredienteE != null)
            interfazMeterIngredienteE.SetActive(jugadorCerca && tieneIngredienteEnMano);

        if (interfazPrepararF != null)
            interfazPrepararF.SetActive(jugadorCerca && hayIngredientesEnCaldero);
    }

    private void CrearEfecto(GameObject prefabEfecto, Transform punto)
    {
        if (prefabEfecto == null || punto == null)
            return;

        Instantiate(prefabEfecto, punto.position, punto.rotation);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        jugadorCerca = true;
        ActualizarInterfaces();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        jugadorCerca = false;
        ActualizarInterfaces();
    }
    private void ReproducirSonido(AudioClip clip)
    {
        if (audioSource == null || clip == null)
            return;

        audioSource.PlayOneShot(clip);
    }
}