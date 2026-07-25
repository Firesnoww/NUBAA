using System.Collections;
using UnityEngine;

public class MovimientoFlotante : MonoBehaviour
{
    [Header("Movimiento flotante")]

    [Tooltip("Distancia máxima que puede alejarse de su posición inicial.")]
    [SerializeField]
    private Vector3 rangoMovimiento = new Vector3(1f, 0.3f, 1f);

    [Tooltip("Velocidad mínima del movimiento.")]
    [SerializeField]
    private float velocidadMinima = 0.3f;

    [Tooltip("Velocidad máxima del movimiento.")]
    [SerializeField]
    private float velocidadMaxima = 0.8f;

    [Tooltip("Tiempo mínimo que espera al llegar a un punto.")]
    [SerializeField]
    private float esperaMinima = 0.2f;

    [Tooltip("Tiempo máximo que espera al llegar a un punto.")]
    [SerializeField]
    private float esperaMaxima = 1f;


    [Header("Curvatura del movimiento")]

    [Tooltip("Curvatura mínima de la trayectoria.")]
    [SerializeField]
    private float curvaturaMinima = 0.15f;

    [Tooltip("Curvatura máxima de la trayectoria.")]
    [SerializeField]
    private float curvaturaMaxima = 0.5f;

    [Tooltip("Controla la aceleración y desaceleración.")]
    [SerializeField]
    private AnimationCurve suavizadoMovimiento =
        AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);


    [Header("Rotación aleatoria")]

    [SerializeField]
    private bool rotarObjeto = true;

    [Tooltip("Usa 1 para permitir un eje y 0 para bloquearlo.")]
    [SerializeField]
    private Vector3 ejesPermitidos = Vector3.one;

    [SerializeField]
    private float velocidadRotacionMinima = 10f;

    [SerializeField]
    private float velocidadRotacionMaxima = 40f;

    [SerializeField]
    private Vector2 intervaloCambioRotacion = new Vector2(2f, 5f);


    [Header("Disipación por Calma")]

    [Tooltip("Distancia que recorrerá el objeto al ser repelido.")]
    [SerializeField]
    private float distanciaDisipacion = 3f;

    [Tooltip("Duración de la animación de disipación.")]
    [SerializeField]
    private float duracionDisipacion = 1f;

    [Tooltip("Curva de velocidad utilizada durante la disipación.")]
    [SerializeField]
    private AnimationCurve curvaDisipacion =
        AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Tooltip("Hace que el objeto se eleve un poco mientras se disipa.")]
    [SerializeField]
    private float elevacionDisipacion = 0.5f;

    [Tooltip("Desactiva todo el GameObject al terminar.")]
    [SerializeField]
    private bool desactivarGameObject = true;


    private Vector3 posicionInicial;
    private Vector3 escalaInicial;

    private Vector3 ejeRotacionActual;
    private float velocidadRotacionActual;

    private Coroutine rutinaMovimiento;
    private Coroutine rutinaRotacion;
    private Coroutine rutinaDisipacion;

    private bool seEstaDisipando;


    private void OnEnable()
    {
        seEstaDisipando = false;

        posicionInicial = transform.localPosition;
        escalaInicial = transform.localScale;

        transform.localScale = escalaInicial;

        rutinaMovimiento = StartCoroutine(RutinaMovimiento());

        if (rotarObjeto)
        {
            rutinaRotacion = StartCoroutine(
                CambiarRotacionAleatoriamente()
            );
        }
    }


    private void Update()
    {
        if (!rotarObjeto || seEstaDisipando)
            return;

        transform.Rotate(
            ejeRotacionActual,
            velocidadRotacionActual * Time.deltaTime,
            Space.Self
        );
    }


    private IEnumerator RutinaMovimiento()
    {
        while (!seEstaDisipando)
        {
            Vector3 desplazamientoAleatorio = new Vector3(
                Random.Range(
                    -rangoMovimiento.x,
                    rangoMovimiento.x
                ),
                Random.Range(
                    -rangoMovimiento.y,
                    rangoMovimiento.y
                ),
                Random.Range(
                    -rangoMovimiento.z,
                    rangoMovimiento.z
                )
            );

            Vector3 posicionObjetivo =
                posicionInicial + desplazamientoAleatorio;

            float velocidadIda = Random.Range(
                velocidadMinima,
                velocidadMaxima
            );

            yield return MoverConCurva(
                posicionObjetivo,
                velocidadIda
            );

            if (seEstaDisipando)
                yield break;

            yield return EsperarInterrumpible(
                Random.Range(esperaMinima, esperaMaxima)
            );

            if (seEstaDisipando)
                yield break;

            float velocidadRegreso = Random.Range(
                velocidadMinima,
                velocidadMaxima
            );

            yield return MoverConCurva(
                posicionInicial,
                velocidadRegreso
            );

            if (seEstaDisipando)
                yield break;

            yield return EsperarInterrumpible(
                Random.Range(esperaMinima, esperaMaxima)
            );
        }
    }


    private IEnumerator MoverConCurva(
        Vector3 destino,
        float velocidad)
    {
        Vector3 inicio = transform.localPosition;

        float distancia = Vector3.Distance(inicio, destino);

        if (distancia <= 0.001f)
        {
            transform.localPosition = destino;
            yield break;
        }

        float duracion =
            distancia / Mathf.Max(velocidad, 0.01f);

        Vector3 puntoMedio =
            (inicio + destino) * 0.5f;

        Vector3 direccionCurva =
            ObtenerDireccionCurvaAleatoria();

        float intensidadCurva = Random.Range(
            curvaturaMinima,
            curvaturaMaxima
        );

        Vector3 puntoControl =
            puntoMedio +
            direccionCurva * intensidadCurva;

        float tiempo = 0f;

        while (tiempo < duracion)
        {
            if (seEstaDisipando)
                yield break;

            tiempo += Time.deltaTime;

            float progreso = Mathf.Clamp01(
                tiempo / duracion
            );

            float progresoSuavizado =
                suavizadoMovimiento.Evaluate(progreso);

            transform.localPosition =
                CalcularBezierCuadratica(
                    inicio,
                    puntoControl,
                    destino,
                    progresoSuavizado
                );

            yield return null;
        }

        transform.localPosition = destino;
    }


    private IEnumerator EsperarInterrumpible(float duracion)
    {
        float tiempo = 0f;

        while (tiempo < duracion)
        {
            if (seEstaDisipando)
                yield break;

            tiempo += Time.deltaTime;
            yield return null;
        }
    }


    private Vector3 ObtenerDireccionCurvaAleatoria()
    {
        Vector3 direccion = new Vector3(
            Random.Range(-1f, 1f),
            Random.Range(-1f, 1f),
            Random.Range(-1f, 1f)
        );

        if (direccion.sqrMagnitude < 0.001f)
        {
            direccion = Vector3.up;
        }

        return direccion.normalized;
    }


    private Vector3 CalcularBezierCuadratica(
        Vector3 inicio,
        Vector3 control,
        Vector3 final,
        float t)
    {
        float inverso = 1f - t;

        return
            inverso * inverso * inicio +
            2f * inverso * t * control +
            t * t * final;
    }


    private IEnumerator CambiarRotacionAleatoriamente()
    {
        while (!seEstaDisipando)
        {
            ejeRotacionActual = new Vector3(
                Random.Range(-1f, 1f) * ejesPermitidos.x,
                Random.Range(-1f, 1f) * ejesPermitidos.y,
                Random.Range(-1f, 1f) * ejesPermitidos.z
            );

            if (ejeRotacionActual.sqrMagnitude < 0.001f)
            {
                ejeRotacionActual = Vector3.up;
            }

            ejeRotacionActual.Normalize();

            velocidadRotacionActual = Random.Range(
                velocidadRotacionMinima,
                velocidadRotacionMaxima
            );

            float tiempoCambio = Random.Range(
                intervaloCambioRotacion.x,
                intervaloCambioRotacion.y
            );

            yield return EsperarInterrumpible(tiempoCambio);
        }
    }


    public void Disipar(Vector3 posicionOrigenPoder)
    {
        if (seEstaDisipando)
            return;

        seEstaDisipando = true;

        DetenerRutinasNormales();

        rutinaDisipacion = StartCoroutine(
            RutinaDisipacion(posicionOrigenPoder)
        );
    }


    private IEnumerator RutinaDisipacion(
        Vector3 posicionOrigenPoder)
    {
        Vector3 posicionInicio = transform.position;
        Vector3 escalaInicio = transform.localScale;

        Vector3 direccionRepulsion =
            transform.position - posicionOrigenPoder;

        // Evita errores cuando el objeto está exactamente en el centro.
        if (direccionRepulsion.sqrMagnitude < 0.001f)
        {
            direccionRepulsion = Random.onUnitSphere;
        }

        direccionRepulsion.Normalize();

        Vector3 posicionFinal =
            posicionInicio +
            direccionRepulsion * distanciaDisipacion +
            Vector3.up * elevacionDisipacion;

        float tiempo = 0f;

        while (tiempo < duracionDisipacion)
        {
            tiempo += Time.deltaTime;

            float progreso = Mathf.Clamp01(
                tiempo / Mathf.Max(duracionDisipacion, 0.01f)
            );

            float progresoSuavizado =
                curvaDisipacion.Evaluate(progreso);

            transform.position = Vector3.Lerp(
                posicionInicio,
                posicionFinal,
                progresoSuavizado
            );

            transform.localScale = Vector3.Lerp(
                escalaInicio,
                Vector3.zero,
                progresoSuavizado
            );

            yield return null;
        }

        transform.position = posicionFinal;
        transform.localScale = Vector3.zero;

        rutinaDisipacion = null;

        if (desactivarGameObject)
        {
            gameObject.SetActive(false);
        }
        else
        {
            enabled = false;
        }
    }


    private void DetenerRutinasNormales()
    {
        if (rutinaMovimiento != null)
        {
            StopCoroutine(rutinaMovimiento);
            rutinaMovimiento = null;
        }

        if (rutinaRotacion != null)
        {
            StopCoroutine(rutinaRotacion);
            rutinaRotacion = null;
        }
    }


    private void OnDisable()
    {
        DetenerRutinasNormales();

        if (rutinaDisipacion != null)
        {
            StopCoroutine(rutinaDisipacion);
            rutinaDisipacion = null;
        }
    }
}