using UnityEngine;

public class ZonaInteractuableMaterial : MonoBehaviour
{
    public enum TipoZona
    {
        TomarMaterial,
        DejarMaterial
    }

    [Header("Tipo de zona")]
    [Tooltip("Define si esta zona sirve para tomar o para dejar materiales.")]
    public TipoZona tipoZona;

    [Header("Configuración para tomar")]
    [Tooltip("Prefab del material que se va a instanciar en la mano.")]
    public GameObject prefabMaterial;

    [Header("Configuración para dejar")]
    [Tooltip("Punto exacto donde se dejará el material.")]
    public Transform puntoDejarMaterial;

    [Header("Tecla de interacción")]
    public KeyCode teclaInteractuar = KeyCode.E;

    // Referencia al jugador cuando entra en la zona
    private ManoMaterialSimple manoJugador;

    private void Update()
    {
        // Si no hay jugador dentro de la zona, no hacemos nada
        if (manoJugador == null)
            return;

        // Si el jugador presiona E, ejecutamos la acción de la zona
        if (Input.GetKeyDown(teclaInteractuar))
        {
            EjecutarInteraccion();
        }
    }

    private void EjecutarInteraccion()
    {
        // Si esta zona es para tomar material
        if (tipoZona == TipoZona.TomarMaterial)
        {
            manoJugador.TomarMaterial(prefabMaterial);
        }

        // Si esta zona es para dejar material
        if (tipoZona == TipoZona.DejarMaterial)
        {
            manoJugador.DejarMaterial(puntoDejarMaterial);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Buscamos el script ManoMaterialSimple en el objeto que entró al trigger
        ManoMaterialSimple mano = other.GetComponent<ManoMaterialSimple>();

        // Si el objeto que entró tiene el script, entonces es el jugador
        if (mano != null)
        {
            manoJugador = mano;
            Debug.Log("Presiona E para interactuar.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Revisamos si el que salió es el mismo jugador registrado
        ManoMaterialSimple mano = other.GetComponent<ManoMaterialSimple>();

        if (mano != null && mano == manoJugador)
        {
            manoJugador = null;
            Debug.Log("Saliste de la zona de interacción.");
        }
    }
}