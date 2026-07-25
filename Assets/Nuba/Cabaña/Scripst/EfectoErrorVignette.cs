using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class EfectoErrorVignette : MonoBehaviour
{
    [Header("Volume")]
    public Volume globalVolume;

    [Header("Valores de intensidad")]
    public float intensidadBase = 0.1f;
    public float intensidadMaxima = 0.8f;

    [Header("Tiempos")]
    public float tiempoSubida = 0.15f;
    public float tiempoEspera = 0.15f;
    public float tiempoBajada = 0.3f;

    private Vignette vignette;
    private Coroutine rutinaActual;

    private void Awake()
    {
        if (globalVolume == null)
            globalVolume = GetComponent<Volume>();

        if (globalVolume != null && globalVolume.profile.TryGet(out vignette))
        {
            vignette.intensity.Override(intensidadBase);
        }
        else
        {
            Debug.LogWarning("No se encontró Vignette en el Global Volume.");
        }
    }

    public void ActivarEfectoError()
    {
        if (vignette == null)
            return;

        if (rutinaActual != null)
            StopCoroutine(rutinaActual);

        rutinaActual = StartCoroutine(AnimarVignette());
    }

    private IEnumerator AnimarVignette()
    {
        yield return CambiarIntensidad(intensidadBase, intensidadMaxima, tiempoSubida);

        yield return new WaitForSeconds(tiempoEspera);

        yield return CambiarIntensidad(intensidadMaxima, intensidadBase, tiempoBajada);

        rutinaActual = null;
    }

    private IEnumerator CambiarIntensidad(float desde, float hasta, float duracion)
    {
        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float t = tiempo / duracion;

            vignette.intensity.Override(Mathf.Lerp(desde, hasta, t));

            yield return null;
        }

        vignette.intensity.Override(hasta);
    }
}